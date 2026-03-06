using System;
using System.Collections.Generic;

namespace GcashClone
{
    public class User
    {
        public string FullName { get; set; }
        public string Pin { get; set; }
        public decimal Balance { get; set; }
        public List<Transaction> TransactionHistory { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string MiddleInitial { get; set; }
        public DateTime Birthday { get; set; }
        public int Age { get; set; }
        public string CpNumber { get; set; }
        public string Email { get; set; }

        public int FailedLoginAttempts { get; set; }
        public bool IsLocked { get; set; }
        public DateTime LockedUntil { get; set; }

        public User()
        {
            TransactionHistory = new List<Transaction>();
            FailedLoginAttempts = 0;
            IsLocked = false;
            LockedUntil = DateTime.MinValue;
        }

        public User(string fullName, string pin)
            : this()
        {
            FullName = fullName;
            Pin = pin;
            Balance = 0.0m;
        }
    }
}
