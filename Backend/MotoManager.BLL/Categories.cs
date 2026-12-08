using MotoManager.DAL;
using MotoManager.DAL.DTOs.Categoriesdto;
using MotoManager.DAL.DTOs.FuelTypedto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class Categories
    {

        public int CategoryID { get; set; }
        public string CategoryName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public CategoriesDTO CategoryDTO { get { return new CategoriesDTO(this.CategoryID, this.CategoryName); } }

        public Categories(CategoriesDTO categoryDto, enMode enMode = enMode.AddMew)
        {
            this.CategoryID = categoryDto.CategoryID;
            this.CategoryName = categoryDto.CategoryName;
            this._Mode = enMode;
        }

        private Categories(CategoriesDTO category)
        {
            this.CategoryID = category.CategoryID;
            this.CategoryName = category.CategoryName;
            this._Mode = enMode.UpdateMode;
        }
        public static async Task<Categories?> Find(int categoryID)
        {
            CategoriesDTO category = await CategoriesData.GetCategoryByID(categoryID);

            if (category != null)
            {
                return new Categories(category);
            }
            return null;
        }

        public static async Task<Categories?> Find(string categoryName)
        {
            CategoriesDTO category = await CategoriesData.GetCategoryByName(categoryName);

            if (category != null)
            {
                return new Categories(category);
            }
            return null;
        }

        public static async Task<bool> IsCategoryExistsByID(int categoryId)
       => await CategoriesData.IsCategoryExistsByID(categoryId);

        public static async Task<bool> IsCategoryExistsByName(string categoryName)
        => await CategoriesData.IsCategoryExistsByName(categoryName);

        private async Task<bool> _Update()
        {
            return await CategoriesData.Update(this.CategoryDTO);
        }

        public static async Task<bool> Delete(int categoryID)
        => await CategoriesData.Delete(categoryID);

        public static async Task<List<CategoriesDTO>> GetAllCategories()
        => await CategoriesData.GetAllCategories();

        public static async Task<List<string>> GetAllCategooriesOnlyNames()
        => await CategoriesData.GetAllCategooriesOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.CategoryID = await CategoriesData.AddNew(this.CategoryName);

            return this.CategoryID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }


    }
}
