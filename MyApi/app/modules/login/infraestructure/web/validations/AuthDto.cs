using FluentValidation;
using App.Modules.Login.Infraestructure.Web.DTOs;
using App.Helpers; // 👈 Aquí importas tus reglas personalizadas

namespace App.Validators
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .EmailRules(); // 👈 Regla personalizada

            RuleFor(x => x.Password)
                .PasswordRules(); // 👈 Regla personalizada
        }
    }

    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.Name)
                .NameRules(); // 👈 Regla personalizada

            RuleFor(x => x.Email)
                .EmailRules(); // 👈 Regla personalizada

            RuleFor(x => x.Password)
                .PasswordRules(); // 👈 Regla personalizada
        }
    }
}
