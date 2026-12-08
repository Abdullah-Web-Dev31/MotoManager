using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.CoolingTypesdto;
using MotoManager.DAL.DTOs.FuelTypedto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public class CoolingTypesData
    {

        public static async Task<CoolingTypesDTO> GetCoolingTypeByID(int CoolingTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Cooling_SP_GetCoolingByID]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CoolingTypeID", CoolingTypeID);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new CoolingTypesDTO(coolingTypeID: reader.GetInt32(0), coolingTypeName: reader.GetString(1));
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

        public static async Task<CoolingTypesDTO> GetCoolingTypeByName(string CoolingTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Cooling_SP_GetCoolingTypeByName]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CoolingTypeName", CoolingTypeName);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new CoolingTypesDTO(coolingTypeID: reader.GetInt32(0), coolingTypeName: reader.GetString(1));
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





        public static async Task<bool> IsCoolingTypeExistsByID(int CoolingTypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Cooling_SP_IsCoolingTypeByIDExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@CoolingTypeID", CoolingTypeID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on CoolingTypeID.", ex);
            }
        }

        public static async Task<bool> IsCoolingTypeExistsByName(string CoolingTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Cooling_SP_IsCoolingTypeByNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@CoolingTypeName", CoolingTypeName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on CoolingTypeName.", ex);
            }
        }


        public static async Task<bool> Update(CoolingTypesDTO coolingType)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Cooling_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@CoolingTypeID", coolingType.CoolingTypeID);
                        command.Parameters.AddWithValue("@CoolingTypeName", coolingType.CoolingTypeName);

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



        public static async Task<bool> Delete(int CoolingTypeID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[Cooling_SP_Delete]", con))
                    {
                        comm.CommandType = System.Data.CommandType.StoredProcedure;
                        comm.Parameters.AddWithValue("@CoolingTypeID", CoolingTypeID);
                        await con.OpenAsync();
                        int rowsAffected = await comm.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {

                throw new Exception("An error occurred while deleting the type of Cooling type.", ex);
            }
        }

        public static async Task<List<CoolingTypesDTO>> GetAllCoolingTypes()
        {
            List<CoolingTypesDTO> coolingType = new List<CoolingTypesDTO>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Cooling_SP_GetAllCoolingTypes]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                coolingType.Add(new CoolingTypesDTO(coolingTypeID: reader.GetInt32(0), coolingTypeName: reader.GetString(1)));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return coolingType;

        }

        public static async Task<int> AddNew(string CoolingTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Cooling_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        cmd.Parameters.AddWithValue("@CoolingTypeName", CoolingTypeName);

                        SqlParameter parameter = new SqlParameter("@CoolingTypeID", SqlDbType.Int)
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



        public static async Task<List<string>> GetAllCoolingTypesOnlyNames()
        {
            List<string> coolingTypes = new List<string>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Cooling_SP_GetAllCoolingTypesOnlyNames]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                coolingTypes.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return coolingTypes;

        }

    }
}
