using Masayef.Application.Common;
using Masayef.Application.DTOs;
using Masayef.Application.Interfaces;
using Masayef.Domain.Entities;
using Masayef.Domain.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace Masayef.Infrastructure.Services;

public class SupportTicketService : ISupportTicketService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".webp", ".pdf", ".txt", ".log", ".docx"
    };

    private const long MaxAttachmentSize = 10 * 1024 * 1024;
    private const int MaxAttachmentCount = 5;

    private readonly IApplicationDbContext db;
    private readonly ICurrentUserService currentUser;
    private readonly IWebHostEnvironment environment;

    public SupportTicketService(IApplicationDbContext db, ICurrentUserService currentUser, IWebHostEnvironment environment)
    {
        this.db = db;
        this.currentUser = currentUser;
        this.environment = environment;
    }

    public async Task<ApiResponse<CreateSupportTicketResponse>> CreateAsync(CreateSupportTicketRequest request, IReadOnlyList<UploadedFileInput> attachments, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId;
        var isAnonymous = request.IsAnonymous || userId is null;

        if (isAnonymous && string.IsNullOrWhiteSpace(request.Email) && string.IsNullOrWhiteSpace(request.Phone))
            return ApiResponse<CreateSupportTicketResponse>.Fail("يجب إدخال البريد الإلكتروني أو رقم الهاتف للتواصل.", statusCode: 400);

        if (attachments.Count > MaxAttachmentCount)
            return ApiResponse<CreateSupportTicketResponse>.Fail($"يمكن رفع {MaxAttachmentCount} ملفات كحد أقصى.", statusCode: 400);

        var ticket = new SupportTicket
        {
            TicketNumber = await GenerateTicketNumberAsync(cancellationToken),
            Type = request.Type,
            Status = SupportTicketStatus.New,
            Priority = request.Priority,
            Subject = request.Subject.Trim(),
            Message = request.Message.Trim(),
            Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category.Trim(),
            FullName = string.IsNullOrWhiteSpace(request.FullName) ? null : request.FullName.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            IsAnonymous = isAnonymous,
            AllowContactBack = request.AllowContactBack,
            UserId = userId
        };

        if (!ticket.IsAnonymous && userId.HasValue)
        {
            var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId.Value, cancellationToken);
            if (user is not null)
            {
                ticket.FullName ??= user.FullName;
                ticket.Email ??= user.Email;
                ticket.Phone ??= user.PhoneNumber;
            }
        }

        db.SupportTickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        try
        {
            if (attachments.Count > 0)
            {
                var supportFolder = GetTicketFolder(ticket.Id);
                Directory.CreateDirectory(supportFolder);

                foreach (var attachment in attachments)
                {
                    ValidateAttachment(attachment);

                    var storedFileName = $"{Guid.NewGuid():N}{Path.GetExtension(attachment.FileName)}";
                    var absolutePath = Path.Combine(supportFolder, storedFileName);
                    await using (var stream = File.Create(absolutePath))
                    {
                        await attachment.Content.CopyToAsync(stream, cancellationToken);
                    }

                    ticket.Attachments.Add(new SupportTicketAttachment
                    {
                        FileName = Path.GetFileName(attachment.FileName),
                        StoredFileName = storedFileName,
                        ContentType = string.IsNullOrWhiteSpace(attachment.ContentType) ? "application/octet-stream" : attachment.ContentType,
                        FileSize = attachment.Length,
                        FilePath = BuildPublicFilePath(ticket.Id, storedFileName)
                    });
                }

                await db.SaveChangesAsync(cancellationToken);
            }

            return ApiResponse<CreateSupportTicketResponse>.Ok(
                new CreateSupportTicketResponse(ticket.Id, ticket.TicketNumber, ticket.Status, ticket.CreatedAt),
                "تم استلام رسالتك بنجاح. سيتم مراجعتها قريبًا.",
                201);
        }
        catch (InvalidOperationException ex)
        {
            await CleanupTicketAsync(ticket, cancellationToken);
            return ApiResponse<CreateSupportTicketResponse>.Fail(ex.Message, statusCode: 400);
        }
        catch
        {
            await CleanupTicketAsync(ticket, cancellationToken);
            return ApiResponse<CreateSupportTicketResponse>.Fail("حدث خطأ أثناء إرسال الرسالة.", statusCode: 500);
        }
    }

    public async Task<ApiResponse<PagedResult<SupportTicketListDto>>> GetAsync(SupportTicketSearchRequest request, CancellationToken cancellationToken = default)
    {
        var query = db.SupportTickets
            .AsNoTracking()
            .Include(x => x.Attachments)
            .Include(x => x.Replies)
            .Include(x => x.AssignedToUser)
            .AsQueryable();

        if (request.Type.HasValue)
            query = query.Where(x => x.Type == request.Type.Value);
        if (request.Status.HasValue)
            query = query.Where(x => x.Status == request.Status.Value);
        if (request.Priority.HasValue)
            query = query.Where(x => x.Priority == request.Priority.Value);
        if (request.FromDate.HasValue)
            query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
        if (request.ToDate.HasValue)
            query = query.Where(x => x.CreatedAt <= request.ToDate.Value);

        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            var term = request.Query.Trim();
            query = query.Where(x =>
                x.TicketNumber.Contains(term) ||
                x.Subject.Contains(term) ||
                x.Message.Contains(term) ||
                (x.Category != null && x.Category.Contains(term)) ||
                (x.FullName != null && x.FullName.Contains(term)) ||
                (x.Email != null && x.Email.Contains(term)) ||
                (x.Phone != null && x.Phone.Contains(term)));
        }

        query = query.OrderByDescending(x => x.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new SupportTicketListDto(
                x.Id,
                x.TicketNumber,
                x.Type,
                x.Status,
                x.Priority,
                x.Subject,
                x.Category,
                x.FullName,
                x.Email,
                x.Phone,
                x.IsAnonymous,
                x.AllowContactBack,
                x.CreatedAt,
                x.UpdatedAt,
                x.AssignedToUser != null ? x.AssignedToUser.FullName : null,
                x.Attachments.Count,
                x.Replies.Count))
            .ToListAsync(cancellationToken);

        return ApiResponse<PagedResult<SupportTicketListDto>>.Ok(new PagedResult<SupportTicketListDto>
        {
            Items = items,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount
        });
    }

    public async Task<ApiResponse<SupportTicketDetailsDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ticket = await db.SupportTickets
            .AsNoTracking()
            .Include(x => x.Attachments)
            .Include(x => x.Replies).ThenInclude(x => x.CreatedByUser)
            .Include(x => x.AssignedToUser)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (ticket is null)
            return ApiResponse<SupportTicketDetailsDto>.Fail("التذكرة غير موجودة", statusCode: 404);

        return ApiResponse<SupportTicketDetailsDto>.Ok(MapDetails(ticket));
    }

    public async Task<ApiResponse<bool>> UpdateStatusAsync(Guid id, UpdateSupportTicketStatusRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await db.SupportTickets.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (ticket is null)
            return ApiResponse<bool>.Fail("التذكرة غير موجودة", statusCode: 404);

        ticket.Status = request.Status;
        ticket.AdminSummary = string.IsNullOrWhiteSpace(request.AdminSummary) ? ticket.AdminSummary : request.AdminSummary.Trim();
        if (request.Status == SupportTicketStatus.Resolved)
            ticket.ResolvedAt ??= DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "تم تحديث حالة التذكرة.");
    }

    public async Task<ApiResponse<bool>> AssignAsync(Guid id, UpdateSupportTicketAssignmentRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await db.SupportTickets.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (ticket is null)
            return ApiResponse<bool>.Fail("التذكرة غير موجودة", statusCode: 404);

        if (request.AssignedToUserId.HasValue)
        {
            var user = await db.Users.FirstOrDefaultAsync(x => x.Id == request.AssignedToUserId.Value && x.IsActive, cancellationToken);
            if (user is null)
                return ApiResponse<bool>.Fail("المستخدم المعيّن غير موجود أو غير نشط", statusCode: 404);
        }

        ticket.AssignedToUserId = request.AssignedToUserId;
        await db.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "تم تحديث المسؤول عن التذكرة.");
    }

    public async Task<ApiResponse<SupportTicketReplyDto>> ReplyAsync(Guid id, ReplyToSupportTicketRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await db.SupportTickets
            .Include(x => x.Replies)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (ticket is null)
            return ApiResponse<SupportTicketReplyDto>.Fail("التذكرة غير موجودة", statusCode: 404);

        var reply = new SupportTicketReply
        {
            SupportTicketId = ticket.Id,
            Message = request.Message.Trim(),
            IsInternalNote = request.IsInternalNote,
            CreatedByUserId = currentUser.UserId
        };

        ticket.Replies.Add(reply);
        if (ticket.FirstResponseAt is null)
            ticket.FirstResponseAt = DateTime.UtcNow;

        if (!request.IsInternalNote && ticket.Status == SupportTicketStatus.New)
            ticket.Status = SupportTicketStatus.InProgress;

        await db.SaveChangesAsync(cancellationToken);

        var createdByName = currentUser.UserId.HasValue
            ? await db.Users.AsNoTracking().Where(x => x.Id == currentUser.UserId.Value).Select(x => x.FullName).FirstOrDefaultAsync(cancellationToken)
            : null;

        return ApiResponse<SupportTicketReplyDto>.Ok(
            new SupportTicketReplyDto(reply.Id, reply.Message, reply.IsInternalNote, reply.CreatedAt, createdByName),
            "تم إضافة الرد بنجاح.",
            201);
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ticket = await db.SupportTickets.Include(x => x.Attachments).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (ticket is null)
            return ApiResponse<bool>.Fail("التذكرة غير موجودة", statusCode: 404);

        foreach (var attachment in ticket.Attachments)
        {
            DeleteAttachmentFile(attachment.FilePath);
        }

        db.SupportTickets.Remove(ticket);
        await db.SaveChangesAsync(cancellationToken);
        return ApiResponse<bool>.Ok(true, "تم حذف التذكرة.");
    }

    public async Task<ApiResponse<SupportStatsDto>> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        var query = db.SupportTickets.AsNoTracking();

        var stats = new SupportStatsDto(
            await query.CountAsync(x => x.Status == SupportTicketStatus.New, cancellationToken),
            await query.CountAsync(x => x.Status == SupportTicketStatus.InProgress, cancellationToken),
            await query.CountAsync(x => x.Status == SupportTicketStatus.Resolved, cancellationToken),
            await query.CountAsync(x => x.Status == SupportTicketStatus.Rejected, cancellationToken),
            await query.CountAsync(x => x.Status == SupportTicketStatus.Closed, cancellationToken),
            await query.CountAsync(cancellationToken));

        return ApiResponse<SupportStatsDto>.Ok(stats);
    }

    private async Task<string> GenerateTicketNumberAsync(CancellationToken cancellationToken)
    {
        string ticketNumber;
        do
        {
            ticketNumber = $"SUP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        } while (await db.SupportTickets.AnyAsync(x => x.TicketNumber == ticketNumber, cancellationToken));

        return ticketNumber;
    }

    private SupportTicketDetailsDto MapDetails(SupportTicket ticket)
        => new(
            ticket.Id,
            ticket.TicketNumber,
            ticket.Type,
            ticket.Status,
            ticket.Priority,
            ticket.Subject,
            ticket.Message,
            ticket.Category,
            ticket.FullName,
            ticket.Email,
            ticket.Phone,
            ticket.IsAnonymous,
            ticket.AllowContactBack,
            ticket.CreatedAt,
            ticket.UpdatedAt,
            ticket.FirstResponseAt,
            ticket.ResolvedAt,
            ticket.AssignedToUser?.FullName,
            ticket.AdminSummary,
            ticket.Attachments.Select(x => new SupportTicketAttachmentDto(x.Id, x.FileName, x.ContentType, x.FileSize, x.FilePath)).ToList(),
            ticket.Replies.OrderBy(x => x.CreatedAt)
                .Select(x => new SupportTicketReplyDto(
                    x.Id,
                    x.Message,
                    x.IsInternalNote,
                    x.CreatedAt,
                    x.CreatedByUser?.FullName ?? x.CreatedByUser?.UserName))
                .ToList());

    private void ValidateAttachment(UploadedFileInput attachment)
    {
        if (attachment.Length <= 0)
            throw new InvalidOperationException("الملف المرفق فارغ.");

        if (attachment.Length > MaxAttachmentSize)
            throw new InvalidOperationException("كل ملف لا يمكن أن يتجاوز 10 ميجابايت.");

        var extension = Path.GetExtension(attachment.FileName);
        if (!AllowedExtensions.Contains(extension))
            throw new InvalidOperationException("نوع الملف غير مسموح به.");
    }

    private string GetTicketFolder(Guid ticketId)
        => Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "uploads", "support", ticketId.ToString("N"));

    private string BuildPublicFilePath(Guid ticketId, string fileName)
        => $"/uploads/support/{ticketId:N}/{fileName}";

    private void DeleteAttachmentFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        var root = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var relative = filePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
        var absolute = Path.Combine(root, relative);
        if (File.Exists(absolute))
        {
            File.Delete(absolute);
        }
    }

    private async Task CleanupTicketAsync(SupportTicket ticket, CancellationToken cancellationToken)
    {
        var persistedTicket = await db.SupportTickets.Include(x => x.Attachments).FirstOrDefaultAsync(x => x.Id == ticket.Id, cancellationToken);
        if (persistedTicket is not null)
        {
            db.SupportTickets.Remove(persistedTicket);
            await db.SaveChangesAsync(cancellationToken);
        }

        var supportFolder = GetTicketFolder(ticket.Id);
        if (Directory.Exists(supportFolder))
        {
            Directory.Delete(supportFolder, true);
        }
    }
}
