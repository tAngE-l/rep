using FluentValidation;
using System.Text.RegularExpressions;
using System.Globalization;

public class UserValidator : AbstractValidator<UserDto>
{
    public UserValidator()
    {
        // Почта
        RuleFor(x => x.Email).NotEmpty().EmailAddress();

        // Пароль
        RuleFor(x => x.Password)
            .MinimumLength(8)
            .Must(p => !Regex.IsMatch(p, @"(.)\1\1")) // Без повторов (aaa)
            .Must(p => !Regex.IsMatch(p, @"(123|abc|qwerty)")) // Без комбинаций
            .Must(p => p.Contains(DateTime.Now.ToString("MMMM", CultureInfo.GetCultureInfo("en-US")), StringComparison.OrdinalIgnoreCase))
            .Must(p => Regex.Matches(p, @"[^a-zA-Z0-9а-яА-Я]").Count >= 2 && !Regex.IsMatch(p, @"[^a-zA-Z0-9а-яА-Я]{2}"))
            .Must(p => Regex.IsMatch(p, @"[a-z]") && Regex.IsMatch(p, @"[а-я]"));

        // Телефон
        RuleFor(x => x.Phone).Matches(@"^\+7\d{10}$");

        // Дата рождения
        RuleFor(x => x.BirthDate).Must(s => {
            if (!DateTime.TryParse(s, out var d)) return false;
            return d <= DateTime.Now && (DateTime.Now.Year - d.Year) <= 111;
        });

        // Username
        RuleFor(x => x.Username).NotEmpty().Matches(@"^[^\d]+$");

        // Картинка
        RuleFor(x => x.Image).NotNull().Must(f => 
            (f.FileName.EndsWith(".jpg") || f.FileName.EndsWith(".png")) && f.Length < 2100000);
    }
}
