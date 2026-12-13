using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelCarddto;
using System;
using System.Collections.Generic;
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



    }
}
