using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.MotorcycleModelRidingModedto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorcycleModelRidingModesController : ControllerBase
    {
        [HttpGet("IsExistsByID/{MotorcycleModelRidingModelID}", Name = "IsExistsByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsExistsByID(int MotorcycleModelRidingModelID)
        {
            if (MotorcycleModelRidingModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            if (await MotorcycleModelRidingModes.IsExistsByID(MotorcycleModelRidingModelID))
                return true;

            return NotFound($"Not found the relation with ID {MotorcycleModelRidingModelID}");
        }


        [HttpGet("IsExistsByModelIDAndRidingModeID/{MotorcycleModelID}/{RidingModeID}", Name = "IsExistsByModelIDAndRidingModeID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsExistsByModelIDAndRidingModeID(int MotorcycleModelID, int RidingModeID)
        {
            if (MotorcycleModelID <= 0 || RidingModeID <= 0)
                return BadRequest("IDs should be greater than zero");

            if (await MotorcycleModelRidingModes.IsExistsByModelIDAndRidingModeID(MotorcycleModelID, RidingModeID))
                return true;

            return NotFound($"Not found the relation between Model ID {MotorcycleModelID} and RidingMode ID {RidingModeID}");
        }


        [HttpDelete("Delete/{MotorcycleModelID}/{RidingModeID}", Name = "DeleteMotorcycleModelRidingMode")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> Delete(int MotorcycleModelID, int RidingModeID)
        {
            if (MotorcycleModelID <= 0 || RidingModeID <= 0)
                return BadRequest("IDs should be greater than zero");

            return Ok(await MotorcycleModelRidingModes.Delete(MotorcycleModelID, RidingModeID));
        }


        [HttpGet("GetAllByModelID/{MotorcycleModelID}", Name = "GetAllRidingModesByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleModelRidingModeShowDTO>>> GetAllByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Model ID should be greater than zero");

            var RidingModes = await MotorcycleModelRidingModes.GetAllByModelID(MotorcycleModelID);

            if (RidingModes == null || !RidingModes.Any())
                return NotFound($"No Riding Modes found for Model ID {MotorcycleModelID}");

            return Ok(RidingModes);
        }


        [HttpGet("GetAllByRidingModeID/{RidingModeID}", Name = "GetAllModelsByRidingModeID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleModelRidingModeDTO>>> GetAllByRidingModeID(int RidingModeID)
        {
            if (RidingModeID <= 0)
                return BadRequest("RidingMode ID should be greater than zero");

            var MotorcycleModels = await MotorcycleModelRidingModes.GetAllByRidingModeID(RidingModeID);

            if (MotorcycleModels == null || !MotorcycleModels.Any())
                return NotFound($"No Motorcycle Models found for RidingMode ID {RidingModeID}");

            return Ok(MotorcycleModels);
        }


        [HttpPost("AddNew", Name = "AddNewMotorcycleModelRidingMode")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> AddNew(MotorcycleModelRidingModeDTO DTO)
        {
           


            if (DTO == null || DTO.MotorcycleModelID <= 0 || DTO.RidingModeID <= 0)
                return BadRequest("You should follow the requirements.");

            if (await MotorcycleModels.Find(DTO.MotorcycleModelID)==null)
                return NotFound($"Not found MotorcycleModel with ID {DTO.MotorcycleModelID}");

            if (!await RidingModes.IsRidingModeExistsByID(DTO.RidingModeID))
                return NotFound($"Not found RidingMode with ID {DTO.RidingModeID}");

            if (await MotorcycleModelRidingModes.IsExistsByModelIDAndRidingModeID(DTO.MotorcycleModelID, DTO.RidingModeID))
                return BadRequest("This RidingMode is already assigned to this MotorcycleModel.");




            MotorcycleModelRidingModes MotorcycleModelRidingMode =
                new MotorcycleModelRidingModes(DTO);

            if (await MotorcycleModelRidingMode.Save())
                return StatusCode(201, true);

            return StatusCode(500, "Server error");
        }

    }
}
