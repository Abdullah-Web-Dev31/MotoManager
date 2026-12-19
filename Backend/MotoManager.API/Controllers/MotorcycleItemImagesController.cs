using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.ContentTypesdto;
using MotoManager.DAL.DTOs.MotorcycleItemImagesdto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorcycleItemImagesController : ControllerBase
    {
        [HttpPost("AddNewImage",Name = "AddNewImage")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddNewImage(MotorcycleItemImageCreateDTO DTO)
        {
            if (DTO == null || DTO.ImageSource == null || DTO.ImageSource.Length == 0 || DTO.ContentTypeID <= 0)
                return BadRequest("Invalid Image Data");
            if (ContentTypes.Find(DTO.ContentTypeID)==null)
                return BadRequest("Invalid ContentTypeID");



            MotorcycleItemImages Image = new MotorcycleItemImages(DTO);

            if (await Image.Save())
                return StatusCode(201, Image.CardImageID);

            return StatusCode(500, "Error Adding Image");
        }

        [HttpPost("AddAnotherImage")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddAnotherImage(MotorcycleItemImageAddAnotherDTO DTO)
        {
            if (DTO == null || DTO.ImageSource == null || DTO.ImageSource.Length == 0 ||
                DTO.ContentTypeID <= 0 || DTO.CardImageID <= 0)
                return BadRequest("Invalid Image Data");

            if (!await MotorcycleItemImages.IsCardImageIDExists(DTO.CardImageID)??false)
                return BadRequest("Invalid CardImageID");

            if (await ContentTypes.Find(DTO.ContentTypeID)==null)
                return BadRequest("Invalid ContentTypeID");

            MotorcycleItemImages Image = new MotorcycleItemImages(DTO);

            if (await Image.Save())
                return StatusCode(201, true);

            return StatusCode(500, "Error Adding Image");
        }

        [HttpGet("IsCardImageIDExists/{CardImageID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> IsCardImageIDExists(int CardImageID)
        {
            if (CardImageID <= 0)
                return BadRequest("Invalid CardImageID");

            if (await MotorcycleItemImages.IsCardImageIDExists(CardImageID)??false)
                return Ok(true);

            return NotFound(false);
        }

        [HttpGet("GetAllCardImageIDs")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCardImageIDs()
        {
            return Ok(await MotorcycleItemImages.GetAllCardImageIDs());
        }

        [HttpGet("GetMainImageByCardID/{CardImageID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMainImageByCardID(int CardImageID)
        {
            if (CardImageID <= 0)
                return BadRequest("Invalid CardImageID");

            var DTO = await MotorcycleItemImages.GetMainImageByCardID(CardImageID);

            if (DTO == null)
                return NotFound("Image Not Found");

            ContentTypes Content = await ContentTypes.Find(DTO.CardImageID);
            

            return File(DTO.ImageSource,Content.ContentTypeName);
        }

        [HttpGet("GetMainImageByCardIDInfo/{CardImageID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMainImageByCardIDInfo(int CardImageID)
        {
            if (CardImageID <= 0)
                return BadRequest("Invalid CardImageID");

            var DTO = await MotorcycleItemImages.GetMainImageByCardID(CardImageID);

            if (DTO == null)
                return NotFound("Image Not Found");

            return Ok(DTO);
        }

        [HttpGet("GetMainImageByMotorcycleItemID/{MotorcycleItemID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMainImageByMotorcycleItemID(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Invalid MotorcycleItemID");

            var DTO = await MotorcycleItemImages.GetMainImageByMotorcycleItemID(MotorcycleItemID);

            if (DTO == null)
                return NotFound("Image Not Found");

            ContentTypes Content = await ContentTypes.Find(DTO.ContentTypeID);

            return File(DTO.ImageSource, Content.ContentTypeName);
        }

        [HttpGet("GetMainImageByMotorcycleItemIDInfo/{MotorcycleItemID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMainImageByMotorcycleItemIDInfo(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Invalid MotorcycleItemID");

            var DTO = await MotorcycleItemImages.GetMainImageByMotorcycleItemID(MotorcycleItemID);

            if (DTO == null)
                return NotFound("Image Not Found");

            return Ok(DTO);
        }
        [HttpGet("GetAllImageByCardID/{CardImageID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllImageByCardID(int CardImageID)
        {
            if (CardImageID <= 0)
                return BadRequest("Invalid CardImageID");

            if (!await MotorcycleItemImages.IsCardImageIDExists(CardImageID)??false)
                return NotFound("CardImageID Not Found");

            return Ok(await MotorcycleItemImages.GetAllImageByCardID(CardImageID));
        }

        [HttpGet("GetAllImageByMotorcycleItemID/{MotorcycleItemID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllImageByMotorcycleItemID(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Invalid MotorcycleItemID");

            var Images = await MotorcycleItemImages.GetAllImageByMotorcycleItemID(MotorcycleItemID);

            if (Images == null || !Images.Any())
                return NotFound("Images Not Found");

            return Ok(Images);
        }

        [HttpGet("GetAllMainCardImages")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllMainCardImages()
        {
            var Images = await MotorcycleItemImages.GetAllMainCardImages();

            if (Images == null || !Images.Any())
                return NotFound("Images Not Found");

            return Ok(Images);
        }

        [HttpGet("GetImageByAsc/{CardImageID}/{ImageAsc}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetImageByAsc(int CardImageID, byte ImageAsc)
        {
            if (CardImageID <= 0 || ImageAsc <= 0)
                return BadRequest("Invalid CardImageID or ImageAsc");

            var DTO = await MotorcycleItemImages.GetImageByAsc(CardImageID, ImageAsc);

            if (DTO == null)
                return NotFound("Image Not Found");

            ContentTypes Content = await ContentTypes.Find(DTO.ContentTypeID);

            return File(DTO.ImageSource, Content.ContentTypeName);
        }

        [HttpGet("GetImageByAscInfo/{CardImageID}/{ImageAsc}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetImageByAscInfo(int CardImageID, byte ImageAsc)
        {
            if (CardImageID <= 0 || ImageAsc <= 0)
                return BadRequest("Invalid CardImageID or ImageAsc");

            var DTO = await MotorcycleItemImages.GetImageByAsc(CardImageID, ImageAsc);

            if (DTO == null)
                return NotFound("Image Not Found");

            return Ok(DTO);
        }

        [HttpGet("GetImageByAscAndMotorcycleItemID/{MotorcycleItemID}/{ImageAsc}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetImageByAscAndMotorcycleItemID(int MotorcycleItemID, byte ImageAsc)
        {
            if (MotorcycleItemID <= 0 || ImageAsc <= 0)
                return BadRequest("Invalid MotorcycleItemID or ImageAsc");

            var DTO = await MotorcycleItemImages.GetImageByAscAndMotorcycleItemID(MotorcycleItemID, ImageAsc);

            if (DTO == null)
                return NotFound("Image Not Found");

            ContentTypes Content = await ContentTypes.Find(DTO.ContentTypeID);

            return File(DTO.ImageSource, Content.ContentTypeName);
        }

        [HttpGet("GetImageByAscAndMotorcycleItemIDInfo/{MotorcycleItemID}/{ImageAsc}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetImageByAscAndMotorcycleItemIDInfo(int MotorcycleItemID, byte ImageAsc)
        {
            if (MotorcycleItemID <= 0 || ImageAsc <= 0)
                return BadRequest("Invalid MotorcycleItemID or ImageAsc");

            var DTO = await MotorcycleItemImages.GetImageByAscAndMotorcycleItemID(MotorcycleItemID, ImageAsc);

            if (DTO == null)
                return NotFound("Image Not Found");

            return Ok(DTO);
        }

    }
}
