using System;

namespace GcashClone
{
    public static class Program
    {
        public static void Main()
        {
            UserRepository.SeedData();

            var auth = new AuthService();
            var wallet = new WalletService();
            var settings = new SettingsService();

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n GCASH ");
                Console.WriteLine("1) LogIn");
                Console.WriteLine("2) Register");
                Console.WriteLine("3) Exit");
                Console.Write("Choose option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        User user = auth.Login();
                        if (user != null)
                            AuthenticatedMenu(user, wallet, settings);
                        break;

                    case "2":
                        auth.Register();
                        break;

                    case "3":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid selection. Please choose 1, 2, or 3.");
                        break;
                }
            }

            Console.WriteLine("Thank you!");
        }

        private static void AuthenticatedMenu(User user, WalletService wallet, SettingsService settings)
        {
            bool loggedIn = true;
            while (loggedIn)
            {
                Console.WriteLine("\n MAIN MENU");
                Console.WriteLine("1) Cash In ");
                Console.WriteLine("2) Cash Out");
                Console.WriteLine("3) Transaction History");
                Console.WriteLine("4) Settings");
                Console.WriteLine("5) Logout");
                Console.Write("Choose option: ");
                string sel = Console.ReadLine();

                switch (sel)
                {
                    case "1": wallet.Deposit(user); break;
                    case "2": wallet.CashOut(user); break;
                    case "3": wallet.ViewHistory(user); break;
                    case "4": SettingsMenu(user, settings); break;
                    case "5":
                        loggedIn = false;
                        Console.WriteLine("You have been logged out.");
                        break;
                    default:
                        Console.WriteLine("Invalid selection.");
                        break;
                }
            }
        }

        private static void SettingsMenu(User user, SettingsService settings)
        {
            bool inSettings = true;
            while (inSettings)
            {
                Console.WriteLine("\n SETTINGS");
                Console.WriteLine("1) Change PIN");
                Console.WriteLine("2) View Profile");
                Console.WriteLine("3) Back");
                Console.Write("Choose option: ");
                string s = Console.ReadLine();

                switch (s)
                {
                    case "1": settings.UpdatePin(user); break;
                    case "2": settings.ViewProfile(user); break;
                    case "3": inSettings = false; break;
                    default:
                        Console.WriteLine("Invalid selection.");
                        break;
                }
            }
        }
    }
}