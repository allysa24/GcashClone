using System;

namespace GcashClone
{
    public class Transaction
    {
        public string ReferenceNumber { get; set; }
        public string Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }

        public Transaction(string type, decimal amount, string description)
        {
            ReferenceNumber = GenerateReferenceNumber();
            Type            = type;
            Amount          = amount;
            Date            = DateTime.Now;
            Description     = description;
        }

        // Generates a unique 13-digit numeric reference number
        // Format: yyyyMMdd (8 digits) + 5 random digits = 13 digits total
        // Example: 2025030512345
        private static string GenerateReferenceNumber()
        {
            string datePart   = DateTime.Now.ToString("yyyyMMdd");       // 8 digits
            string randomPart = new Random().Next(10000, 99999).ToString(); // 5 digits
            return datePart + randomPart;
        }
    }
}
