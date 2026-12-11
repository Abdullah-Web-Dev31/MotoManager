using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.ContentTypesdto;

namespace MotoManager.DAL
{
    public static class ContentTypesData
    {

        public static async Task<ContentTypesDTO?> GetContentTypeByID(int ContentTypeID)

        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("ContentType_SP_GetContentTypeByID", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await con.OpenAsync();
                        cmd.Parameters.AddWithValue("@ContentTypeID", ContentTypeID);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                int contentTypeID = reader.GetInt32(reader.GetOrdinal("ContentTypeID"));
                                string contentTypeName = reader.GetString(reader.GetOrdinal("ContentTypeName"));
                                return new ContentTypesDTO(contentTypeID, contentTypeName);
                            }
                      
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it)
                throw new Exception("An error occurred while retrieving the content type.", ex);
            }
            return null;
        }

        public static async Task<List<ContentTypesDTO>> GetAllContentTypes()
        {
            List<ContentTypesDTO> contentTypes = new List<ContentTypesDTO>();
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("ContentType_SP_GetAllContentTypes", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await con.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                int contentTypeID = reader.GetInt32(reader.GetOrdinal("ContentTypeID"));
                                string contentTypeName = reader.GetString(reader.GetOrdinal("ContentTypeName"));
                                contentTypes.Add(new ContentTypesDTO(contentTypeID, contentTypeName));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it)
                throw new Exception("An error occurred while retrieving all content types.", ex);
            }
            return contentTypes;
        }

        public static async Task<ContentTypesDTO?>GetContentTypeByName(string ContentTypeName)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("ContentType_SP_GetContentTypeByName", con))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await con.OpenAsync();
                        cmd.Parameters.AddWithValue("@ContentTypeName", ContentTypeName);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                int contentTypeID = reader.GetInt32(reader.GetOrdinal("ContentTypeID"));
                                string contentTypeName = reader.GetString(reader.GetOrdinal("ContentTypeName"));
                                return new ContentTypesDTO(contentTypeID, contentTypeName);
                            }
                 
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle the exception (e.g., log it)
                throw new Exception("An error occurred while retrieving the content type by name.", ex);
            }
            return null;
        }
    }
}
