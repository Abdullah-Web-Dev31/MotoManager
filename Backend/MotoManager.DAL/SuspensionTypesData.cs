using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.SuspensionTypesdto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static class SuspensionTypesData
    {


        public static async Task<SuspensionTypesDTO> GetSuspensionTypeByID(int SuspensionTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[SuspensionType_SP_GetSuspensionTypeByID]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SuspensionTypeID", SuspensionTypeID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new SuspensionTypesDTO(
                                    suspensionTypeID: reader.GetInt32(0),
                                    suspensionTypeName: reader.GetString(1)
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

            return null;
        }


        public static async Task<SuspensionTypesDTO> GetSuspensionTypeByName(string SuspensionTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[SuspensionType_SP_GetSuspensionTypeByName]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SuspensionTypeName", SuspensionTypeName);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new SuspensionTypesDTO(
                                    suspensionTypeID: reader.GetInt32(0),
                                    suspensionTypeName: reader.GetString(1)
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

            return null;
        }


        public static async Task<bool> IsSuspensionTypeExistsByID(int SuspensionTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[SuspensionType_SP_IsSuspensionTypeByIDExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@SuspensionTypeID", SuspensionTypeID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on SuspensionTypeID.", ex);
            }
        }


        public static async Task<bool> IsSuspensionTypeExistsByName(string SuspensionTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[SuspensionType_SP_IsSuspensionTypeByNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@SuspensionTypeName", SuspensionTypeName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on SuspensionTypeName.", ex);
            }
        }


        public static async Task<bool> Update(SuspensionTypesDTO suspensionType)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[SuspensionType_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@SuspensionTypeID", suspensionType.SuspensionTypeID);
                        command.Parameters.AddWithValue("@SuspensionTypeName", suspensionType.SuspensionTypeName);

                        int rowsAffected = await command.ExecuteNonQueryAsync();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public static async Task<bool> Delete(int SuspensionTypeID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[SuspensionType_SP_Delete]", con))
                    {
                        comm.CommandType = System.Data.CommandType.StoredProcedure;
                        comm.Parameters.AddWithValue("@SuspensionTypeID", SuspensionTypeID);

                        await con.OpenAsync();

                        int rowsAffected = await comm.ExecuteNonQueryAsync();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the SuspensionType", ex);
            }
        }


        public static async Task<List<SuspensionTypesDTO>> GetAllSuspensionTypes()
        {
            List<SuspensionTypesDTO> suspensionTypes = new List<SuspensionTypesDTO>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[SuspensionType_SP_GetAllSuspensionTypes]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                suspensionTypes.Add(new SuspensionTypesDTO(
                                    suspensionTypeID: reader.GetInt32(0),
                                    suspensionTypeName: reader.GetString(1)
                                ));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return suspensionTypes;
        }


        public static async Task<int> AddNew(string SuspensionTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[SuspensionType_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        cmd.Parameters.AddWithValue("@SuspensionTypeName", SuspensionTypeName);

                        SqlParameter parameter = new SqlParameter("@SuspensionTypeID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output,
                        };

                        cmd.Parameters.Add(parameter);

                        await cmd.ExecuteNonQueryAsync();

                        return Convert.ToInt32(parameter.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return -1;
        }


        public static async Task<List<string>> GetAllSuspensionTypesOnlyNames()
        {
            List<string> suspensionTypes = new List<string>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[SuspensionType_SP_GetAllSuspensionTypesOnlyNames]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                suspensionTypes.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return suspensionTypes;
        }


    }
}
