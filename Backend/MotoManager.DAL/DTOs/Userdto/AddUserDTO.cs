using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.Userdto
{

    /// <summary>
    /// this template only  contain data that make add new user from dashord or even online 
    /// You can Put FullName and Phone number and Username and password and email the userid will be initioled by db itself
    /// 
    /// </summary>
    public class AddUserDTO
    {

        public int UserID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }

        public string PasswordHash { get; set; }
        public string Email { get; set; }

        public AddUserDTO (int userID, string firstName, string lastName, string phoneNumber, string userName, string passwordHash, string email)
        {
            UserID = userID;
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            UserName = userName;
            PasswordHash = passwordHash;
            Email = email;
        }
    }
}
