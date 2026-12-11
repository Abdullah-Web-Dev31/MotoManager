using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorcycleModelImagesController : ControllerBase
    {
        [HttpGet("GetMainVehicleImageByModelID/{MotorcycleModelID}",Name = "GetMainVehicleImageByModelID")]
        public async Task<ActionResult> GetMainVehicleImageByModelID(int MotorcycleModelID)
        {
            if(MotorcycleModelID<=0)
            {
                return BadRequest("Invalid MotorcycleModelID. It must be a positive integer.");
            }
            try
            {
                var mainImage = await BLL.MotorcycleModelImages.FindMainImage(MotorcycleModelID);
                if (mainImage == null || mainImage.ImageSource == null)
                {
                    return NotFound($"No main image found for MotorcycleModelID {MotorcycleModelID}.");
                }
                return File(mainImage.ImageSource, mainImage.ContentTypeName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
