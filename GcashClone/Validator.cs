using System;
using System.Linq;

namespace GcashClone
{
    public static class Validator
    {
        // Only letters, spaces, hyphens, apostrophes — NO digits or special characters
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            foreach (char c in name.Trim())
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-' && c != '\'')
                    return false;
            }
            return true;
        }

        public static bool IsValidPin(string pin)
        {
            return !string.IsNullOrEmpty(pin) && pin.Length == 4 && pin.All(char.IsDigit);
        }

        public static bool IsValidCpNumber(string cp)
        {
            if (string.IsNullOrWhiteSpace(cp))
                return false;

            // Reject if there is ANY whitespace anywhere — no trimming allowed
            if (cp.Any(char.IsWhiteSpace))
                return false;

            if (cp.Length != 11)
                return false;

            if (!cp.StartsWith("09"))
                return false;

            if (!cp.All(char.IsDigit))
                return false;

            return true;
        }

        public static bool IsValidGmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim();
            const string domain = "@gmail.com";

            if (!email.EndsWith(domain, StringComparison.OrdinalIgnoreCase))
                return false;

            int atIndex = email.IndexOf('@');
            if (atIndex <= 0)
                return false;

            string local = email.Substring(0, atIndex);
            if (local.Any(char.IsWhiteSpace))
                return false;

            return true;
        }

        // Strictly accepts only: yyyy-MM-dd  OR  MM/dd/yyyy
        // Anything else (dots, mixed separators, spaces, etc.) is rejected
        public static bool TryParseBirthday(string input, out DateTime birthday, out int age)
        {
            birthday = DateTime.MinValue;
            age = -1;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            input = input.Trim();

            string[] allowedFormats = { "yyyy-MM-dd", "MM/dd/yyyy" };

            if (!DateTime.TryParseExact(
                    input,
                    allowedFormats,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out birthday))
                return false;

            if (birthday > DateTime.Now)
                return false;

            age = ComputeAge(birthday, DateTime.Now);
            if (age < 0)
                return false;

            return true;
        }

        public static int ComputeAge(DateTime birthday, DateTime now)
        {
            int age = now.Year - birthday.Year;
            if (now.Month < birthday.Month ||
               (now.Month == birthday.Month && now.Day < birthday.Day))
                age--;
            return age;
        }
    }
}
