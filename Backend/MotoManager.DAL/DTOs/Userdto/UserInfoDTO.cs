using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.Userdto
{

    /// <summary>
    /// this template contain info Like UserID Person ID ,username email created at Role.
    /// 
    /// </summary>
    public class UserInfoDTO
    {

        public int UserID { get; set; }
        public string UserName { get; set; }
        public int PersonID { get; set; }

       public DateTime CreatedAt { get; set; }

        
        public string Email { get; set; }

        public UserInfoDTO(int userID, string userName, int personID, DateTime createdAt, string email)
        {
            UserID = userID;
            UserName = userName;
            PersonID = personID;
            CreatedAt = createdAt;
            Email = email;
        }
    }
}
