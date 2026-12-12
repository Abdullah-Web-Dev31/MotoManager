using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorcycleModelsController : ControllerBase
    {
        [HttpGet("GetInfoForMainMotoModel",Name = "GetInfoForMainMotoModel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetInfoForMainMotoModel(int MotorcycleModelID)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoForMainMotoModel(MotorcycleModelID);
                if (modelInfo == null)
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

    }
}
