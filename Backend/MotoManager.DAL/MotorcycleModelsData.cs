using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelCarddto;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelCreatedto;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelUpdatedto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static  class MotorcycleModelsData
    {

        public static async Task<MotorcycleModelCard1DTO> GetInfoForMainMotoModel(int MotorcycleModelID)
        {
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using(SqlCommand cmd = new SqlCommand("MotoModel_SP_GetInfoModelByModelID_Card1", conn))
                    {
                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);
                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new MotorcycleModelCard1DTO(motorcycleModelID: reader.GetInt32(0),
                                                                    brand: reader.GetString(1),
                                                                    modelName: reader.GetString(2),
                                                                    modelYear: reader.GetInt16(3),
                                                                    categoryName: reader.GetString(4),
                                                                    engineCapacityCC: reader.GetInt32(5),
                                                                    basePrice: reader.GetDecimal(6),
                                                                    isAvailable: reader.GetBoolean(7));
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception("An erro occurd while retriving info for model", e);
            }

            return null;

        }


        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModel()
        {

            List<MotorcycleModelCard1DTO> motoModel = new List<MotorcycleModelCard1DTO>();
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotoModel_SP_GetInfoModelForAll_Card1]", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await conn.OpenAsync();

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                motoModel.Add(new MotorcycleModelCard1DTO(motorcycleModelID: reader.GetInt32(0),
                                                                    brand: reader.GetString(1),
                                                                    modelName: reader.GetString(2),
                                                                    modelYear: reader.GetInt16(3),
                                                                    categoryName: reader.GetString(4),
                                                                    engineCapacityCC: reader.GetInt32(5),
                                                                    basePrice: reader.GetDecimal(6),
                                                                    isAvailable: reader.GetBoolean(7)));
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception("An erro occurd while retriving info for All model", e);
            }

            return motoModel;

        }

        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModelByCategoryName(string CategoryName)
        {

            List<MotorcycleModelCard1DTO> motoModel = new List<MotorcycleModelCard1DTO>();
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotoModel_SP_GetInfoModelForAllByCategoryName_Card1]", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await conn.OpenAsync();
                        cmd.Parameters.AddWithValue("@CategoryName", CategoryName);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                motoModel.Add(new MotorcycleModelCard1DTO(motorcycleModelID: reader.GetInt32(0),
                                                                    brand: reader.GetString(1),
                                                                    modelName: reader.GetString(2),
                                                                    modelYear: reader.GetInt16(3),
                                                                    categoryName: reader.GetString(4),
                                                                    engineCapacityCC: reader.GetInt32(5),
                                                                    basePrice: reader.GetDecimal(6),
                                                                    isAvailable: reader.GetBoolean(7)));
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception("An erro occurd while retriving info for All model", e);
            }

            return motoModel;

        }


        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModelByBrand(string Brand)
        {

            List<MotorcycleModelCard1DTO> motoModel = new List<MotorcycleModelCard1DTO>();
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotoModel_SP_GetInfoModelForAllByBrand_Card1]", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await conn.OpenAsync();
                        cmd.Parameters.AddWithValue("@Brand", Brand);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                motoModel.Add(new MotorcycleModelCard1DTO(motorcycleModelID: reader.GetInt32(0),
                                                                    brand: reader.GetString(1),
                                                                    modelName: reader.GetString(2),
                                                                    modelYear: reader.GetInt16(3),
                                                                    categoryName: reader.GetString(4),
                                                                    engineCapacityCC: reader.GetInt32(5),
                                                                    basePrice: reader.GetDecimal(6),
                                                                    isAvailable: reader.GetBoolean(7)));
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception("An erro occurd while retriving info for All model", e);
            }

            return motoModel;

        }

        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModelByModelName(string ModelName)
        {

            List<MotorcycleModelCard1DTO> motoModel = new List<MotorcycleModelCard1DTO>();
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotoModel_SP_GetInfoModelForAllByModelName_Card1]", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await conn.OpenAsync();
                        cmd.Parameters.AddWithValue("@ModelName", ModelName);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                motoModel.Add(new MotorcycleModelCard1DTO(motorcycleModelID: reader.GetInt32(0),
                                                                    brand: reader.GetString(1),
                                                                    modelName: reader.GetString(2),
                                                                    modelYear: reader.GetInt16(3),
                                                                    categoryName: reader.GetString(4),
                                                                    engineCapacityCC: reader.GetInt32(5),
                                                                    basePrice: reader.GetDecimal(6),
                                                                    isAvailable: reader.GetBoolean(7)));
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception("An erro occurd while retriving info for All model", e);
            }

            return motoModel;

        }

        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModelByFuelTypeName(string FuelTypeName)
        {

            List<MotorcycleModelCard1DTO> motoModel = new List<MotorcycleModelCard1DTO>();
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotoModel_SP_GetInfoModelForAllByFuelTypeName_Card1]", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await conn.OpenAsync();
                        cmd.Parameters.AddWithValue("@FuelTypeName", FuelTypeName);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                motoModel.Add(new MotorcycleModelCard1DTO(motorcycleModelID: reader.GetInt32(0),
                                                                    brand: reader.GetString(1),
                                                                    modelName: reader.GetString(2),
                                                                    modelYear: reader.GetInt16(3),
                                                                    categoryName: reader.GetString(4),
                                                                    engineCapacityCC: reader.GetInt32(5),
                                                                    basePrice: reader.GetDecimal(6),
                                                                    isAvailable: reader.GetBoolean(7)));
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception("An erro occurd while retriving info for All model", e);
            }

            return motoModel;

        }


        public static async Task<int> AddNewMotoModel(MotorcycleModelsCreatDTO motorcycleModel)
        {
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotoModel_SP_AddNew]", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        cmd.Parameters.Add("@MotorcycleModelID", SqlDbType.Int).Direction = ParameterDirection.Output;

                        cmd.Parameters.AddWithValue("@Brand", motorcycleModel.Brand);
                        cmd.Parameters.AddWithValue("@FuelTypeID", motorcycleModel.FuelTypeID);
                        cmd.Parameters.AddWithValue("@ModelID", motorcycleModel.ModelID);
                        cmd.Parameters.AddWithValue("@CategoryID", motorcycleModel.CategoryID);
                        cmd.Parameters.AddWithValue("@ModelYear", motorcycleModel.ModelYear);
                        cmd.Parameters.AddWithValue("@EngineCapacityCC", motorcycleModel.EngineCapacityCC);
                        cmd.Parameters.AddWithValue("@CylinderCount", motorcycleModel.CylinderCount);
                        cmd.Parameters.AddWithValue("@EngineTypeID", motorcycleModel.EngineTypeID);
                        cmd.Parameters.AddWithValue("@CoolingTypeID", motorcycleModel.CoolingTypeID);
                        cmd.Parameters.AddWithValue("@TransmissionTypeID", motorcycleModel.TransmissionTypeID);
                        cmd.Parameters.AddWithValue("@DriveTypeID", motorcycleModel.DriveTypeID);
                        cmd.Parameters.AddWithValue("@GearCount", motorcycleModel.GearCount);
                        cmd.Parameters.AddWithValue("@WeightKG", motorcycleModel.WeightKG);
                        cmd.Parameters.AddWithValue("@SeatHeightMM", motorcycleModel.SeatHeightMM);
                        cmd.Parameters.AddWithValue("@LengthMM", motorcycleModel.LengthMM);
                        cmd.Parameters.AddWithValue("@WidthMM", motorcycleModel.WidthMM);
                        cmd.Parameters.AddWithValue("@HeightMM", motorcycleModel.HeightMM);
                        cmd.Parameters.AddWithValue("@ABS", motorcycleModel.ABS);
                        cmd.Parameters.AddWithValue("@FrontBrakeTypeID", motorcycleModel.FrontBrakeTypeID);
                        cmd.Parameters.AddWithValue("@RearBrakeTypeID", motorcycleModel.RearBrakeTypeID);
                        cmd.Parameters.AddWithValue("@FrontSuspensionID", motorcycleModel.FrontSuspensionID);
                        cmd.Parameters.AddWithValue("@RearSuspensionID", motorcycleModel.RearSuspensionID);
                        cmd.Parameters.AddWithValue("@BatteryVoltage", motorcycleModel.BatteryVoltage);
                        cmd.Parameters.AddWithValue("@HeadlightTypeID", motorcycleModel.HeadLightTypeID);
                        cmd.Parameters.AddWithValue("@InstrumentDisplayTypeID", motorcycleModel.InstrumentDisplayTypeID);
                        cmd.Parameters.AddWithValue("@TractionControl", motorcycleModel.TractionControl);
                        cmd.Parameters.AddWithValue("@BasePrice", motorcycleModel.BasePrice);

                        await conn.OpenAsync();

                        await cmd.ExecuteNonQueryAsync();

                        return Convert.ToInt32(cmd.Parameters["@MotorcycleModelID"].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding new Motorcycle Model: {ex.Message}", ex);
            }
        }



        public static async Task<bool> UpdateMotorModel(MotorcycleModelsModifyDTO motorcycleModel)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[MotoModel_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@MotorcycleModelID", motorcycleModel.MotorcycleModelID);
                        command.Parameters.AddWithValue("@Brand", motorcycleModel.Brand);
                        command.Parameters.AddWithValue("@FuelTypeID", motorcycleModel.FuelTypeID);
                        command.Parameters.AddWithValue("@ModelID", motorcycleModel.ModelID);
                        command.Parameters.AddWithValue("@CategoryID", motorcycleModel.CategoryID);
                        command.Parameters.AddWithValue("@ModelYear", motorcycleModel.ModelYear);
                        command.Parameters.AddWithValue("@EngineCapacityCC", motorcycleModel.EngineCapacityCC);
                        command.Parameters.AddWithValue("@CylinderCount", motorcycleModel.CylinderCount);
                        command.Parameters.AddWithValue("@EngineTypeID", motorcycleModel.EngineTypeID);
                        command.Parameters.AddWithValue("@CoolingTypeID", motorcycleModel.CoolingTypeID);
                        command.Parameters.AddWithValue("@TransmissionTypeID", motorcycleModel.TransmissionTypeID);
                        command.Parameters.AddWithValue("@DriveTypeID", motorcycleModel.DriveTypeID);
                        command.Parameters.AddWithValue("@GearCount", motorcycleModel.GearCount);
                        command.Parameters.AddWithValue("@WeightKG", motorcycleModel.WeightKG);
                        command.Parameters.AddWithValue("@SeatHeightMM", motorcycleModel.SeatHeightMM);
                        command.Parameters.AddWithValue("@LengthMM", motorcycleModel.LengthMM);
                        command.Parameters.AddWithValue("@WidthMM", motorcycleModel.WidthMM);
                        command.Parameters.AddWithValue("@HeightMM", motorcycleModel.HeightMM);
                        command.Parameters.AddWithValue("@ABS", motorcycleModel.ABS);
                        command.Parameters.AddWithValue("@FrontBrakeTypeID", motorcycleModel.FrontBrakeTypeID);
                        command.Parameters.AddWithValue("@RearBrakeTypeID", motorcycleModel.RearBrakeTypeID);
                        command.Parameters.AddWithValue("@FrontSuspensionID", motorcycleModel.FrontSuspensionID);
                        command.Parameters.AddWithValue("@RearSuspensionID", motorcycleModel.RearSuspensionID);
                        command.Parameters.AddWithValue("@BatteryVoltage", motorcycleModel.BatteryVoltage);
                        command.Parameters.AddWithValue("@HeadLightTypeID", motorcycleModel.HeadLightTypeID);
                        command.Parameters.AddWithValue("@InstrumentDisplayTypeID", motorcycleModel.InstrumentDisplayTypeID);
                        command.Parameters.AddWithValue("@TractionControl", motorcycleModel.TractionControl);
                        command.Parameters.AddWithValue("@BasePrice", motorcycleModel.BasePrice);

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



        public static async Task<MotorcycleModelsModifyDTO?> Find(int MotorcycleModelID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[MotoModel_SP_GetInfoModelByModelID]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new MotorcycleModelsModifyDTO(
                                    reader.GetInt32(reader.GetOrdinal("MotorcycleModelID")),
                                    reader.GetString(reader.GetOrdinal("Brand")),
                                    reader.GetInt32(reader.GetOrdinal("FuelTypeID")),
                                    reader.GetInt32(reader.GetOrdinal("ModelID")),
                                    reader.GetInt32(reader.GetOrdinal("CategoryID")),
                                    reader.GetInt16(reader.GetOrdinal("ModelYear")),
                                    reader.GetInt32(reader.GetOrdinal("EngineCapacityCC")),
                                    reader.GetByte(reader.GetOrdinal("CylinderCount")),
                                    reader.GetInt32(reader.GetOrdinal("EngineTypeID")),
                                    reader.GetInt32(reader.GetOrdinal("CoolingTypeID")),
                                    reader.GetInt32(reader.GetOrdinal("TransmissionTypeID")),
                                    reader.GetInt32(reader.GetOrdinal("DriveTypeID")),
                                    reader.GetByte(reader.GetOrdinal("GearCount")),
                                    reader.GetDecimal(reader.GetOrdinal("WeightKG")),
                                    reader.GetInt16(reader.GetOrdinal("SeatHeightMM")),
                                    reader.GetInt16(reader.GetOrdinal("LengthMM")),
                                    reader.GetInt16(reader.GetOrdinal("WidthMM")),
                                    reader.GetInt16(reader.GetOrdinal("HeightMM")),
                                    reader.GetBoolean(reader.GetOrdinal("ABS")),
                                    reader.GetInt32(reader.GetOrdinal("FrontBrakeTypeID")),
                                    reader.GetInt32(reader.GetOrdinal("RearBrakeTypeID")),
                                    reader.GetInt32(reader.GetOrdinal("FrontSuspensionID")),
                                    reader.GetInt32(reader.GetOrdinal("RearSuspensionID")),
                                    reader.GetDecimal(reader.GetOrdinal("BatteryVoltage")),
                                    reader.GetInt32(reader.GetOrdinal("HeadLightTypeID")),
                                    reader.GetInt32(reader.GetOrdinal("InstrumentDisplayTypeID")),
                                    reader.GetBoolean(reader.GetOrdinal("TractionControl")),
                                    reader.GetDecimal(reader.GetOrdinal("BasePrice"))
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving MotorcycleModel with ID {MotorcycleModelID}: {ex.Message}", ex);
            }

            return null;
        }




    }
}
