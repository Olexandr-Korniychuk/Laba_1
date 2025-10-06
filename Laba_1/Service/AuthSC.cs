using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1.Service
{
    internal class AuthSC
    {
        private readonly List<User> _users;
        public AuthSC()
        {
            _users = new List<User>
            {
                new Admin("1", "Olena", "Ivanova", "olena.ivanova@gmail.com", "olenaAdmin2025", "olenka_admin", "0501234567"),
                new Teacher("2", "Maksym", "Shevchenko", "maksym.shevchenko@gmail.com", "teachMaks2025", "maks_teacher", "0679876543"),
                new Admin("3", "Natalia", "Koval", "natalia.koval@gmail.com", "natAdmin2025", "natalka_admin", "0931122334"),
                new User("4", "Taras", "Petryk", "taras.petryk@gmail.com", "userTaras2025", "taras_user", "0684455667"),

            };

        }
        public User? Authenticate(string login, string password)
        {
            return _users.FirstOrDefault(u => u.userLogin == login && u.userPassword == password);
        }




    }
}
