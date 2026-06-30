using FluentValidation;
using Masayef.Application.DTOs;

namespace Masayef.Application.Validators;

public class CreateSupportTicketRequestValidator : AbstractValidator<CreateSupportTicketRequest>
{
    public CreateSupportTicketRequestValidator()
    {
        RuleFor(x => x.Type).IsInEnum().WithMessage("نوع الرسالة غير صحيح.");
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(200).WithMessage("عنوان الرسالة مطلوب ولا يزيد عن 200 حرف.");
        RuleFor(x => x.Message).NotEmpty().MaximumLength(4000).WithMessage("نص الرسالة مطلوب ولا يزيد عن 4000 حرف.");
        RuleFor(x => x.Category).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Category));
        RuleFor(x => x.FullName).MaximumLength(150).When(x => !string.IsNullOrWhiteSpace(x.FullName));
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.Phone).MaximumLength(30).When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }
}

public class SupportTicketSearchRequestValidator : AbstractValidator<SupportTicketSearchRequest>
{
    public SupportTicketSearchRequestValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0).WithMessage("رقم الصفحة يجب أن يكون أكبر من صفر.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("حجم الصفحة يجب أن يكون بين 1 و 100.");
        RuleFor(x => x.Query).MaximumLength(200).When(x => !string.IsNullOrWhiteSpace(x.Query));
    }
}

public class ReplyToSupportTicketRequestValidator : AbstractValidator<ReplyToSupportTicketRequest>
{
    public ReplyToSupportTicketRequestValidator()
    {
        RuleFor(x => x.Message).NotEmpty().MaximumLength(4000).WithMessage("الرد مطلوب ولا يزيد عن 4000 حرف.");
    }
}
