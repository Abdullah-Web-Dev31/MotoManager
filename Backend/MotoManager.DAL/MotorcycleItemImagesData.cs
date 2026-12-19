using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.MotorcycleItemImagesdto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static class MotorcycleItemImagesData
    {

        public static async Task<int> AddNewImage(MotorcycleItemImageCreateDTO DTO)
        {
            int CardImageID = -1;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemImage_SP_AddNewImage", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ImageSource", DTO.ImageSource);
                        Command.Parameters.AddWithValue("@ContentTypeID", DTO.ContentTypeID);

                        SqlParameter OutputID = new SqlParameter("@CardImageID", SqlDbType.Int);
                        OutputID.Direction = ParameterDirection.Output;

                        Command.Parameters.Add(OutputID);

                        await Connection.OpenAsync();

                        await Command.ExecuteNonQueryAsync();

                        CardImageID = (int)OutputID.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return CardImageID;
        }

        public static async Task<int> AddAnotherImage(MotorcycleItemImageAddAnotherDTO DTO)
        {
            int MotorcycleItemImageID = -1;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemImage_SP_AddAnotherImage", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ImageSource", DTO.ImageSource);
                        Command.Parameters.AddWithValue("@ContentTypeID", DTO.ContentTypeID);
                        Command.Parameters.AddWithValue("@CardImageID", DTO.CardImageID);

                        SqlParameter OutputID = new SqlParameter("@MotorcycleItemImageID", SqlDbType.Int);
                        OutputID.Direction = ParameterDirection.Output;

                        Command.Parameters.Add(OutputID);

                        await Connection.OpenAsync();

                        await Command.ExecuteNonQueryAsync();

                        MotorcycleItemImageID = (int)OutputID.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return MotorcycleItemImageID;
        }

        public static async Task<MotorcycleItemMainImageDTO> GetMainImageByMotorItemID(int MotorcycleItemID)
        {
            MotorcycleItemMainImageDTO DTO = null;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemImage_SP_GetMainImage", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                DTO = new MotorcycleItemMainImageDTO(
                                    (byte[])Reader["ImageSource"],
                                    (int)Reader["ContentTypeID"],
                                    (int)Reader["CardImageID"]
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

            return DTO;
        }

        public static async Task<List<MotorcycleItemImageDTO>> GetAllImageByCardID(int CardImageID)
        {
            List<MotorcycleItemImageDTO> List = new List<MotorcycleItemImageDTO>();

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemImage_SP_GetAllImageByCardID", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@CardImageID", CardImageID);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            while (await Reader.ReadAsync())
                            {
                                List.Add(new MotorcycleItemImageDTO(
                                    (byte[])Reader["ImageSource"],
                                    (byte)Reader["ImageAsc"],
                                    (int)Reader["ContentTypeID"]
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

            return List;
        }

        public static async Task<List<MotorcycleItemImageDTO>> GetAllImageByMotorcycleItemID(int MotorcycleItemID)
        {
            List<MotorcycleItemImageDTO> List = new List<MotorcycleItemImageDTO>();

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemImage_SP_GetAllImageByMotorcycleItemID", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            while (await Reader.ReadAsync())
                            {
                                List.Add(new MotorcycleItemImageDTO(
                                    (byte[])Reader["ImageSource"],
                                    (byte)Reader["ImageAsc"],
                                    (int)Reader["ContentTypeID"]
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

            return List;
        }

        public static async Task<MotorcycleItemMainImageDTO> GetMainImageByCardID(int CardImageID)
        {
            MotorcycleItemMainImageDTO DTO = null;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemImage_SP_GetMainImageByCardID", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@CardImageID", CardImageID);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                DTO = new MotorcycleItemMainImageDTO(
                                    (byte[])Reader["ImageSource"],
                                    (int)Reader["ContentTypeID"],
                                    (int)Reader["CardImageID"]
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

            return DTO;
        }

        public static async Task<List<MotorcycleItemMainImageDTO>> GetAllMainCardImages()
        {
            List<MotorcycleItemMainImageDTO> List = new List<MotorcycleItemMainImageDTO>();

            try
            {
                using (SqlConnection Connection  = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemImage_SP_GetAllMainCardImages", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            while (await Reader.ReadAsync())
                            {
                                List.Add(new MotorcycleItemMainImageDTO(
                                    (byte[])Reader["ImageSource"],
                                    (int)Reader["ContentTypeID"],
                                    (int)Reader["CardImageID"]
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

            return List;
        }

        public static async Task<List<int>> GetAllCardImageIDs()
        {
            List<int> List = new List<int>();

            try
            {
                using (SqlConnection Connection =ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("CardImage_SP_GetAllCardImageIDs", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            while (await Reader.ReadAsync())
                            {
                                List.Add((int)Reader["CardImageID"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return List;
        }

        public static async Task<bool?> IsCardImageIDExists(int CardImageID)
        {
            bool ?IsExists = false;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("CardImage_SP_IsCardImageIDExists", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@CardImageID", CardImageID);

                        await Connection.OpenAsync();

                        IsExists = (int)await Command.ExecuteScalarAsync() == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return IsExists;
        }

        public static async Task<MotorcycleItemImageDTO> GetImageByAscAndMotorcycleItemID(int MotorcycleItemID, byte ImageAsc)
        {
            MotorcycleItemImageDTO DTO = null;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemImage_SP_GetImageByAscAndMotorcycleItemID", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@MotorcycleItemID", MotorcycleItemID);
                        Command.Parameters.AddWithValue("@ImageAsc", ImageAsc);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                DTO = new MotorcycleItemImageDTO(
                                    (byte[])Reader["ImageSource"],
                                    (byte)Reader["ImageAsc"],
                                    (int)Reader["ContentTypeID"]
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

            return DTO;
        }

        public static async Task<MotorcycleItemImageDTO> GetImageByAsc(int CardImageID, byte ImageAsc)
        {
            MotorcycleItemImageDTO DTO = null;

            try
            {
                using (SqlConnection Connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand Command = new SqlCommand("MotorcycleItemImage_SP_GetImageByAsc", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@CardImageID", CardImageID);
                        Command.Parameters.AddWithValue("@ImageAsc", ImageAsc);

                        await Connection.OpenAsync();

                        using (SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (await Reader.ReadAsync())
                            {
                                DTO = new MotorcycleItemImageDTO(
                                    (byte[])Reader["ImageSource"],
                                    (byte)Reader["ImageAsc"],
                                    (int)Reader["ContentTypeID"]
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

            return DTO;
        }


    }




}
