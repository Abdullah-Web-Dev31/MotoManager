using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.MotorcycleModelRidingModedto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static class MotorcycleModelRidingModesData
    {

        public static async Task<int> AddNew(int MotorcycleModelID, int RidingModeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotorcycleModelRidingMode_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();

                        cmd.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);
                        cmd.Parameters.AddWithValue("@RidingModeID", RidingModeID);

                        SqlParameter parameter = new SqlParameter("@MotorcycleModelRidingModelID", SqlDbType.Int)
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


        public static async Task<bool> Delete(int MotorcycleModelID, int RidingModeID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[MotorcycleModelRidingMode_SP_Delete]", con))
                    {
                        comm.CommandType = CommandType.StoredProcedure;

                        comm.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);
                        comm.Parameters.AddWithValue("@RidingModeID", RidingModeID);

                        await con.OpenAsync();

                        int rowsAffected = await comm.ExecuteNonQueryAsync();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the MotorcycleModelRidingMode", ex);
            }
        }


        public static async Task<List<MotorcycleModelRidingModeShowDTO>> GetAllByModelID(int MotorcycleModelID)
        {
            List<MotorcycleModelRidingModeShowDTO> RidingModes = new List<MotorcycleModelRidingModeShowDTO>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotorcycleModelRidingMode_SP_GetAllByModelID]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                RidingModes.Add(new MotorcycleModelRidingModeShowDTO(
                                    motorcycleModelRidingModelID: reader.GetInt32(0),
                                    ridingModeID: reader.GetInt32(1),
                                    ridingModeName: reader.GetString(2)));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return RidingModes;
        }


        public static async Task<List<MotorcycleModelRidingModeDTO>> GetAllByRidingModeID(int RidingModeID)
        {
            List<MotorcycleModelRidingModeDTO> MotorcycleModels = new List<MotorcycleModelRidingModeDTO>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotorcycleModelRidingMode_SP_GetAllByRidingModeID]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@RidingModeID", RidingModeID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                MotorcycleModels.Add(new MotorcycleModelRidingModeDTO(
                                    motorcycleModelRidingModelID: reader.GetInt32(0),
                                    ridingModeID: reader.GetInt32(1),
                                    motorcycleModelID: reader.GetInt32(2)));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return MotorcycleModels;
        }


        public static async Task<bool> IsExistsByID(int MotorcycleModelRidingModelID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[MotorcycleModelRidingMode_SP_IsExistsByID]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@MotorcycleModelRidingModelID", MotorcycleModelRidingModelID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on MotorcycleModelRidingModelID.", ex);
            }
        }


        public static async Task<bool> IsExistsByModelIDAndRidingModeID(int MotorcycleModelID, int RidingModeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[MotorcycleModelRidingMode_SP_IsExistsByModelIDAndRidingModeID]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);
                        command.Parameters.AddWithValue("@RidingModeID", RidingModeID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on MotorcycleModelID and RidingModeID.", ex);
            }
        }
    }
}
