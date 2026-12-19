using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static class MotorcycleItemCardImagesData
    {

        public static async Task<int> AddNew(int MotorcycleItemID, int CardImageID)
        {
            int MotorcycleItemCardImageID = -1;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemCardImage_SP_AddNew", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);
                        Command.Parameters.AddWithValue("@CardImageID", CardImageID);

                        SqlParameter OutputParameter = new SqlParameter("@MotorcycleItemCardImageID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };

                        Command.Parameters.Add(OutputParameter);

                        await Connection.OpenAsync();
                        await Command.ExecuteNonQueryAsync();

                        MotorcycleItemCardImageID = (int)OutputParameter.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return MotorcycleItemCardImageID;
        }

        public static async Task<bool> Delete(int MotorcycleItemID)
        {
            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemCardImage_SP_Delete", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);

                        await Connection.OpenAsync();
                     return   await Command.ExecuteNonQueryAsync()>0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return false;
        }

        public static async Task<bool> IsMotorcycleItemHasCard(int MotorcycleItemID)
        {
            bool IsExists = false;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemCardImage_SP_IsMotorcycleItemHasCard", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);

                        await Connection.OpenAsync();

                        object Result = await Command.ExecuteScalarAsync();

                        IsExists = Convert.ToBoolean(Result);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return IsExists;
        }

    }
}
