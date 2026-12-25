using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.LoginDTO
{
    public class LoginRequest
    {

        public string UserInput { get; set; }
        public string PasswordHash { get; set; }


    }
}
