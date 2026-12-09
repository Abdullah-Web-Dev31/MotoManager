using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.InstrumentDisplayTypesdto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{


    public class InstrumentDisplayTypesData
    {
        public static async Task<InstrumentDisplayTypesDTO> GetInstrumentDisplayTypeByID(int InstrumentDisplayTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[InstrumentDisplayType_SP_GetInstrumentDisplayTypeByID]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@InstrumentDisplayTypeID", InstrumentDisplayTypeID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new InstrumentDisplayTypesDTO(
                                    instrumentDisplayTypeID: reader.GetInt32(0),
                                    instrumentDisplayTypeName: reader.GetString(1)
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


        public static async Task<InstrumentDisplayTypesDTO> GetInstrumentDisplayTypeByName(string InstrumentDisplayTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[InstrumentDisplayType_SP_GetInstrumentDisplayTypeByName]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@InstrumentDisplayTypeName", InstrumentDisplayTypeName);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new InstrumentDisplayTypesDTO(
                                    instrumentDisplayTypeID: reader.GetInt32(0),
                                    instrumentDisplayTypeName: reader.GetString(1)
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


        public static async Task<bool> IsInstrumentDisplayTypeExistsByID(int InstrumentDisplayTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[InstrumentDisplayType_SP_IsInstrumentDisplayTypeByIDExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@InstrumentDisplayTypeID", InstrumentDisplayTypeID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on InstrumentDisplayTypeID.", ex);
            }
        }


        public static async Task<bool> IsInstrumentDisplayTypeExistsByName(string InstrumentDisplayTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[InstrumentDisplayType_SP_IsInstrumentDisplayTypeByNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@InstrumentDisplayTypeName", InstrumentDisplayTypeName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on InstrumentDisplayTypeName.", ex);
            }
        }


        public static async Task<bool> Update(InstrumentDisplayTypesDTO instrumentDisplayType)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[InstrumentDisplayType_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@InstrumentDisplayTypeID", instrumentDisplayType.InstrumentDisplayTypeID);
                        command.Parameters.AddWithValue("@InstrumentDisplayTypeName", instrumentDisplayType.InstrumentDisplayTypeName);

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


        public static async Task<bool> Delete(int InstrumentDisplayTypeID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[InstrumentDisplayType_SP_Delete]", con))
                    {
                        comm.CommandType = System.Data.CommandType.StoredProcedure;
                        comm.Parameters.AddWithValue("@InstrumentDisplayTypeID", InstrumentDisplayTypeID);

                        await con.OpenAsync();

                        int rowsAffected = await comm.ExecuteNonQueryAsync();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the InstrumentDisplayType", ex);
            }
        }


        public static async Task<List<InstrumentDisplayTypesDTO>> GetAllInstrumentDisplayTypes()
        {
            List<InstrumentDisplayTypesDTO> instrumentDisplayTypes = new List<InstrumentDisplayTypesDTO>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[InstrumentDisplayType_SP_GetAllInstrumentDisplayTypes]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                instrumentDisplayTypes.Add(new InstrumentDisplayTypesDTO(
                                    instrumentDisplayTypeID: reader.GetInt32(0),
                                    instrumentDisplayTypeName: reader.GetString(1)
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

            return instrumentDisplayTypes;
        }


        public static async Task<int> AddNew(string InstrumentDisplayTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[InstrumentDisplayType_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        cmd.Parameters.AddWithValue("@InstrumentDisplayTypeName", InstrumentDisplayTypeName);

                        SqlParameter parameter = new SqlParameter("@InstrumentDisplayTypeID", SqlDbType.Int)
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


        public static async Task<List<string>> GetAllInstrumentDisplayTypesOnlyNames()
        {
            List<string> instrumentDisplayTypes = new List<string>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[InstrumentDisplayType_SP_GetAllInstrumentDisplayTypesOnlyNames]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                instrumentDisplayTypes.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return instrumentDisplayTypes;
        }
    }


}


