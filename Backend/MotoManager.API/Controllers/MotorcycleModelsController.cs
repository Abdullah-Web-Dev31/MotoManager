using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorcycleModelsController : ControllerBase
    {
        [HttpGet("GetInfoForMainMotoModel/{MotorcycleModelID:int}", Name = "GetInfoForMainMotoModel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetInfoForMainMotoModel(int MotorcycleModelID)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoForMainMotoModel(MotorcycleModelID);
                if (modelInfo == null || !modelInfo.Any())
                {
                    return NotFound($"Motorcycle model with ID {MotorcycleModelID} not found.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }

        [HttpGet("GetAllMotoModelForMainCard1", Name = "GetAllMotoModelForMainCard1")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1()
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModel();
                if (modelInfo == null || !modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }




        [HttpGet("GetAllMotoModelForMainCard1ByCategoryName/{CategoryName}", Name = "GetAllMotoModelForMainCard1ByCategoryName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1ByCategoryName(string CategoryName)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModelByCategoryName(CategoryName);
                if (modelInfo == null || !modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found with {CategoryName}.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }

        [HttpGet("GetAllMotoModelForMainCard1ByBrand/{Brand}", Name = "GetAllMotoModelForMainCard1ByBrand")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1ByBrand(string Brand)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModelByBrand(Brand);
                if (modelInfo == null || !modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found with {Brand}.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }


        }


        [HttpGet("GetAllMotoModelForMainCard1ByModelName/{ModelName}", Name = "GetAllMotoModelForMainCard1ByModelName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1ByModelName(string ModelName)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModelByModelName(ModelName);
                if (modelInfo == null || !modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found with {ModelName}.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }


        [HttpGet("GetAllMotoModelForMainCard1ByFuelTypeName/{FuelTypeName}", Name = "GetAllMotoModelForMainCard1ByFuelTypeName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1ByFuelTypeName(string FuelTypeName)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModelByFuelTypeName(FuelTypeName);
                if (modelInfo == null||!modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found with {FuelTypeName}.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }

    }
}
