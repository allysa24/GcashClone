using System;

namespace GcashClone
{
    public class SettingsService
    {
        public const decimal AccountLimit = 500000m;

        public void UpdatePin(User user)
        {
            Console.WriteLine("\n CHANGE PIN ");
            Console.Write("Enter current PIN: ");
            string current = Console.ReadLine();

            if (current != user.Pin)
            {
                Console.WriteLine("Incorrect PIN. No changes were made.");
                return;
            }

            string newPin;
            while (true)
            {
                Console.Write("Enter new 4-digit PIN: ");
                newPin = Console.ReadLine();

                if (!Validator.IsValidPin(newPin))
                {
                    Console.WriteLine("Invalid PIN format. Must be exactly 4 numeric digits.");
                    continue;
                }
                if (newPin == user.Pin)
                {
                    Console.WriteLine("New PIN must be different from the current PIN.");
                    continue;
                }
                break;
            }

            user.Pin = newPin;
            Console.WriteLine("PIN updated successfully.");
        }

        public void ViewProfile(User user)
        {
            string midDisplay = (user.MiddleInitial != null && user.MiddleInitial != "N")
                ? $"{user.MiddleName} ({user.MiddleInitial})"
                : user.MiddleName;

            Console.WriteLine("\n PROFILE ");
            Console.WriteLine($"Full Name     : {user.FullName}");
            Console.WriteLine($"First Name    : {user.FirstName}");
            Console.WriteLine($"Middle Name   : {midDisplay}");
            Console.WriteLine($"Last Name     : {user.LastName}");
            Console.WriteLine($"Birthday      : {user.Birthday:yyyy-MM-dd}");
            Console.WriteLine($"Age           : {user.Age}");
            Console.WriteLine($"Cellphone No. : {user.CpNumber}");
            Console.WriteLine($"Email         : {user.Email}");
            Console.WriteLine($"Balance       : {user.Balance:N2}");
            Console.WriteLine($"Account Limit : {AccountLimit:N0}");
        }
    }
}
