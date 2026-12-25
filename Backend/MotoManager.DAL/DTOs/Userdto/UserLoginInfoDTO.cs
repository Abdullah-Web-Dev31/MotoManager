using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.Userdto
{
    public class UserLoginInfoDTO
    {
        public int UserID { get; set; }
       public int PersonID { get; set; }
      public  string UserName { get; set; }

      public  string RoleName { get; set; } 
      public  string Email { get; set; }  

       public string PasswordHash { get; set; }

        public UserLoginInfoDTO(int userID, int personID, string userName, string roleName, string email,string passwrodHash)
        {
            UserID = userID;
            PersonID = personID;
            UserName = userName;
            RoleName = roleName;
            Email = email;
            PasswordHash = passwrodHash;
        }

    }
}
