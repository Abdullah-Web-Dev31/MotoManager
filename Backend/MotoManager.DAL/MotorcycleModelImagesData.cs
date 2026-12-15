using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.MotorcycleModelImagesdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static class MotorcycleModelImagesData
    {

        public static async Task<MotorcycleModelImagesDTO> GetMainImageWithModelID(int MotorcycleModelID)
        {
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotoModelImage_SP_GetMainImageByMotorcycleModelID]", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await conn.OpenAsync();

                        cmd.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {

                            if (await reader.ReadAsync())
                            {
                                int motorcycleModelImageID = reader.GetInt32(reader.GetOrdinal("MotorcycleModelImageID"));
                                int motorcycleModelID = reader.GetInt32(reader.GetOrdinal("MotorcycleModelID"));
                                byte[]? imageSource = reader.IsDBNull(reader.GetOrdinal("ImageSource")) ? null : (byte[])reader["ImageSource"];
                                int contentTypeID = reader.GetInt32(reader.GetOrdinal("ContentTypeID"));
                                byte imageAsc = reader.GetByte(reader.GetOrdinal("ImageAsc"));
                                string contentTypeName = reader.GetString(reader.GetOrdinal("ContentTypeName"));
                                return new MotorcycleModelImagesDTO(motorcycleModelImageID, motorcycleModelID, imageSource, contentTypeID, imageAsc, contentTypeName);
                            }
                            
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving main image for MotorcycleModelID {MotorcycleModelID}: {ex.Message}", ex);
            }
            return null;
        }

        public static async Task<MotorcycleModelImagesDTO> GetImageWithModelIDAndImageAsc(int MotorcycleModelID,byte ImageAsc)
        {
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotoModelImage_SP_GetImageByMotorcycleModelIDAndByImageAsc]", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await conn.OpenAsync();

                        cmd.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);
                        cmd.Parameters.AddWithValue("@ImageAsc", ImageAsc);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {

                            if (await reader.ReadAsync())
                            {
                                int motorcycleModelImageID = reader.GetInt32(reader.GetOrdinal("MotorcycleModelImageID"));
                                int motorcycleModelID = reader.GetInt32(reader.GetOrdinal("MotorcycleModelID"));
                                byte[]? imageSource = reader.IsDBNull(reader.GetOrdinal("ImageSource")) ? null : (byte[])reader["ImageSource"];
                                int contentTypeID = reader.GetInt32(reader.GetOrdinal("ContentTypeID"));
                                byte imageAsc = reader.GetByte(reader.GetOrdinal("ImageAsc"));
                                string contentTypeName = reader.GetString(reader.GetOrdinal("ContentTypeName"));
                                return new MotorcycleModelImagesDTO(motorcycleModelImageID, motorcycleModelID, imageSource, contentTypeID, imageAsc, contentTypeName);
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving main image for MotorcycleModelID {MotorcycleModelID}: {ex.Message}", ex);
            }
            return null;
        }


        public static async Task<List<MotorcycleModelImagesDTO?>> GetAllImagesWithModelID(int MotorcycleModelID)
        {

            List<MotorcycleModelImagesDTO> images = new List<MotorcycleModelImagesDTO>();
            try
            {
                using (SqlConnection conn = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[MotoModelImage_SP_GetAllByMotorcycleModelID]", conn))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await conn.OpenAsync();

                        cmd.Parameters.AddWithValue("@MotorcycleModelID", MotorcycleModelID);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {

                            while (await reader.ReadAsync())
                            {
                                int motorcycleModelImageID = reader.GetInt32(reader.GetOrdinal("MotorcycleModelImageID"));
                                int motorcycleModelID = reader.GetInt32(reader.GetOrdinal("MotorcycleModelID"));
                                byte[]? imageSource = reader.IsDBNull(reader.GetOrdinal("ImageSource")) ? null : (byte[])reader["ImageSource"];
                                int contentTypeID = reader.GetInt32(reader.GetOrdinal("ContentTypeID"));
                                byte imageAsc = reader.GetByte(reader.GetOrdinal("ImageAsc"));
                                string contentTypeName = reader.GetString(reader.GetOrdinal("ContentTypeName"));
                                images.Add( new MotorcycleModelImagesDTO(motorcycleModelImageID, motorcycleModelID, imageSource, contentTypeID, imageAsc, contentTypeName));
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving all images for MotorcycleModelID {MotorcycleModelID}: {ex.Message}", ex);
            }
            return images;
        }

    }
}
