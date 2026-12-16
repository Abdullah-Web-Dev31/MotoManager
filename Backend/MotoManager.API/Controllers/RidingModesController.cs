using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.RidingModedto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RidingModesController : ControllerBase
    {
        [HttpGet("IsRidingModeByIDExists/{RidingModeID}", Name = "IsRidingModeByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsRidingModeByIDExists(int RidingModeID)
        {
            if (RidingModeID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");

            if (await RidingModes.IsRidingModeExistsByID(RidingModeID))
                return (true);

            return NotFound($"Not found the type with {RidingModeID}");
        }


        [HttpGet("IsRidingModeByNameExists/{RidingModeName}", Name = "IsRidingModeByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsRidingModeByNameExists(string RidingModeName)
        {
            if (string.IsNullOrWhiteSpace(RidingModeName))
                return BadRequest("the input shouldnt be empty ");

            if (await RidingModes.IsRidingModeExistsByName(RidingModeName))
                return (true);

            return NotFound($"Not found the type with {RidingModeName}");
        }


        [HttpDelete("DeleteRidingMode/{RidingModeID}", Name = "DeleteRidingMode")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteRidingMode(int RidingModeID)
        {
            if (RidingModeID <= 0)
                return BadRequest("Input should be greater than zero");

            return Ok(await RidingModes.Delete(RidingModeID));
        }


        [HttpGet("GetRidingModeByID/{RidingModeID}", Name = "GetRidingModeByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RidingModeDTO>> GetRidingModeByID(int RidingModeID)
        {
            if (RidingModeID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");

            var RidingMode = await RidingModes.Find(RidingModeID);

            if (RidingMode == null)
                return NotFound($"Not found any type of RidingMode with {RidingModeID}");

            return Ok(RidingMode.RidingModeDTO);
        }


        [HttpGet("GetRidingModeByName/{RidingModeName}", Name = "GetRidingModeByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<RidingModeDTO>> GetRidingModeByName(string RidingModeName)
        {
            if (string.IsNullOrWhiteSpace(RidingModeName))
                return BadRequest(" the input shouldnt be empty");

            var RidingMode = await RidingModes.Find(RidingModeName);

            if (RidingMode == null)
                return NotFound($"Not found any type of RidingMode with {RidingModeName}");

            return Ok(RidingMode.RidingModeDTO);
        }


        [HttpGet("GetAllRidingModes", Name = "GetAllRidingModes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<RidingModeDTO>>> GetAllRidingModes()
        {
            var RidingModesList = await RidingModes.GetAllRidingModes();

            if (RidingModesList == null || !RidingModesList.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(RidingModesList);
        }


        [HttpPut("UpdateRidingMode", Name = "UpdateRidingMode")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateRidingMode(RidingModeDTO RidingModeDTO)
        {
            if (RidingModeDTO == null || RidingModeDTO.RidingModeID <= 0 || RidingModeDTO.RidingModeName.Trim().Length <= 0)
            {
                return BadRequest("you should follow the requirments ");
            }

            RidingModes? RidingMode = await RidingModes.Find(RidingModeDTO.RidingModeID);

            if (RidingMode == null)
                return NotFound($"Not found any RidingMode with {RidingModeDTO.RidingModeID}");

            if (RidingModeDTO.RidingModeName != RidingMode.RidingModeName &&
                await RidingModes.IsRidingModeExistsByName(RidingModeDTO.RidingModeName))
                return BadRequest("This RidingMode name is already exists");

            RidingMode.RidingModeName = RidingModeDTO.RidingModeName;

            if (await RidingMode.Save())
                return Ok(true);

            return Ok(false);
        }


        [HttpPost("AddNewRidingMode/{RidingModeName}", Name = "AddNewRidingMode")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RidingModeDTO>> AddNewRidingMode(string RidingModeName)
        {
            if (RidingModeName.Trim().Length < 3)
                return BadRequest("the input should not be les than 3 characters");

            if (await RidingModes.IsRidingModeExistsByName(RidingModeName.Trim()))
                return BadRequest("This RidingMode is already exists");

            RidingModes RidingMode = new RidingModes(
                new RidingModeDTO(ridingModeID: 999, ridingModeName: RidingModeName),
                RidingModes.enMode.AddMew);

            if (await RidingMode.Save())
            {
                return CreatedAtRoute(
                    "GetRidingModeByID",
                    new { RidingModeID = RidingMode.RidingModeID },
                    RidingMode.RidingModeDTO);
            }

            return StatusCode(500, "Servr error");
        }
    }
}
