using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1
{
    internal class Teacher : User
    {
        public Teacher(string userID, string userName, string userSurname, string userEmail, string userPassword, string userLogin, string userPhone)
            : base(userID, userName, userSurname, userEmail, userPassword, userLogin, userPhone)
        {
            Role = UserRole.Teacher;
        }
    }
    
    
}
