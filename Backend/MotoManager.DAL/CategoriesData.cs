using Microsoft.Data.SqlClient;
using MotoManager.DAL.DTOs.Categoriesdto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL
{
    public static class CategoriesData
    {
        public static async Task<CategoriesDTO> GetCategoryByID(int CategoryID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Category_SP_GetCategoryByID]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CategoryID", CategoryID);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new CategoriesDTO(categoryID: reader.GetInt32(0), categoryName: reader.GetString(1));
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

        public static async Task<CategoriesDTO> GetCategoryByName(string CategoryName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Category_SP_GetCategoryByName]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CategoryName", CategoryName);
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new CategoriesDTO(categoryID: reader.GetInt32(0), categoryName: reader.GetString(1));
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





        public static async Task<bool> IsCategoryExistsByID(int categoryID)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Category_SP_IsCategoryByIDExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@CategoryID", categoryID);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on categoryID.", ex);
            }
        }

        public static async Task<bool> IsCategoryExistsByName(string categoryName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Category_SP_IsCategoryByNameExists]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        command.Parameters.AddWithValue("@CategoryName", categoryName);

                        object? result = await command.ExecuteScalarAsync();

                        return result != null && Convert.ToInt32(result) == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while checking on categoryName.", ex);
            }
        }


        public static async Task<bool> Update(CategoriesDTO category)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand command = new SqlCommand("[Category_SP_Update]", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@CategoryID", category.CategoryID);
                        command.Parameters.AddWithValue("@CategoryName", category.CategoryName);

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



        public static async Task<bool> Delete(int CategoryID)
        {
            try
            {
                using (SqlConnection con = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand comm = new SqlCommand("[Category_SP_Delete]", con))
                    {
                        comm.CommandType = System.Data.CommandType.StoredProcedure;
                        comm.Parameters.AddWithValue("@CategoryID", CategoryID);
                        await con.OpenAsync();
                        int rowsAffected = await comm.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {

                throw new Exception("An error occurred while deleting the Category", ex);
            }
        }

        public static async Task<List<CategoriesDTO>> GetAllCategories()
        {
            List<CategoriesDTO> categories = new List<CategoriesDTO>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Category_SP_GetAllCategories]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                categories.Add(new CategoriesDTO(categoryID: reader.GetInt32(0), categoryName: reader.GetString(1)));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return categories;

        }

        public static async Task<int> AddNew(string CategoryName)
        {
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Category_SP_AddNew]", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        cmd.Parameters.AddWithValue("@CategoryName", CategoryName);

                        SqlParameter parameter = new SqlParameter("@CategoryID", SqlDbType.Int)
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



        public static async Task<List<string>> GetAllCategooriesOnlyNames()
        {
            List<string> categories = new List<string>();
            try
            {
                using (SqlConnection connection = ConnectionSettings._GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("[Category_SP_GetAllCategoriesOnlyNames]", connection))
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                categories.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

            return categories;

        }

    }
}
