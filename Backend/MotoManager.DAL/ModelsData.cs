using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.FuelTypedto;
using MotoManager.DAL.DTOs.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static class ModelsData
    {

        public static async Task<ModelsDTO> GetModelByID(int modelID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Model_SP_GetModelByID]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ModelID", modelID);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new ModelsDTO(modelid: reader.GetInt32(0), modelname: reader.GetString(1));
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

        public static async Task<ModelsDTO> GetModelByName(string modelname)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Model_SP_GetModelByName]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ModelName", modelname);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new ModelsDTO(modelid: reader.GetInt32(0), modelname: reader.GetString(1));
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





        public static async Task<bool> IsModelExistsByID(int modelID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Model_SP_IsModelByIDExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@ModelID", modelID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on model id.", ex);
            }
        }

        public static async Task<bool> IsModelExistsByName(string modelName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Model_SP_IsModelByNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@ModelName", modelName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on fueltypeid.", ex);
            }
        }


        public static async Task<bool> Update(ModelsDTO model)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Model_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@ModelID", model.ModelID);
                        command.Parameters.AddWithValue("@ModelName", model.ModelName);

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



        public static async Task<bool> Delete(int modelID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[Model_SP_Delete]", con))
                    {
                        comm.CommandType = System.Data.CommandType.StoredProcedure;
                        comm.Parameters.AddWithValue("@ModelID", modelID);
                        await con.OpenAsync();
                        int rowsAffected = await comm.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {

                throw new Exception("An error occurred while deleting the Model", ex);
            }
        }

        public static async Task<List<ModelsDTO>> GetAllModela()
        {
            List<ModelsDTO> models = new List<ModelsDTO>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Model_SP_GetAllModels]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                models.Add(new ModelsDTO(modelid: reader.GetInt32(0), modelname: reader.GetString(1)));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return models;

        }

        public static async Task<int> AddNew(string ModelName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Model_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        cmd.Parameters.AddWithValue("@ModelName", ModelName);

                        SqlParameter parameter = new SqlParameter("@ModelID", SqlDbType.Int)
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



        public static async Task<List<string>> GetAllModelsOnlyNames()
        {
            List<string> models = new List<string>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Model_SP_GetAllModelsOnlyNames]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                models.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return models;

        }

    }
}
