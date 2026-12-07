using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.EngineTypesdto;
using MotoManager.DAL.DTOs.FuelTypedto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public class EngineTypesData
    {



        public static async Task<EngineDTO> GetEngineByID(int EngineTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[EngineType_SP_GetEngineByID]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EngineTypeID", EngineTypeID);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new EngineDTO(enginttypeID: reader.GetInt32(0), engineTypeName: reader.GetString(1));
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

        public static async Task<EngineDTO> GetEngineByName(string EngineTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[EngineType_SP_GetEngineByName]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EngineTypeName", EngineTypeName);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new EngineDTO(enginttypeID: reader.GetInt32(0), engineTypeName: reader.GetString(1));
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





        public static async Task<bool> IsEngineExistsByID(int EngineTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[EngineType_SP_IsEngineByIDExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@EngineTypeID", EngineTypeID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on Engineid.", ex);
            }
        }

        public static async Task<bool> IsEngineExistsByName(string EngineTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[EngineType_SP_IsEngineByNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@EngineTypeName", EngineTypeName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on EngineTypeName.", ex);
            }
        }


        public static async Task<bool> Update(EngineDTO Engine)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[EngineType_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@EngineTypeID", Engine.EngineTypeID);
                        command.Parameters.AddWithValue("@EngineTypeName", Engine.EngineTypeName);

                        object rowaffect = await command.ExecuteNonQueryAsync();
                        return (int)rowaffect > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }



        public static async Task<bool> Delete(int EngineTypeID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[EngineType_SP_Delete]", con))
                    {
                        comm.CommandType = System.Data.CommandType.StoredProcedure;
                        comm.Parameters.AddWithValue("@EngineTypeID", EngineTypeID);
                        await con.OpenAsync();
                        int rowsAffected = await comm.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {

                throw new Exception("An error occurred while deleting the type of Engine.", ex);
            }
        }

        public static async Task<List<EngineDTO>> GetAllEngines()
        {
            List<EngineDTO> Enginedto = new List<EngineDTO>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[EngineTypae_SP_GetAllEngines]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Enginedto.Add(new EngineDTO(enginttypeID: reader.GetInt32(0), engineTypeName: reader.GetString(1)));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return Enginedto;

        }

        public static async Task<int> AddNew(string EngineTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[EngineType_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        cmd.Parameters.AddWithValue("@EngineTypeName", EngineTypeName);

                        SqlParameter parameter = new SqlParameter("@EngineTypeID", SqlDbType.Int)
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
                throw new Exception(ex.Message);
            }
            return -1;
        }



        public static async Task<List<string>> GetAllEngineTypesOnlyNames()
        {
            List<string> engineType = new List<string>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[EngineType_SP_GetAllEnginesOnlyNames]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                engineType.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return engineType;

        }

    }
}
