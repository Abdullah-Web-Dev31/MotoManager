using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.TransmissionTypedto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static class TransmissionTypesData
    {


        public static async Task<TransmissionTypesDTO> GetTransmissionTypeByID(int TransmissionTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Transmission_SP_GetTransmissionTypeByID]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TransmissionTypeID", TransmissionTypeID);
                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new TransmissionTypesDTO(
                                    transmissionTypeID: reader.GetInt32(0),
                                    transmissionTypeName: reader.GetString(1)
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


        public static async Task<TransmissionTypesDTO> GetTransmissionTypeByName(string TransmissionTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Transmission_SP_GetTransmissionTypeByName]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@TransmissionTypeName", TransmissionTypeName);
                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new TransmissionTypesDTO(
                                    transmissionTypeID: reader.GetInt32(0),
                                    transmissionTypeName: reader.GetString(1)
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


        public static async Task<bool> IsTransmissionTypeExistsByID(int TransmissionTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Transmission_SP_IsTransmissionTypeByIDExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@TransmissionTypeID", TransmissionTypeID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on TransmissionTypeID.", ex);
            }
        }


        public static async Task<bool> IsTransmissionTypeExistsByName(string TransmissionTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Transmission_SP_IsTransmissionTypeByNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@TransmissionTypeName", TransmissionTypeName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on TransmissionTypeName.", ex);
            }
        }


        public static async Task<bool> Update(TransmissionTypesDTO transmissionType)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Transmission_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@TransmissionTypeID", transmissionType.TransmissionTypeID);
                        command.Parameters.AddWithValue("@TransmissionTypeName", transmissionType.TransmissionTypeName);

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


        public static async Task<bool> Delete(int TransmissionTypeID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[Transmission_SP_Delete]", con))
                    {
                        comm.CommandType = System.Data.CommandType.StoredProcedure;
                        comm.Parameters.AddWithValue("@TransmissionTypeID", TransmissionTypeID);

                        await con.OpenAsync();

                        int rowsAffected = await comm.ExecuteNonQueryAsync();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the TransmissionType", ex);
            }
        }


        public static async Task<List<TransmissionTypesDTO>> GetAllTransmissionTypes()
        {
            List<TransmissionTypesDTO> transmissionTypes = new List<TransmissionTypesDTO>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Transmission_SP_GetAllTransmissionTypes]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                transmissionTypes.Add(new TransmissionTypesDTO(
                                    transmissionTypeID: reader.GetInt32(0),
                                    transmissionTypeName: reader.GetString(1)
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

            return transmissionTypes;
        }


        public static async Task<int> AddNew(string TransmissionTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Transmission_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        cmd.Parameters.AddWithValue("@TransmissionTypeName", TransmissionTypeName);

                        SqlParameter parameter = new SqlParameter("@TransmissionTypeID", SqlDbType.Int)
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


        public static async Task<List<string>> GetAllTransmissionTypesOnlyNames()
        {
            List<string> transmissionTypes = new List<string>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Transmission_SP_GetAllTransmissionTypesOnlyNames]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                transmissionTypes.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return transmissionTypes;
        }

    }
}
