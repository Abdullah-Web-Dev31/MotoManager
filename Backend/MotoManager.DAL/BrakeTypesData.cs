using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.BrakeTypesdto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public class BrakeTypesData
    {


        public static async Task<BrakeTypesDTO> GetBrakeTypeByID(int BrakeTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[BrakeType_SP_GetBrakeTypeByID]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@BrakeTypeID", BrakeTypeID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new BrakeTypesDTO(
                                    brakeTypeID: reader.GetInt32(0),
                                    brakeTypeName: reader.GetString(1)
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


        public static async Task<BrakeTypesDTO> GetBrakeTypeByName(string BrakeTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[BrakeType_SP_GetBrakeTypeByName]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@BrakeTypeName", BrakeTypeName);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new BrakeTypesDTO(
                                    brakeTypeID: reader.GetInt32(0),
                                    brakeTypeName: reader.GetString(1)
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


        public static async Task<bool> IsBrakeTypeExistsByID(int BrakeTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[BrakeType_SP_IsBrakeTypeByIDExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@BrakeTypeID", BrakeTypeID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on BrakeTypeID.", ex);
            }
        }


        public static async Task<bool> IsBrakeTypeExistsByName(string BrakeTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[BrakeType_SP_IsBrakeTypeByNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@BrakeTypeName", BrakeTypeName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on BrakeTypeName.", ex);
            }
        }


        public static async Task<bool> Update(BrakeTypesDTO brakeType)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[BrakeType_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@BrakeTypeID", brakeType.BrakeTypeID);
                        command.Parameters.AddWithValue("@BrakeTypeName", brakeType.BrakeTypeName);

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


        public static async Task<bool> Delete(int BrakeTypeID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[BrakeType_SP_Delete]", con))
                    {
                        comm.CommandType = System.Data.CommandType.StoredProcedure;
                        comm.Parameters.AddWithValue("@BrakeTypeID", BrakeTypeID);

                        await con.OpenAsync();

                        int rowsAffected = await comm.ExecuteNonQueryAsync();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the BrakeType", ex);
            }
        }


        public static async Task<List<BrakeTypesDTO>> GetAllBrakeTypes()
        {
            List<BrakeTypesDTO> brakeTypes = new List<BrakeTypesDTO>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[BrakeType_SP_GetAllBrakeTypes]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                brakeTypes.Add(new BrakeTypesDTO(
                                    brakeTypeID: reader.GetInt32(0),
                                    brakeTypeName: reader.GetString(1)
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

            return brakeTypes;
        }


        public static async Task<int> AddNew(string BrakeTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[BrakeType_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        cmd.Parameters.AddWithValue("@BrakeTypeName", BrakeTypeName);

                        SqlParameter parameter = new SqlParameter("@BrakeTypeID", SqlDbType.Int)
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


        public static async Task<List<string>> GetAllBrakeTypesOnlyNames()
        {
            List<string> brakeTypes = new List<string>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[BrakeType_SP_GetAllBrakeTypesOnlyNames]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                brakeTypes.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return brakeTypes;
        }


    }
}
