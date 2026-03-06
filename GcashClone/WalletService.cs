using System;
using System.Linq;

namespace GcashClone
{
    public class WalletService
    {
        public const decimal PerDepositLimit = 100000m;

        // Asks "yes or no" and keeps prompting until a valid answer is given
        private static bool AskConfirmation(string message)
        {
            while (true)
            {
                Console.Write($"{message} (yes/no): ");
                string answer = Console.ReadLine()?.Trim().ToLower();

                if (answer == "yes" || answer == "y") return true;
                if (answer == "no"  || answer == "n") return false;

                Console.WriteLine("Invalid input. Please type 'yes' or 'no'.");
            }
        }

        public void Deposit(User user)
        {
            Console.WriteLine("\n CASH IN ");

            while (true)
            {
                Console.Write($"Enter amount (max per deposit {PerDepositLimit:N0}): ");
                string input = Console.ReadLine();

                if (!decimal.TryParse(input, out decimal amount))
                {
                    Console.WriteLine("Invalid amount. Please enter a numeric value.");
                    continue;
                }
                if (amount <= 0)
                {
                    Console.WriteLine("Amount must be greater than 0. Please try again.");
                    continue;
                }
                if (amount > PerDepositLimit)
                {
                    Console.WriteLine($"Amount exceeds per-deposit limit of {PerDepositLimit:N0}. Please enter a smaller amount.");
                    continue;
                }
                if (user.Balance + amount > SettingsService.AccountLimit)
                {
                    Console.WriteLine($"Deposit would exceed account limit of {SettingsService.AccountLimit:N0}. " +
                                      $"Current balance: {user.Balance:N2}. Enter a smaller amount.");
                    continue;
                }

                // ── Confirmation ──────────────────────────────────────────────
                if (!AskConfirmation($"Confirm deposit of {amount:N2}?"))
                {
                    Console.WriteLine("Deposit cancelled.");
                    return;
                }

                var transaction = new Transaction("Deposit", amount, "Cash In");
                user.Balance += amount;
                user.TransactionHistory.Add(transaction);

                Console.WriteLine($"Successfully deposited {amount:N2}.");
                Console.WriteLine($"Reference No. : {transaction.ReferenceNumber}");
                Console.WriteLine($"New Balance   : {user.Balance:N2}");
                break;
            }
        }

        public void CashOut(User sender)
        {
            Console.WriteLine("\n CASH OUT ");

            // ── Recipient lookup ──────────────────────────────────────────────
            User recipient;
            while (true)
            {
                Console.Write("Enter Recipient Cellphone Number: ");
                string recipientCp = Console.ReadLine();

                if (!Validator.IsValidCpNumber(recipientCp))
                {
                    Console.WriteLine("Invalid recipient cellphone number format. Please re-enter.");
                    continue;
                }

                recipient = UserRepository.GetUserByCpNumber(recipientCp);
                if (recipient == null)
                {
                    Console.WriteLine("Recipient not found. Please enter a valid registered cellphone number.");
                    continue;
                }
                if (recipient.CpNumber == sender.CpNumber)
                {
                    Console.WriteLine("Cannot send money to yourself. Enter a different recipient.");
                    continue;
                }
                break;
            }

            // ── Amount entry ──────────────────────────────────────────────────
            while (true)
            {
                Console.Write($"Enter amount to send to {recipient.FullName}: ");
                string input = Console.ReadLine();

                if (!decimal.TryParse(input, out decimal amount))
                {
                    Console.WriteLine("Invalid amount. Please enter a numeric value.");
                    continue;
                }
                if (amount <= 0)
                {
                    Console.WriteLine("Amount must be greater than 0. Please enter a valid amount.");
                    continue;
                }
                if (amount > sender.Balance)
                {
                    Console.WriteLine("Insufficient funds. Enter a smaller amount.");
                    continue;
                }

                // ── Confirmation ──────────────────────────────────────────────
                Console.WriteLine($"\nTransaction Summary:");
                Console.WriteLine($"  Recipient : {recipient.FullName}");
                Console.WriteLine($"  Number    : {recipient.CpNumber}");
                Console.WriteLine($"  Amount    : {amount:N2}");

                if (!AskConfirmation("Confirm transfer?"))
                {
                    Console.WriteLine("Transfer cancelled.");
                    return;
                }

                // Both sender and recipient share the same reference number
                string refNumber = new Transaction("", 0, "").ReferenceNumber;

                var sendTransaction    = new Transaction("Send",    amount, $"To: {recipient.CpNumber}");
                var receiveTransaction = new Transaction("Receive", amount, $"From: {sender.CpNumber}");

                sendTransaction.ReferenceNumber    = refNumber;
                receiveTransaction.ReferenceNumber = refNumber;

                sender.Balance -= amount;
                sender.TransactionHistory.Add(sendTransaction);

                recipient.Balance += amount;
                recipient.TransactionHistory.Add(receiveTransaction);

                Console.WriteLine($"\nTransfer Successful! {amount:N2} sent to {recipient.FullName}.");
                Console.WriteLine($"Reference No.   : {refNumber}");
                Console.WriteLine($"Your new Balance: {sender.Balance:N2}");
                break;
            }
        }

        public void Transfer(User sender) => CashOut(sender);

        public void ViewBalance(User user)
        {
            Console.WriteLine("\n BALANCE INQUIRY ");
            Console.WriteLine($"Current Balance: {user.Balance:N2}");
        }

        public void ViewHistory(User user)
        {
            Console.WriteLine("\n TRANSACTION HISTORY ");
            if (user.TransactionHistory.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            var recent = user.TransactionHistory
                             .OrderByDescending(t => t.Date)
                             .Take(5);

            foreach (var t in recent)
            {
                Console.WriteLine($"[{t.Date:yyyy-MM-dd HH:mm:ss}]  {t.Type,-8}  {t.Amount,12:N2}  " +
                                  $"Ref#: {t.ReferenceNumber}  ({t.Description})");
            }
        }
    }
}
