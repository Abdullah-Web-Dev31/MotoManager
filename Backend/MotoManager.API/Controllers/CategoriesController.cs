using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.Categoriesdto;
using MotoManager.DAL.DTOs.FuelTypedto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {

        [HttpGet("IsCategoryByIDExists/{CategoryID}", Name = "IsCategoryByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsCategoryByIDExists(int CategoryID)
        {
            if (CategoryID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");
            if (await Categories.IsCategoryExistsByID(CategoryID))
                return (true);
            return NotFound($"Not found the type with {CategoryID}");
        }


        [HttpGet("IsCategoryByNameExists/{CategoryName}", Name = "IsCategoryByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsCategoryByNameExists(string CategoryName)
        {
            if (string.IsNullOrWhiteSpace(CategoryName))
                return BadRequest("the input shouldnt be empty ");
            if (await Categories.IsCategoryExistsByName(CategoryName))
                return (true);
            return NotFound($"Not found the type with {CategoryName}");
        }

        [HttpDelete("DeleteCategory/{CategoryID}", Name = "DeleteCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteCategory(int CategoryID)
        {
            if (CategoryID <= 0) return BadRequest("Input should be greater than zero");
            return Ok(await Categories.Delete(CategoryID));
        }

        [HttpGet("GetCategoryByID/{CategoryID}", Name = "GetCategoryByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<ActionResult<CategoriesDTO>> GetCategoryByID(int CategoryID)
        {
            if (CategoryID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");

            var category = await Categories.Find(CategoryID);

            if (category == null)
                return NotFound($"Not found any type of category with {CategoryID}");
            return Ok(category.CategoryDTO);

        }

        [HttpGet("GetCategoryByName/{CategoryName}", Name = "GetCategoryByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<CategoriesDTO>> GetCategoryByName(string CategoryName)
        {
            if (string.IsNullOrWhiteSpace(CategoryName))
                return BadRequest(" the input shouldnt be empty");

            var category = await Categories.Find(CategoryName);

            if (category == null)
                return NotFound($"Not found any type of category with {CategoryName}");
            return Ok(category.CategoryDTO);

        }

        [HttpGet("GetAllCategories", Name = "GetAllCategories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<CategoriesDTO>>> GetAllCategories()
        {
            var category = await Categories.GetAllCategories();

            if (category == null || !category.Any())
            {
                return NotFound("Not Found Any type");

            }
            return Ok(category);
        }

        [HttpPut("UpdateCategory", Name = "UpdateCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateCategory(CategoriesDTO categoriesDTO)
        {
            if (categoriesDTO == null || categoriesDTO.CategoryID <= 0 || categoriesDTO.CategoryName.Trim().Length <= 0)
            {
                return BadRequest("you should follow the requirments ");

            }
            Categories? category = await Categories.Find(categoriesDTO.CategoryID);
            if (category == null) return NotFound($"Not found any category woth {categoriesDTO.CategoryID}");

            if (categoriesDTO.CategoryName != category.CategoryName && await Categories.IsCategoryExistsByName(categoriesDTO.CategoryName))
                return BadRequest("This category of name is already exists");

            category.CategoryName = categoriesDTO.CategoryName;
            if (await category.Save())
                return Ok(true);
            return Ok(false);


        }

        [HttpPost("AddNewCategory/{CategoryName}", Name = "AddNewCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CategoriesDTO>> AddNewCategory(string CategoryName)
        {
            if (CategoryName.Trim().Length < 3) return BadRequest("the input should not be les than 3 characters");
            if (await Categories.IsCategoryExistsByName(CategoryName.Trim()))
                return BadRequest("This Category is already exists");
            Categories Category = new Categories(new CategoriesDTO(categoryID: 999, categoryName: CategoryName), Categories.enMode.AddMew);

            if (await Category.Save())
            {
                return CreatedAtRoute("GetCategoryByID", new { CategoryID = Category.CategoryID }, Category.CategoryDTO);
            }
            return StatusCode(500, "Servr error");

        }

    }
}
