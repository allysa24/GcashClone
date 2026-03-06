using System;

namespace GcashClone
{
    public class AuthService
    {
        private const int MaxFailedLoginAttempts = 3;
        private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(5);

        // Reads PIN input and masks each character with '*'
        public static string ReadMaskedPin()
        {
            string pin = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (pin.Length > 0)
                    {
                        pin = pin.Substring(0, pin.Length - 1);
                        Console.Write("\b \b"); // erase last * on screen
                    }
                }
                else if (char.IsDigit(key.KeyChar) && pin.Length < 4)
                {
                    pin += key.KeyChar;
                    Console.Write("*");
                }
            }
            return pin;
        }

        public void Register()
        {
            Console.WriteLine("\n REGISTER NEW ACCOUNT ");

            // ── First Name ────────────────────────────────────────────────────
            string firstName;
            while (true)
            {
                Console.Write("Enter First Name: ");
                firstName = Console.ReadLine();
                if (!Validator.IsValidName(firstName))
                {
                    Console.WriteLine("Invalid first name. Letters only — no numbers or special characters.");
                    continue;
                }
                firstName = firstName.Trim().ToUpperInvariant();
                break;
            }

            // ── Middle Name (optional) ────────────────────────────────────────
            string middleName;
            string middleInitial;
            while (true)
            {
                Console.Write("Enter Middle Name (enter N/A if none): ");
                string middleNameRaw = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(middleNameRaw) ||
                    middleNameRaw.Trim().Equals("NA", StringComparison.OrdinalIgnoreCase))
                {
                    middleName = "NA";
                    middleInitial = "N";
                    break;
                }

                if (!Validator.IsValidName(middleNameRaw))
                {
                    Console.WriteLine("Invalid middle name. Letters only — no numbers or special characters.");
                    continue;
                }

                middleName = middleNameRaw.Trim().ToUpperInvariant();
                middleInitial = middleName[0].ToString();
                break;
            }

            // ── Last Name ─────────────────────────────────────────────────────
            string lastName;
            while (true)
            {
                Console.Write("Enter Last Name: ");
                lastName = Console.ReadLine();
                if (!Validator.IsValidName(lastName))
                {
                    Console.WriteLine("Invalid last name. Letters only — no numbers or special characters.");
                    continue;
                }
                lastName = lastName.Trim().ToUpperInvariant();
                break;
            }

            // ── Birthday ──────────────────────────────────────────────────────
            DateTime birthday;
            int age;
            while (true)
            {
                Console.Write("Enter Birthday (yyyy-MM-dd or MM/dd/yyyy): ");
                string bdayInput = Console.ReadLine();
                if (!Validator.TryParseBirthday(bdayInput, out birthday, out age))
                {
                    Console.WriteLine("Invalid birthday. Use yyyy-MM-dd or MM/dd/yyyy format only.");
                    continue;
                }
                break;
            }

            // ── Cellphone Number ──────────────────────────────────────────────
            string cp;
            while (true)
            {
                Console.Write("Enter Cellphone Number (11 digits, must start with 09): ");
                cp = Console.ReadLine();
                if (!Validator.IsValidCpNumber(cp))
                {
                    Console.WriteLine("Invalid cellphone number. Enter exactly 11 digits starting with \"09\".");
                    continue;
                }
                if (UserRepository.CpNumberExists(cp))
                {
                    Console.WriteLine("This cellphone number is already registered.");
                    continue;
                }
                break;
            }

            // ── Gmail ─────────────────────────────────────────────────────────
            string gmail;
            while (true)
            {
                Console.Write("Enter Gmail address: ");
                gmail = Console.ReadLine();
                if (!Validator.IsValidGmail(gmail))
                {
                    Console.WriteLine("Invalid Gmail. Must end with @gmail.com.");
                    continue;
                }
                gmail = gmail.Trim();
                break;
            }

            // ── PIN (masked) ──────────────────────────────────────────────────
            string pin;
            while (true)
            {
                Console.Write("Create 4-digit PIN: ");
                pin = ReadMaskedPin();
                if (!Validator.IsValidPin(pin))
                {
                    Console.WriteLine("PIN must be exactly 4 digits (numeric only).");
                    continue;
                }
                break;
            }

            // ── Build display name and save ───────────────────────────────────
            string mid = (middleName != "NA") ? middleInitial + ". " : "";
            string displayFullName = $"{firstName} {mid}{lastName}".ToUpperInvariant();

            var newUser = new User(displayFullName, pin)
            {
                FirstName     = firstName,
                MiddleName    = middleName,
                MiddleInitial = middleInitial,
                LastName      = lastName,
                Birthday      = birthday,
                Age           = age,
                CpNumber      = cp,
                Email         = gmail,
                FailedLoginAttempts = 0,
                IsLocked      = false,
                LockedUntil   = DateTime.MinValue
            };

            UserRepository.AddUser(newUser);
            Console.WriteLine("\nRegistration Successful! You can now login using your cellphone number and PIN.");
        }

        public User Login()
        {
            Console.WriteLine("\n LOGIN ");

            while (true)
            {
                // ── Cellphone number ──────────────────────────────────────────
                string cp;
                while (true)
                {
                    Console.Write("Cellphone Number (11 digits, must start with 09): ");
                    cp = Console.ReadLine();
                    if (!Validator.IsValidCpNumber(cp))
                    {
                        Console.WriteLine("Invalid cellphone number format. Please re-enter.");
                        continue;
                    }
                    break;
                }

                User user = UserRepository.GetUserByCpNumber(cp);
                if (user == null)
                {
                    Console.WriteLine("Cellphone number not registered. Please try again.");
                    continue;
                }

                // ── Check lock status ─────────────────────────────────────────
                if (user.IsLocked)
                {
                    if (DateTime.Now < user.LockedUntil)
                    {
                        Console.WriteLine("\nToo many failed login attempts. For your security, your account has been temporarily locked. Please try again later.");
                        return null;
                    }
                    user.IsLocked            = false;
                    user.FailedLoginAttempts = 0;
                    user.LockedUntil         = DateTime.MinValue;
                }

                // ── PIN entry (masked) ────────────────────────────────────────
                while (true)
                {
                    Console.Write("Enter 4-digit PIN: ");
                    string enteredPin = ReadMaskedPin();

                    if (!Validator.IsValidPin(enteredPin))
                    {
                        Console.WriteLine("Invalid PIN format. Please re-enter a 4-digit numeric PIN.");
                        continue;
                    }

                    if (user.Pin == enteredPin)
                    {
                        user.FailedLoginAttempts = 0;
                        user.IsLocked            = false;
                        user.LockedUntil         = DateTime.MinValue;

                        Console.WriteLine($"\nWelcome back, {user.FullName}!");
                        Console.WriteLine($"Current Balance: {user.Balance:N2}");
                        return user;
                    }

                    user.FailedLoginAttempts++;

                    if (user.FailedLoginAttempts >= MaxFailedLoginAttempts)
                    {
                        user.IsLocked    = true;
                        user.LockedUntil = DateTime.Now.Add(LockDuration);
                        Console.WriteLine("\nToo many failed login attempts. For your security, your account has been temporarily locked. Please try again later.");
                        return null;
                    }

                    int attemptsLeft = MaxFailedLoginAttempts - user.FailedLoginAttempts;
                    Console.WriteLine($"Incorrect PIN. {attemptsLeft} attempt(s) remaining before your account is locked.");
                }
            }
        }
    }
}
