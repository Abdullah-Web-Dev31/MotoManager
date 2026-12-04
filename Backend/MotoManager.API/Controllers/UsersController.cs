using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.Common;
using MotoManager.DAL.DTOs.Userdto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        /*
        this template contain info about user the retrive {UserID,FullName,UserName,PhoneNumber,Email}By USerID 
                and this allowed to show for useres that already exsits with email and username

        */
        [HttpGet("GetUserByUserIdWithPersonInfo/{UserID}",Name = "GetUserByUserIdWithPersonInfo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserForPersonInfoDTO>> GetUserByUserIdWithPersonInfo(int UserID)
        {
            if (UserID <= 0) return BadRequest($"The input should be greater than zero");

            var user = await Users.GetUserByUserIdWithPersonInfo(UserID);

            if (user == null) return NotFound($"Not found any any user with {UserID} in this comtant");
            return Ok(user);
        }

        /*
       this template contain info about user the retrive {UserID,FullName,UserName,PhoneNumber,Email}By PersonID 
        and this allowed to show for useres that already exsits with email and username
        */
        [HttpGet("GetUserByPersonIdWithPersonInfo/{PersonID}", Name = "GetUserByPersonIdWithPersonInfo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserForPersonInfoDTO>> GetUserByPersonIdWithPersonInfo(int PersonID)
        {
            if (PersonID <= 0) return BadRequest($"The input should br greater than zero");

            var user = await Users.GetUserByPersonIdWithPersonInfo(PersonID);

            if (user == null) return NotFound($"Not found any any user with {PersonID} in this content");
            return Ok(user);
        }

        /*
      this template contain info about user the retrive {UserID,FullName,UserName,PhoneNumber,Email}By Username 
      */
        [HttpGet("GetUserByUsername/{Username}", Name = "GetUserByUsername")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserForPersonInfoDTO>> GetUserByUsername(string Username)
        {
            if (string.IsNullOrWhiteSpace(Username)) return BadRequest($"The input should not  be Empty ");

            var user = await Users.GetUserByUsername(Username);

            if (user == null) return NotFound($"Not found any any user with {Username}");
            return Ok(user);
        }

        /*
     this template contain info about user the retrive {UserID,PersonID,FullName,PhoneNumber} 
     */
        [HttpGet("GetAllUserWhereHasntAccount", Name = "GetAllUserWhereHasntAccount")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserOfflineDTO>> GetAllUserWhereHasntAccount()
        {


            var users = await Users.GetAllUserWhereHasntAccount();

            if (users == null||!users.Any()) return NotFound($"Not found an users");
            return Ok(users);
        }

        /*
     this template contain info about user the retrive {userid,  personid, fullname ,  username ,  email,  phonenumber} 
     */
        [HttpGet("GetAllUserWhereDoseHaveAccount", Name = "GetAllUserWhereDoseHaveAccount")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserOnlineDTO>> GetAllUserWhereDoseHaveAccount()
        {


            var users = await Users.GetAllUserWhereDoseHaveAccount();

            if (users == null||!users.Any()) return NotFound($"Not found an users");
            return Ok(users);
        }


        [HttpGet("IsUserExists/{UserID}",Name ="IsUserExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>>IsUserExists(int UserID)
        {
            if (UserID <= 0)
                return BadRequest("Input should be greater than zero");

            bool IsEsixts = await Users.IsUserExists(UserID);
                return (IsEsixts);
        }


        [HttpGet("IsEmailExists/{Email}", Name = "IsEmailExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> IsEmailExists(string Email)
        {
            if (string.IsNullOrWhiteSpace(Email))
                return BadRequest("Input should not  be Empty");

            bool IsEsixts = await Users.IsEmailExists(Email);
            return (IsEsixts);
        }

        [HttpGet("IsUserNameExists/{Username}", Name = "IsUserNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> IsUserNameExists(string Username)
        {
            if (string.IsNullOrWhiteSpace(Username))
                return BadRequest("Input should not  be Empty");

            bool IsEsixts = await Users.IsUserNameExists(Username);
            return (IsEsixts);
        }


        [HttpGet("IsPersonAdmin/{PersonID}", Name = "IsPersonAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> IsPersonAdmin(int PersonID)
        {
            if (PersonID <= 0)
                return BadRequest("Input should be greater than zero");

            if( !await Users.IsPersonUser(PersonID))
            {
                return NotFound("Not found Person in this contant");
            }

            bool IsAdmin = await Users.IsPersonAdmin(PersonID);
            return (IsAdmin);
        }



        [HttpGet("IsUserAdmin/{UserID}", Name = "IsUserAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> IsUserAdmin(int UserID)
        {
            if (UserID <= 0)
                return BadRequest("Input should be greater than zero");

            if (!await Users.IsUserExists(UserID))
            {
                return NotFound("Not found USer in this contant");
            }

            bool IsAdmin = await Users.IsUserAdmin(UserID);
            return (IsAdmin);
        }


        [HttpGet("IsPersonUser/{PersonID}", Name = "IsPersonUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> IsPersonUser(int PersonID)
        {
            if (PersonID <= 0)
                return BadRequest("Input should be greater than zero");

            

            bool IsUSer = await Users.IsPersonUser(PersonID);
            return (IsUSer);
        }


        [HttpPost("AddNewUserFromDashord", Name = "AddNewUserFromDashord")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddNewUserFromDashord(AddUSerDashordDTO dashordDTO)
        {
            if (dashordDTO == null)
            {
                return BadRequest("the body request Should be fill");
            }

            if (string.IsNullOrWhiteSpace(dashordDTO.FirstName) || string.IsNullOrWhiteSpace(dashordDTO.LastName))
            {
                return BadRequest("The name should not be empty");
            }
            if (string.IsNullOrWhiteSpace(dashordDTO.PhoneNumber))
                return BadRequest("phone number should not be empty");

            if (await People.IsPhoneNumberExists(dashordDTO.PhoneNumber))
            {
                return BadRequest("This number is already Exists");
            }
                
            if(!MotoManager.Common.clsValidatoin.ValidatePhoneNumber(dashordDTO.PhoneNumber))
            {
                return BadRequest("this number dose not match the recomandation");
            }

            Users user = new Users(dashordDTO);

            if(await user.Save())
            {
                return CreatedAtRoute("GetUserByIDForDashord", new {UserID = user.UserID},"USer Added Successfully");
            }

            return StatusCode(500, "Server error");


        }
        [HttpGet("GetUserByIDForDashord/{UserID}",Name = "GetUserByIDForDashord")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserOfflineDTO>> GetUserByIDForDashord (int UserID)

        {
            if (UserID <= 0)
                return BadRequest("Input shold be greater than zero");

            var User = await Users.GetUserByIDForDashord(UserID);
            if (User == null)
                return NotFound($"Not found any id with {UserID}");
            return Ok(User);
        }


        [HttpPost("AddNewFromOnline", Name = "AddNewFromOnline")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddNewFromOnline(AddUserDTO dashordDTO)
        {
            if (dashordDTO == null)
            {
                return BadRequest("the body request Should be fill");
            }

            if (string.IsNullOrWhiteSpace(dashordDTO.FirstName) || string.IsNullOrWhiteSpace(dashordDTO.LastName))
            {
                return BadRequest("The name should not be empty");
            }
            if (string.IsNullOrWhiteSpace(dashordDTO.PhoneNumber))
                return BadRequest("phone number should not be empty");

            if (await People.IsPhoneNumberExists(dashordDTO.PhoneNumber))
            {
                return BadRequest("This number is already Exists");
            }

            if (!MotoManager.Common.clsValidatoin.ValidatePhoneNumber(dashordDTO.PhoneNumber))
            {
                return BadRequest("this number dose not match the recomandation");
            }


            if (string.IsNullOrWhiteSpace(dashordDTO.UserName))
            {
                return BadRequest("UserName should not be empty");
            }

            if (await Users.IsUserNameExists(dashordDTO.UserName))
            {
                return BadRequest("This Username is already exists");
            }

            if(!clsValidatoin.ValidateUsername(dashordDTO.UserName))
            {
                return BadRequest("you should follow the reqeirments to fill username");
            }

            //

            if (string.IsNullOrWhiteSpace(dashordDTO.Email))
            {
                return BadRequest("Email should not be empty");
            }

            if (await Users.IsEmailExists(dashordDTO.Email))
            {
                return BadRequest("This Email is already exists");
            }

            if (!clsValidatoin.ValidateEmail(dashordDTO.Email))
            {
                return BadRequest("you should follow the reqeirments to fill Email");
            }

            if (string.IsNullOrWhiteSpace(dashordDTO.PasswordHash)||!clsValidatoin.ValidatePassword(dashordDTO.PasswordHash))
            {
                return BadRequest("you should follow the reqeirments to fill Password");
            }

            Users user = new Users(dashordDTO);

            if (await user.Save())
            {
                return CreatedAtRoute("GetUserByUserIdWithPersonInfo",new {UserID = user.UserID},"User Added Successfully");
            }

            return StatusCode(500, "Server error");
        }

        [HttpGet("DoseMatchPassword/{UserID}/{CureentPassword}/{NewPassword}",Name = "DoseMatchPassword")]
        public async Task<ActionResult<bool>>ChangePassword(int UserID,string CureentPassword, string NewPassword)
        {
            if (UserID <= 0 || string.IsNullOrWhiteSpace(CureentPassword))
                return BadRequest("Inputs shouldnt be empty or less than zero");

            Console.WriteLine(await Users.GetCurrentPassword(UserID));

            if (! BCrypt.Net.BCrypt.Verify( CureentPassword,await Users.GetCurrentPassword(UserID)))
            {
                return BadRequest("The password dosent match with the origin");
            }
                if(string.IsNullOrWhiteSpace(NewPassword))
                {
                    return BadRequest("New password is empty , its reqeired");
                }
                if(!clsValidatoin.ValidatePassword(NewPassword))
            {
                return BadRequest("Enter a correct PAssword with what reqired");
            }
            if (await Users.ChangePassword(UserID,BCrypt.Net.BCrypt.HashPassword( NewPassword)))
                return Ok(true);
            else
                return Ok(false);
        }
    }
}
