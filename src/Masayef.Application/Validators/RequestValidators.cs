using FluentValidation;
using Masayef.Application.Common;
using Masayef.Application.DTOs;

namespace Masayef.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().WithMessage("الاسم مطلوب.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("البريد الإلكتروني غير صحيح.");
        RuleFor(x => x.Phone).NotEmpty().WithMessage("رقم الهاتف مطلوب.");
        RuleFor(x => x.Password).MinimumLength(8).WithMessage("كلمة المرور يجب ألا تقل عن 8 أحرف.");
    }
}

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("البريد الإلكتروني غير صحيح.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("كلمة المرور مطلوبة.");
    }
}

public class GoogleLoginRequestValidator : AbstractValidator<GoogleLoginRequest>
{
    public GoogleLoginRequestValidator()
    {
        RuleFor(x => x.IdToken).NotEmpty().WithMessage("رمز تسجيل الدخول من جوجل مطلوب.");
    }
}

public class CreateCityRequestValidator : AbstractValidator<CreateCityRequest>
{
    public CreateCityRequestValidator()
    {
        RuleFor(x => x.GovernorateId).NotEmpty().WithMessage("المحافظة مطلوبة.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("اسم المدينة مطلوب ولا يزيد عن 150 حرفا.");
        RuleFor(x => x.Description).MaximumLength(1000).WithMessage("وصف المدينة طويل جدا.");
        RuleFor(x => x.CrowdLevel).InclusiveBetween(1, 5).WithMessage("مستوى الزحام يجب أن يكون من 1 إلى 5.");
        RuleFor(x => x.PriceLevel).InclusiveBetween(1, 5).WithMessage("مستوى الأسعار يجب أن يكون من 1 إلى 5.");
    }
}

public class CreateCityAreaRequestValidator : AbstractValidator<CreateCityAreaRequest>
{
    public CreateCityAreaRequestValidator()
    {
        RuleFor(x => x.CityId).NotEmpty().WithMessage("المدينة مطلوبة.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("اسم المنطقة مطلوب ولا يزيد عن 150 حرفا.");
        RuleFor(x => x.AvgAccommodationPrice).GreaterThanOrEqualTo(0).WithMessage("متوسط سعر الإقامة لا يمكن أن يكون سالبا.");
    }
}

public class CreatePlaceRequestValidator : AbstractValidator<CreatePlaceRequest>
{
    public CreatePlaceRequestValidator()
    {
        RuleFor(x => x.CityId).NotEmpty().WithMessage("المدينة مطلوبة.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200).WithMessage("اسم المكان مطلوب ولا يزيد عن 200 حرف.");
        RuleFor(x => x.Description).MaximumLength(2000).WithMessage("وصف المكان طويل جدا.");
        RuleFor(x => x.PriceFrom).GreaterThanOrEqualTo(0).When(x => x.PriceFrom.HasValue).WithMessage("السعر من لا يمكن أن يكون سالبا.");
        RuleFor(x => x.PriceTo).GreaterThanOrEqualTo(0).When(x => x.PriceTo.HasValue).WithMessage("السعر إلى لا يمكن أن يكون سالبا.");
    }
}

public class TripPlannerGenerateRequestValidator : AbstractValidator<TripPlannerGenerateRequest>
{
    public TripPlannerGenerateRequestValidator()
    {
        RuleFor(x => x.Budget).GreaterThanOrEqualTo(0).WithMessage("الميزانية لا يمكن أن تكون سالبة.");
        RuleFor(x => x.DaysCount).GreaterThanOrEqualTo(0).WithMessage("عدد الأيام لا يمكن أن يكون سالبًا.");
        RuleFor(x => x.PersonsCount).GreaterThanOrEqualTo(0).WithMessage("عدد الأشخاص لا يمكن أن يكون سالبًا.");
    }
}

public class PaginationRequestValidator : AbstractValidator<PaginationRequest>
{
    public PaginationRequestValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0).WithMessage("رقم الصفحة يجب أن يكون أكبر من صفر.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("حجم الصفحة يجب أن يكون بين 1 و 100.");
    }
}
