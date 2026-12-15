using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.Statusdto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public class StatusesData
    {
        public static async Task<List<StatusDTO>> GetAllStatuses()
        {
            List<StatusDTO> statuses = new List<StatusDTO>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("Status_SP_GetAllStatuses", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                statuses.Add(new StatusDTO(
                                    reader.GetInt32(reader.GetOrdinal("StatusID")),
                                    reader.GetString(reader.GetOrdinal("StatusName"))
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

            return statuses;
        }


        public static async Task<StatusDTO?> GetStatusByID(int StatusID)
        {
            StatusDTO? status = null;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("Status_SP_GetStatusByID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@StatusID", StatusID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                status = new StatusDTO(
                                    reader.GetInt32(reader.GetOrdinal("StatusID")),
                                    reader.GetString(reader.GetOrdinal("StatusName"))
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

            return status;
        }


        public static async Task<bool> IsStatusByIDExists(int StatusID)
        {
            bool IsFound = false;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("Status_SP_IsStatusByIDExists", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@StatusID", StatusID);

                        SqlParameter returnParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
                        returnParameter.Direction = ParameterDirection.ReturnValue;

                        command.Parameters.Add(returnParameter);

                        await connection.OpenAsync();

                        await command.ExecuteNonQueryAsync();

                        IsFound = Convert.ToInt32(returnParameter.Value) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return IsFound;
        }
    }
}