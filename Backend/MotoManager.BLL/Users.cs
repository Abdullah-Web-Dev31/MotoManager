using Microsoft.Data.SqlClient;
using MotoManager.DAL;
using MotoManager.DAL.DTOs;
using MotoManager.DAL.DTOs.Userdto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class Users  : People 
    {

        public int UserID { get; set; }

        public int PersonID { get; set; }
        public string UserName { get; set; }

        private string PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Email { get; set; }


        AddUSerDashordDTO PersonInfo;
        public AddUSerDashordDTO PersonInfoUpdate { get { return new AddUSerDashordDTO(this.UserID, base.FirstName, base.LastName, base.PhoneNumber); } }


        public static async Task<UserLoginInfoDTO> LoginRequest(string UserInput)
        {
            return await UsersData.LoginRequest(UserInput);
        }

        public int RoleID { get; set; } = 1;

        public string RoleName { get; set; } = "User";

        /// <summary>
        /// this constructure for add user by adding account from user Itself
        /// </summary>
      
        /// <param name="userName"></param>
        /// <param name="email"></param>
        /// <param name="passwordHash"></param>
        /// <param name="personInfo"></param>
        public Users(AddUserDTO addUserDTO)
        {
           this.UserName = addUserDTO.UserName;
            this.Email = addUserDTO.Email;
            this.PasswordHash = addUserDTO.PasswordHash;
            base.FirstName = addUserDTO.FirstName;
            base.LastName = addUserDTO.LastName;
            this.PhoneNumber = addUserDTO.PhoneNumber;
            _Mode = enMode.AddNewFromOnline;

        }



        /// <summary>
        /// this constructure will add person by admin and had fullname and phhone number
        /// </summary>
        /// <param name="person"></param>
        public Users(AddUSerDashordDTO person)
        {
            PersonInfo = person;
            _Mode = enMode.AddNewFromDashord;
        }

        private Users(UserInfoDTO userInfo)
        {
            this.UserID = userInfo.UserID;
            this.PersonID = userInfo.PersonID;
            this.UserName = userInfo.UserName; 
            this.Email = userInfo.Email;
            this.CreatedAt = userInfo.CreatedAt;

        }


        public static async Task<Users> FindUSerByUserID(int userID)
        {
            UserInfoDTO? userInfo = await UsersData.GetUserByUserID(userID);

            if (userInfo != null)
                return new Users(userInfo);
            return null;
            
        }


        public static async Task<Users> FindUSerByPersonID(int PersonID)
        {
            UserInfoDTO? userInfo = await UsersData.GetUserByPersonID(PersonID);

            if (userInfo != null)
                return new Users(userInfo);
            return null;

        }

        public  enum enMode {  AddNewFromDashord = 1,AddNewFromOnline = 2, Update=3 }

        public enMode _Mode { get; set; }


        public static async Task<UserForPersonInfoDTO?> GetUserByUserIdWithPersonInfo(int UserID)
        => await UsersData.GetUserByUserIdWithPersonInfo(UserID);

        public static async Task<UserForPersonInfoDTO?> GetUserByPersonIdWithPersonInfo(int PersonID)
        => await UsersData.GetUserByPersonIdWithPersonInfo(PersonID);

        public static async Task<UserForPersonInfoDTO?> GetUserByUsername(string Username)
        =>await UsersData.GetUserByUsername(Username);

        public static async Task<List<UserOfflineDTO>> GetAllUserWhereHasntAccount()
        => await UsersData.GetAllUserWhereHasntAccount();

        public static async Task<List<UserOnlineDTO>> GetAllUserWhereDoseHaveAccount()
        => await UsersData.GetAllUserWhereDoseHaveAccount();

        public static async Task<bool> IsUserExists(int UserID)
        =>await UsersData.IsUserExists(UserID);

        public static async Task<bool> IsEmailExists(string Email)
        => await UsersData.IsEmailExists(Email);

        public static async Task<bool> IsPersonAdmin(int PersonID)
        => await UsersData.IsPersonAdmin(PersonID);

        public static async Task<bool> IsPersonUser(int PersonID)
   => await UsersData.IsPersonUser(PersonID);

        private async Task<bool> _AddNewFromDashhord()
        {
            this.UserID = await UsersData.AddNewUserFromDashord(this.PersonInfo);
            this._Mode = enMode.Update;

            return this.UserID != -1;
        }
        private async Task<bool> _AddNewFromOnline()
        {
            AddUserDTO userDTO = new AddUserDTO(0,base.FirstName,base.LastName,base.PhoneNumber,this.UserName,BCrypt.Net.BCrypt.HashPassword(this.PasswordHash),this.Email);
            this.UserID = await UsersData.AddNewUserOnline(userDTO);
            this._Mode = enMode.Update;
            return this.UserID != -1;
        }



        public static async Task<bool> IsUserAdmin(int UserID)
        => await UsersData.IsUserAdmin(UserID);

        public static async Task<bool> IsUserNameExists(string UserName)
        => await UsersData.IsUserNameExists(UserName);

        public static async Task<bool> RegisterLoginByUsername(string passwordHash, string userName)
        => await UsersData.RegisterLoginByUsername(passwordHash, userName);

        public static async Task<bool> RegisterLoginByEmail(string passwordHash, string email)
=> await UsersData.RegisterLoginByEmail(passwordHash, email);

        public static async Task<bool> RegisterLoginByPhoneNumber(string passwordHash, string phoneNumber)
      => await UsersData.RegisterLoginByPhoneNumber(passwordHash, phoneNumber);

        public static async Task<bool> ChangePassword(int UserID, string NewPasswordHash)
        =>await UsersData.ChangePassword(UserID, NewPasswordHash);


        public async Task<bool>Save()
        {
            return _Mode == enMode.AddNewFromDashord ? await _AddNewFromDashhord() : _Mode == enMode.AddNewFromOnline ? await _AddNewFromOnline() : false;
        }


        public static async Task<UserOfflineDTO?> GetUserByIDForDashord(int UserID)
        => await UsersData.GetUserByIDForDashord(UserID);
        public static async Task<bool> DoseMatchPassword(int UserID,string Password)
        => await UsersData.DoseMatchPassword(UserID,Password);

        public static async Task<string?> GetCurrentPassword(int userID)
        => await UsersData.GetCurrentPassword(userID);

    }
}
