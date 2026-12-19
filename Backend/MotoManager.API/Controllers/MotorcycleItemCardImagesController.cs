using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorcycleItemCardImagesController : ControllerBase
    {
        [HttpPost("AddNew/{CardImageID}/{MotorcycleItemID}")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddNew(int MotorcycleItemID, int CardImageID)
        {
            if (MotorcycleItemID <= 0 || CardImageID <= 0)
                return BadRequest("Invalid MotorcycleItemID or CardImageID");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound("MotorcycleItem Not Found");

            if (!await MotorcycleItemImages.IsCardImageIDExists(CardImageID)??false)
                return NotFound("CardImage Not Found");

            if (await MotorcycleItemCardImages.IsMotorcycleItemHasCard(MotorcycleItemID))
                return Conflict("MotorcycleItem Already Has a Card");

            MotorcycleItemCardImages Relation =
                new MotorcycleItemCardImages(MotorcycleItemID, CardImageID);

            if (await Relation.Save())
                return StatusCode(StatusCodes.Status201Created, Relation.MotorcycleItemCardImageID);

            return BadRequest("Failed to Add Card");
        }

        [HttpDelete("Delete/{MotorcycleItemID}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Invalid MotorcycleItemID");

            if (!await MotorcycleItemCardImages.IsMotorcycleItemHasCard(MotorcycleItemID))
                return NotFound("MotorcycleItem Card Not Found");

            if (await MotorcycleItemCardImages.Delete(MotorcycleItemID))
                return Ok(true);

            return BadRequest("Failed to Delete");
        }

    }
}
