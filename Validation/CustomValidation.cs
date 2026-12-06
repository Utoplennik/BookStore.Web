using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BookStore.Web.Validation;

public class NotInFutureAttribute : ValidationAttribute
{
    public NotInFutureAttribute()
    {
        ErrorMessage = "Data nie może być z przyszłości";
    }

    public override bool IsValid(object? value)
    {
        return value is not DateTime d || d.Date <= DateTime.Today;
    }
}

public class IsbnAttribute : ValidationAttribute
{
    public bool RequireChecksum { get; set; }

    public IsbnAttribute()
    {
        ErrorMessage = "Niepoprawny numer ISBN";
    }

    public override bool IsValid(object? value)
    {
        if (value is not string s || string.IsNullOrWhiteSpace(s))
        {
            return true;
        }

        var digits = Regex.Replace(s, "[- ]", "");
        if (!Regex.IsMatch(digits, @"^(\d{10}|\d{13}|\d{9}[Xx])$"))
        {
            return false;
        }

        if (!RequireChecksum)
        {
            return true;
        }

        if (digits.Length == 13)
        {
            int sum = 0;
            for (int i = 0; i < 13; i++)
            {
                sum += (digits[i] - '0') * (i % 2 == 0 ? 1 : 3);
            }
            return sum % 10 == 0;
        }

        if (digits.Length == 10)
        {
            int sum = 0;
            for (int i = 0; i < 10; i++)
            {
                sum += (digits[i] is 'X' or 'x' ? 10 : digits[i] - '0') * (10 - i);
            }
            return sum % 11 == 0;
        }

        return false;
    }
}
