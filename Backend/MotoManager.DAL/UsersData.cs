using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.Userdto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs
{
    public class UsersData
    {



        public static async Task<UserLoginInfoDTO> LoginRequest(string UserInput)
        {
            UserLoginInfoDTO DTO = null;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("Usr_SP_LoginRequest", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@UserInput", UserInput);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                DTO = new UserLoginInfoDTO(
                                    Reader.GetInt32(Reader.GetOrdinal("UserID")),
                                    Reader.GetInt32(Reader.GetOrdinal("PersonID")),
                                    Reader.GetString(Reader.GetOrdinal("UserName")),
                                    Reader.GetString(Reader.GetOrdinal("RoleName")),
                                    Reader.GetString(Reader.GetOrdinal("Email")),
                                    Reader.GetString(Reader.GetOrdinal("PasswordHash"))
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return DTO;
        }

        public static async Task<int> AddNewUserFromDashord(AddUSerDashordDTO userDTO)
        {
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Usr_SP_AddNewUserFromDashboard]", conn))
                    {
                        await conn.OpenAsync();
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FirstName", userDTO.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", userDTO.LastName);
                        cmd.Parameters.AddWithValue("@PhoneNumber", userDTO.PhoneNumber);

                        SqlParameter parameter = new SqlParameter("@UserID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output,
                        };
                        cmd.Parameters.Add(parameter);

                        await cmd.ExecuteNonQueryAsync();
                        return (int)parameter.Value;

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurd while adding user", ex);
            }
            return -1;
        }


        public static async Task<int> AddNewUserOnline(AddUserDTO userDTO)
        {
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Usr_SP_AddNewUserOnline]", conn))
                    {
                        await conn.OpenAsync();
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FirstName", userDTO.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", userDTO.LastName);
                        cmd.Parameters.AddWithValue("@PhoneNumber", userDTO.PhoneNumber);
                        cmd.Parameters.AddWithValue("@UserName", userDTO.UserName);
                        cmd.Parameters.AddWithValue("@PasswordHash", userDTO.PasswordHash);
                        cmd.Parameters.AddWithValue("@Email", userDTO.Email);

                        SqlParameter parameter = new SqlParameter("@UserID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output,
                        };
                        cmd.Parameters.Add(parameter);

                        await cmd.ExecuteNonQueryAsync();
                        return (int)parameter.Value;

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurd while adding user", ex);
            }
        }

        public static async Task<List<UserOfflineDTO>> GetAllUserWhereHasntAccount()
        {
            List<UserOfflineDTO> users = new List<UserOfflineDTO>();
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Usr_SP_GetAllUserByOffline]", con))
                    {

                        cmd.CommandType = CommandType.StoredProcedure;
                        await con.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {

                            while (await reader.ReadAsync())
                            {
                                users.Add(new UserOfflineDTO(reader.GetInt32(reader.GetOrdinal("UserID")), reader.GetInt32(reader.GetOrdinal("PersonID")),
                                    reader.GetString(reader.GetOrdinal("FullName")), reader.GetString(reader.GetOrdinal("PhoneNumber"))));
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {

                throw new Exception("Error occurd while getting data", ex);
            }
            return users;
        }

        public static async Task<List<UserOnlineDTO>> GetAllUserWhereDoseHaveAccount()
        {
            List<UserOnlineDTO> users = new List<UserOnlineDTO>();
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Usr_SP_GetAllUserByOnline]", con))
                    {

                        cmd.CommandType = CommandType.StoredProcedure;
                        await con.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {

                            while (await reader.ReadAsync())
                            {
                                users.Add(new UserOnlineDTO(reader.GetInt32(reader.GetOrdinal("UserID")), reader.GetInt32(reader.GetOrdinal("PersonID")),
                                    reader.GetString(reader.GetOrdinal("FullName")), reader.GetString(reader.GetOrdinal("UserName")), reader.GetString(reader.GetOrdinal("Email")), reader.GetString(reader.GetOrdinal("PhoneNumber"))));
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {

                throw new Exception("Error occurd while getting data", ex);
            }
            return users;
        }
        public static async Task<UserForPersonInfoDTO?> GetUserByUserIdWithPersonInfo(int UserID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_GetUserByIDForPersonInfo]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@UserID", UserID);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UserForPersonInfoDTO(
                                    userID: reader.GetInt32(0),
                                    fullName: reader.GetString(1),
                                    username: reader.GetString(2),
                                    phoneNumber: reader.GetString(3),
                                    email: reader.GetString(4)
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

            return null;
        }
        public static async Task<UserForPersonInfoDTO?> GetUserByPersonIdWithPersonInfo(int PersonID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_GetUserByPersonIDForPersonInfo]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@PersonID", PersonID);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UserForPersonInfoDTO(
                                    userID: reader.GetInt32(0),
                                    fullName: reader.GetString(1),
                                    username: reader.GetString(2),
                                    phoneNumber: reader.GetString(3),
                                    email: reader.GetString(4)
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

            return null;
        }

        public static async Task<UserForPersonInfoDTO?> GetUserByUsername(string  Username)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_GetUserByUsername]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@UserName", Username);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UserForPersonInfoDTO(
                                    userID: reader.GetInt32(0),
                                    fullName: reader.GetString(1),
                                    username: reader.GetString(2),
                                    phoneNumber: reader.GetString(3),
                                    email: reader.GetString(4)
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }

            return null;
        }


        public static async Task<UserInfoDTO?> GetUserByUserID(int UserID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_GetUserByIDForUserInfo]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@UserID", UserID);
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UserInfoDTO(userID: reader.GetInt32(0), userName: reader.GetString(1), personID: reader.GetInt32(2),
                                    createdAt: reader.GetDateTime(3), email: reader.GetString(4));
                            }

                        }
                    }
                }
            }
            catch (Exception ex) 
            { throw new Exception(ex.Message); }
            return null;
        }

        

        public static async Task<bool >IsEmailExists(string Email)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_IsEmailExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@Email", Email);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on email.", ex);
            }
        }


        

        public static async Task<bool> IsUserExists(int UserID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_IsUserExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@UserID", UserID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on email.", ex);
            }
        }

        public static async Task<bool> IsUserNameExists(string UserName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_IsUserNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@UserName", UserName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on Username.", ex);
            }
        }

        


            public static async Task<bool> DoseMatchPassword( int UserID,string Password)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_DoseMatchTheCureentPassword]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@Passwordhash", Password);
                        command.Parameters.AddWithValue("@UserID", UserID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on Password.", ex);
            }
        }

        public static async Task<bool> IsUserAdmin(int UserID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_IsUserAdmin]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@UserID", UserID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on email.", ex);
            }
        }

        public static async Task<bool> IsPersonUser(int PersonID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_IsPersonAUser]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@PersonID", PersonID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on email.", ex);
            }
        }


        public static async Task<bool> IsPersonAdmin(int PersonID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_IsPersonAdmin]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@PersonID", PersonID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on email.", ex);
            }
        }

        public static async Task<UserInfoDTO?> GetUserByPersonID(int PersonID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_GetUserByPersonIDForUserInfo]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@PersonID", PersonID);
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UserInfoDTO(userID: reader.GetInt32(0), userName: reader.GetString(1), personID: reader.GetInt32(2),
                                    createdAt: reader.GetDateTime(3), email: reader.GetString(4));
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            { throw new Exception(ex.Message); }
            return null;
        }


        public static async Task<bool> ChangePassword(int UserID, string NewPasswordHash)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_ChangePassword]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@UserID", UserID);
                        command.Parameters.AddWithValue("@NewPasswordHash", NewPasswordHash);
                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public static async Task<bool> RegisterLoginByEmail(string passwordHash, string email)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_RegisterLoginByEmail]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        command.Parameters.AddWithValue("@Email", email);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while verifying login credentials.", ex);
            }
        }

        public static async Task<bool> RegisterLoginByPhoneNumber(string passwordHash, string phoneNumber)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_RegisterLoginByPhoneNumber]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while verifying login credentials.", ex);
            }
        }

        public static async Task<bool> RegisterLoginByUsername(string passwordHash, string userName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Usr_SP_RegisterLoginByUsername]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        command.Parameters.AddWithValue("@UserName", userName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while verifying login credentials.", ex);
            }
        }


        public static async Task<UserOfflineDTO?> GetUserByIDForDashord(int UserID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("Usr_SP_GetUserByIDForDashord", connection))
                    {
                        await connection.OpenAsync();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UserID", UserID);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UserOfflineDTO(userID: reader.GetInt32(0), personID: reader.GetInt32(1), fullName: reader.GetString(2), phoneNumber: reader.GetString(3));
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            return null;
        }

        public static async Task<string?> GetCurrentPassword(int userID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("Usr_SP_GetCureentPassword", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                        await con.OpenAsync();

                        object? result = await cmd.ExecuteScalarAsync();

                        if (result == null || result == DBNull.Value)
                            return null;

                        return Convert.ToString(result);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while getting current password.", ex);
            }
        }

    }
}
