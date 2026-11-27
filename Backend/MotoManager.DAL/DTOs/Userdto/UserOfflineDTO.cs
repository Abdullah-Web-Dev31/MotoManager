using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.Userdto
{

    /// <summary>
    /// this template containinfo that have relation with users that dos not hhave AccountUser Only have from the systrem
    /// </summary>
    public class UserOfflineDTO
    {

        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }


        public UserOfflineDTO(int userID, int personID, string fullName, string phoneNumber)
        {
            UserID = userID;
            PersonID = personID;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}
