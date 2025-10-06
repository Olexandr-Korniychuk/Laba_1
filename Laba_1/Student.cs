using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1
{
    internal class Student: User
    {
        public Student(string userID, string userName, string userSurname, string userEmail, string userPassword, string userLogin, string userPhone, string studentID, string studentGroup, List<string> studentCourses)
            : base(userID, userName, userSurname, userEmail, userPassword, userLogin, userPhone)
        {
           
            Role = UserRole.Student;
        }
    }
    
    
}
