using System;
using System.Collections.Generic;
using System.Linq;

namespace GcashClone
{
    public class UserRepository
    {
        private static List<User> _users = new List<User>();

        public static void AddUser(User user)
        {
            _users.Add(user);
        }

        public static User GetUserByCpNumber(string cp)
        {
            return _users.FirstOrDefault(u =>
                u.CpNumber != null &&
                u.CpNumber.Equals(cp, StringComparison.OrdinalIgnoreCase));
        }

        public static bool CpNumberExists(string cp)
        {
            return _users.Any(u =>
                u.CpNumber != null &&
                u.CpNumber.Equals(cp, StringComparison.OrdinalIgnoreCase));
        }

        public static void SeedData()
        {
            if (_users.Count == 0)
            {
                Console.WriteLine("Welcome to Gcash");
                var demo = new User("DEMO USER", "0000")
                {
                    FirstName = "Demo",
                    LastName = "USER",
                    MiddleName = "NA",
                    MiddleInitial = "N",
                    Birthday = DateTime.Now.AddYears(-25),
                    Age = 25,
                    CpNumber = "09912345678",
                    Email = "allysa@gmail.com",
                    FailedLoginAttempts = 0,
                    IsLocked = false,
                    LockedUntil = DateTime.MinValue
                };
                AddUser(demo);
            }
        }
    }
}
