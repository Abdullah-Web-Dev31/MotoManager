using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.Categoriesdto
{
    public class CategoriesDTO
    {
         
        public int  CategoryID { get; set; }
        public string CategoryName { get; set; }


        public CategoriesDTO(int categoryID, string categoryName)
        {
            CategoryID = categoryID;
            CategoryName = categoryName;

        }


    }
}
