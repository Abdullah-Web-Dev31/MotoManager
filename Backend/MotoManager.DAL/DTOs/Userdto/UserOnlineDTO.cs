using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.Userdto
{
    public class UserOnlineDTO
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string FullName { get; set; }

        public string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }


      
        public UserOnlineDTO(int userid,int  personid,string fullname , string username , string email, string phonenumber)
        {
            UserID = userid;
            PersonID = personid;
            FullName = fullname;
            Username = username;
            Email = email;
            PhoneNumber = phonenumber;

        }

    

    }
}
