using AuthDemoMVC.ViewModels;
using FluentValidation;

namespace AuthDemoMVC.Validators;

public class LoginVmValidator : AbstractValidator<LoginVm>
{
    public LoginVmValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email boş ola bilməz")
            .EmailAddress().WithMessage("Email formatı düzgün deyil");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Şifrə boş ola bilməz")
            .MinimumLength(6).WithMessage("Şifrə minimum 6 simvol olmalıdır");
    }
}
