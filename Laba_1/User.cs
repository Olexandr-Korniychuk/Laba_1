using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1
{
    internal class User
    {
        public string userID;
        public string userName;
        public string userSurname;
        public string userEmail;
        public string userPassword;
        public string userLogin;   
        public string userPhone;
        public UserRole Role;

        public User(string userID, string userName, string userSurname, string userEmail, string userPassword, string userLogin, string userPhone)
        {
            this.userID = userID ?? throw new ArgumentNullException(nameof(userID));
            this.userName = userName ?? throw new ArgumentNullException(nameof(userName));
            this.userSurname = userSurname ?? throw new ArgumentNullException(nameof(userSurname));
            this.userEmail = userEmail ?? throw new ArgumentNullException(nameof(userEmail));
            this.userPassword = userPassword ?? throw new ArgumentNullException(nameof(userPassword));
            this.userLogin = userLogin ?? throw new ArgumentNullException(nameof(userLogin));
            this.userPhone = userPhone ?? throw new ArgumentNullException(nameof(userPhone));
        }
    }
    public enum UserRole
    {
        Admin,
        Teacher,
        Student,
        User
    }
}
