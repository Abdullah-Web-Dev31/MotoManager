using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.Userdto
{
    /// <summary>
    /// this template contain info for user with more oersonaly info
    /// UserID , FullName ,Phonenumber, userid emal
    /// </summary>
    public class UserForPersonInfoDTO
    {
        public int UserID { get; set; }

        public string FullName { get; set; }

        public string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public UserForPersonInfoDTO(int userID, string fullName, string username, string email, string phoneNumber)
        {
            UserID = userID;
            FullName = fullName;
            Username = username;
            Email = email;
            PhoneNumber = phoneNumber;
        }
    }
}
