using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorcycleModelImagesController : ControllerBase
    {
        [HttpGet("GetMainImagesByModelID/{MotorcycleModelID}", Name = "GetMainImagesByModelID")]
        public async Task<ActionResult> GetMainImagesByModelID(int MotorcycleModelID)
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

        [HttpGet("GetImagesByModelIDAndImageAsc/{MotorcycleModelID}/{ImageAsc}", Name = "GetImagesByModelIDAndImageAsc")]
        public async Task<ActionResult> GetMainImagesByModelIDAndImageAsc(int MotorcycleModelID,byte ImageAsc)
        {
            if (MotorcycleModelID <= 0||ImageAsc<=0)
            {
                return BadRequest("Invalid MotorcycleModelID/ImageAsc. It must be a positive integer.");
            }
            try
            {
                var mainImage = await BLL.MotorcycleModelImages.FindMainImage(MotorcycleModelID,ImageAsc);
                if (mainImage == null || mainImage.ImageSource == null)
                {
                    return NotFound($"No  image found for MotorcycleModelID/ImageAsc {MotorcycleModelID} / {ImageAsc}.");
                }
                return File(mainImage.ImageSource, mainImage.ContentTypeName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("GetAllImagesByModelID/{motorcycleModelID:int}",Name = "GetAllImagesByModelID")]
        public async Task<IActionResult> GetAllImagesByModelID(int motorcycleModelID)
        {
            if (motorcycleModelID <= 0)
                return BadRequest("Invalid MotorcycleModelID.");

            try
            {
                var images = await BLL.MotorcycleModelImages
                    .GetAllImagesWithModelID(motorcycleModelID);

                if (images == null || images.Count == 0)
                    return NotFound($"No images found for MotorcycleModelID {motorcycleModelID}.");

                var result = images.Select(image => new
                {
                    image.MotorcycleModelImageID,
                    image.MotorcycleModelID,
                    image.ImageAsc,
                    image.ContentTypeID,
                    image.ContentTypeName,
                    Image = Convert.ToBase64String(image.ImageSouce!)
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}
