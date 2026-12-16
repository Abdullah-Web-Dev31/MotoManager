using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.MotorcycleItemsCreatdto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public  static  class MotorcycleItemsData
    {


        public static async Task<bool> IsMotoModelExistsByVIN(string VIN)
        {
            bool IsFound = false;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_IsMotoModelExistsByVIN", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@VIN", VIN);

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

        public static async Task<bool> IsMotoModelExistsByEngineNumber(string EngineNumber)
        {
            bool IsFound = false;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_IsMotoModelExistsByEngineNumber", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@EngineNumber", EngineNumber);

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


        public static async Task<bool> IsMotoModelExistsByItemID(int MotorcycleItemID)
        {
            bool IsFound = false;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_IsMotoModelExistsByItemID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);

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

        public static async Task<bool> IsMotoModelExistsByModelID(int MotorcycleModelID)
        {
            bool IsFound = false;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_IsMotoModelExistsByModelID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);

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


        public static async Task<int> AddNew(MotorcycleItemsCreatDTO motorcycleItem)
        {
            int MotorcycleItemID = -1;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_AddNew", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleModelID", motorcycleItem.MotorcycleModelID);
                        command.Parameters.AddWithValue("@VIN", motorcycleItem.VIN);
                        command.Parameters.AddWithValue("@EngineNumber", motorcycleItem.EngineNumber);
                        command.Parameters.AddWithValue("@Color", motorcycleItem.Color);
                        command.Parameters.AddWithValue("@Mileage", motorcycleItem.Mileage);
                        command.Parameters.AddWithValue("@SellingPrice", motorcycleItem.SellingPrice);
                        command.Parameters.AddWithValue("@Condition", motorcycleItem.Condition);
                        command.Parameters.AddWithValue("@StatusID", (object?)motorcycleItem.StatusID ?? DBNull.Value);

                        SqlParameter outputParameter = new SqlParameter("@MotorcycleItemID", SqlDbType.Int);
                        outputParameter.Direction = ParameterDirection.Output;

                        command.Parameters.Add(outputParameter);

                        await connection.OpenAsync();

                        await command.ExecuteNonQueryAsync();

                        MotorcycleItemID = Convert.ToInt32(outputParameter.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return MotorcycleItemID;
        }

        public static async Task<bool> Update(MotorcycleItemsModifyDTO motorcycleItem)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_UpdateByItemID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleItemID", motorcycleItem.MotorcycleItemID);
                        command.Parameters.AddWithValue("@MotorcycleModelID", motorcycleItem.MotorcycleModelID);
                        command.Parameters.AddWithValue("@VIN", motorcycleItem.VIN);
                        command.Parameters.AddWithValue("@EngineNumber", motorcycleItem.EngineNumber);
                        command.Parameters.AddWithValue("@Color", motorcycleItem.Color);
                        command.Parameters.AddWithValue("@Mileage", motorcycleItem.Mileage);
                        command.Parameters.AddWithValue("@SellingPrice", motorcycleItem.SellingPrice);
                        command.Parameters.AddWithValue("@Condition", motorcycleItem.Condition);
                        command.Parameters.AddWithValue("@StatusID", (object?)motorcycleItem.StatusID ?? DBNull.Value);

                        await connection.OpenAsync();

                        int rowEffected = await command.ExecuteNonQueryAsync();

                        return rowEffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public static async Task<bool> DeleteByItemID(int MotorcycleItemID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_DeleteByItemID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);

                        await connection.OpenAsync();

                        int rowEffected = await command.ExecuteNonQueryAsync();

                        return rowEffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static async Task<bool> SetConditionByItemID(int MotorcycleItemID, byte Condition)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_SetConditionByItemID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);
                        command.Parameters.AddWithValue("@Condition", Condition);

                        await connection.OpenAsync();

                        int rowEffected = await command.ExecuteNonQueryAsync();

                        return rowEffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static async Task<bool> SetStatusByItemID(int MotorcycleItemID, int? StatusID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_SetStatusByItemID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);
                        command.Parameters.AddWithValue("@StatusID", (object?)StatusID ?? DBNull.Value);

                        await connection.OpenAsync();

                        int rowEffected = await command.ExecuteNonQueryAsync();

                        return rowEffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static async Task<MotorcycleItemsInfoDTO?> GetByItemID(int MotorcycleItemID)
        {
            MotorcycleItemsInfoDTO? motorcycleItem = null;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_GetByItemID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                motorcycleItem = new MotorcycleItemsInfoDTO(
                                    reader.GetInt32(reader.GetOrdinal("MotorcycleItemID")),
                                    reader.GetInt32(reader.GetOrdinal("MotorcycleModelID")),
                                    reader.GetString(reader.GetOrdinal("VIN")),
                                    reader.GetString(reader.GetOrdinal("EngineNumber")),
                                    reader.GetString(reader.GetOrdinal("Color")),
                                    reader.GetInt32(reader.GetOrdinal("Mileage")),
                                    reader.GetDecimal(reader.GetOrdinal("SellingPrice")),
                                    reader.GetString(reader.GetOrdinal("ConditionName")),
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

            return motorcycleItem;
        }

        public static async Task<MotorcycleItemsModifyDTO?> GetByItemID_ForModify(int MotorcycleItemID)
        {
            MotorcycleItemsModifyDTO? motorcycleItem = null;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_GetByItemID_ForModify", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                motorcycleItem = new MotorcycleItemsModifyDTO(
                                    reader.GetInt32(reader.GetOrdinal("MotorcycleItemID")),
                                    reader.GetInt32(reader.GetOrdinal("MotorcycleModelID")),
                                    reader.GetString(reader.GetOrdinal("VIN")),
                                    reader.GetString(reader.GetOrdinal("EngineNumber")),
                                    reader.GetString(reader.GetOrdinal("Color")),
                                    reader.GetInt32(reader.GetOrdinal("Mileage")),
                                    reader.GetDecimal(reader.GetOrdinal("SellingPrice")),
                                    reader.GetByte(reader.GetOrdinal("Condition")),
                                    reader.IsDBNull(reader.GetOrdinal("StatusID"))
                                        ? null
                                        : reader.GetInt32(reader.GetOrdinal("StatusID"))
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

            return motorcycleItem;
        }
        public static async Task<int> GetTotalCountByModelID(int MotorcycleModelID)
        {
            int TotalCount = 0;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_GetTotalCountByModelID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);

                        await connection.OpenAsync();

                        TotalCount = Convert.ToInt32(await command.ExecuteScalarAsync());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return TotalCount;
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetAllItemsByModelIDWithoutConditionAndStatus(int MotorcycleModelID)
        {
            List<MotorcycleItemsInfoDTO> motorcycleItems = new List<MotorcycleItemsInfoDTO>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_GetAllByModelID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                motorcycleItems.Add(new MotorcycleItemsInfoDTO(
                                    reader.GetInt32(reader.GetOrdinal("MotorcycleItemID")),
                                    reader.GetInt32(reader.GetOrdinal("MotorcycleModelID")),
                                    reader.GetString(reader.GetOrdinal("VIN")),
                                    reader.GetString(reader.GetOrdinal("EngineNumber")),
                                    reader.GetString(reader.GetOrdinal("Color")),
                                    reader.GetInt32(reader.GetOrdinal("Mileage")),
                                    reader.GetDecimal(reader.GetOrdinal("SellingPrice")),
                                    reader.GetString(reader.GetOrdinal("ConditionName")),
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

            return motorcycleItems;
        }

        public static async Task<int> GetCountByModelIDBy(int MotorcycleModelID, byte Condition, int StatusID)
        {
            int Count = 0;

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_GetCountByModelID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);
                        command.Parameters.AddWithValue("@Condition", Condition);
                        command.Parameters.AddWithValue("@StatusID", StatusID);

                        await connection.OpenAsync();

                        Count = Convert.ToInt32(await command.ExecuteScalarAsync());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return Count;
        }
        public static async Task<List<MotorcycleItemsInfoDTO>> GetAllItemsByModelIDBy(int MotorcycleModelID, byte Condition, int StatusID)
        {
            List<MotorcycleItemsInfoDTO> motorcycleItems = new List<MotorcycleItemsInfoDTO>();

            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("MotoItem_SP_GetAllItemsByModelID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);
                        command.Parameters.AddWithValue("@Condition", Condition);
                        command.Parameters.AddWithValue("@StatusID", StatusID);

                        await connection.OpenAsync();

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                motorcycleItems.Add(new MotorcycleItemsInfoDTO(
                                    reader.GetInt32(reader.GetOrdinal("MotorcycleItemID")),
                                    reader.GetInt32(reader.GetOrdinal("MotorcycleModelID")),
                                    reader.GetString(reader.GetOrdinal("VIN")),
                                    reader.GetString(reader.GetOrdinal("EngineNumber")),
                                    reader.GetString(reader.GetOrdinal("Color")),
                                    reader.GetInt32(reader.GetOrdinal("Mileage")),
                                    reader.GetDecimal(reader.GetOrdinal("SellingPrice")),
                                    reader.GetString(reader.GetOrdinal("ConditionName")),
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

            return motorcycleItems;
        }

    }
}
