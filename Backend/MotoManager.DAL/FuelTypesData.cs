using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.FuelTypedto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static class FuelTypesData
    {

        public static async Task<FuelTypeDTO> GetFuelTypeByID(int fueltypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Fuel_SP_GetFuelTypeByID]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FuelTypeID", fueltypeID);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new FuelTypeDTO(fuelTypeID: reader.GetInt32(0), fuelTypeName: reader.GetString(1));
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

        public static async Task<FuelTypeDTO> GetFuelTypeByName(string fueltypename)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Fuel_SP_GetFuelTypeByName]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FuelTypeName", fueltypename);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new FuelTypeDTO(fuelTypeID: reader.GetInt32(0), fuelTypeName: reader.GetString(1));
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


        


        public static async Task<bool> IsFuelTypeExistsByID(int fueltypeID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Fuel_SP_IsFuelTypeByIDExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@FuelTypeID", fueltypeID);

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

        public static async Task<bool> IsFuelTypeExistsByName(string fueltypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Fuel_SP_IsFuelTypeByNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@FuelTypeName", fueltypeName);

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


        public static async Task<bool>Update(FuelTypeDTO fueltype)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Fuel_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@FuelTypeID", fueltype.FuelTypeID);
                        command.Parameters.AddWithValue("@FuelTypeName", fueltype.FuelTypeName);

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

        

        public static async Task<bool> Delete(int FueltypeID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[Fuel_SP_Delete]", con))
                    {
                        comm.CommandType = System.Data.CommandType.StoredProcedure;
                        comm.Parameters.AddWithValue("@FuelTypeID", FueltypeID);
                        await con.OpenAsync();
                        int rowsAffected = await comm.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {

                throw new Exception("An error occurred while deleting the type of fuel.", ex);
            }
        }

        public static async Task<List<FuelTypeDTO>> GetAllFuelTypes()
        {
            List<FuelTypeDTO> fueltypes = new List<FuelTypeDTO>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Fuel_SP_GetAllFuelTypes]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                fueltypes.Add(new FuelTypeDTO (fuelTypeID: reader.GetInt32(0), fuelTypeName: reader.GetString(1)));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return fueltypes;

        }

        public static async Task<int> AddNew(string FuelTypeName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Fuel_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        cmd.Parameters.AddWithValue("@FuelTypeName", FuelTypeName);

                        SqlParameter parameter = new SqlParameter("@FuelTypeID", SqlDbType.Int)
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

        

        public static async Task<List<string>> GetAllFuelTypesOnlyNames()
        {
            List<string> fueltypes = new List<string>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("Fuel_SP_GetAllFuelTypesOnlyNames", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                fueltypes.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return fueltypes;

        }

    }
}
