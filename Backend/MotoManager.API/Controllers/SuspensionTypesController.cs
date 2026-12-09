using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.SuspensionTypesdto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuspensionTypesController : ControllerBase
    {


        [HttpGet("IsSuspensionTypeByIDExists/{SuspensionTypeID}", Name = "IsSuspensionTypeByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsSuspensionTypeByIDExists(int SuspensionTypeID)
        {
            if (SuspensionTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            if (await SuspensionTypes.IsSuspensionTypeExistsByID(SuspensionTypeID))
                return true;

            return NotFound($"Not found the type with {SuspensionTypeID}");
        }


        [HttpGet("IsSuspensionTypeByNameExists/{SuspensionTypeName}", Name = "IsSuspensionTypeByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsSuspensionTypeByNameExists(string SuspensionTypeName)
        {
            if (string.IsNullOrWhiteSpace(SuspensionTypeName))
                return BadRequest("The input shouldn't be empty");

            if (await SuspensionTypes.IsSuspensionTypeExistsByName(SuspensionTypeName))
                return true;

            return NotFound($"Not found the type with {SuspensionTypeName}");
        }


        [HttpDelete("DeleteSuspensionType/{SuspensionTypeID}", Name = "DeleteSuspensionType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteSuspensionType(int SuspensionTypeID)
        {
            if (SuspensionTypeID <= 0)
                return BadRequest("Input should be greater than zero");

            return Ok(await SuspensionTypes.Delete(SuspensionTypeID));
        }


        [HttpGet("GetSuspensionTypeByID/{SuspensionTypeID}", Name = "GetSuspensionTypeByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SuspensionTypesDTO>> GetSuspensionTypeByID(int SuspensionTypeID)
        {
            if (SuspensionTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            var suspensionType = await SuspensionTypes.Find(SuspensionTypeID);

            if (suspensionType == null)
                return NotFound($"Not found any type of suspension with {SuspensionTypeID}");

            return Ok(suspensionType.SuspensionTypeDTO);
        }


        [HttpGet("GetSuspensionTypeByName/{SuspensionTypeName}", Name = "GetSuspensionTypeByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SuspensionTypesDTO>> GetSuspensionTypeByName(string SuspensionTypeName)
        {
            if (string.IsNullOrWhiteSpace(SuspensionTypeName))
                return BadRequest("The input shouldn't be empty");

            var suspensionType = await SuspensionTypes.Find(SuspensionTypeName);

            if (suspensionType == null)
                return NotFound($"Not found any type of suspension with {SuspensionTypeName}");

            return Ok(suspensionType.SuspensionTypeDTO);
        }


        [HttpGet("GetAllSuspensionTypes", Name = "GetAllSuspensionTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<SuspensionTypesDTO>>> GetAllSuspensionTypes()
        {
            var suspensionTypes = await SuspensionTypes.GetAllSuspensionTypes();

            if (suspensionTypes == null || !suspensionTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(suspensionTypes);
        }


        [HttpGet("GetAllSuspensionTypesOnlyNames", Name = "GetAllSuspensionTypesOnlyNames")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<string>>> GetAllSuspensionTypesOnlyNames()
        {
            var suspensionTypes = await SuspensionTypes.GetAllSuspensionTypesOnlyNames();

            if (suspensionTypes == null || !suspensionTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(suspensionTypes);
        }


        [HttpPut("UpdateSuspensionType", Name = "UpdateSuspensionType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateSuspensionType(SuspensionTypesDTO suspensionTypesDTO)
        {
            if (suspensionTypesDTO == null ||
                suspensionTypesDTO.SuspensionTypeID <= 0 ||
                string.IsNullOrWhiteSpace(suspensionTypesDTO.SuspensionTypeName))
            {
                return BadRequest("You should follow the requirements");
            }

            SuspensionTypes? suspensionType = await SuspensionTypes.Find(suspensionTypesDTO.SuspensionTypeID);

            if (suspensionType == null)
                return NotFound($"Not found any suspension type with {suspensionTypesDTO.SuspensionTypeID}");

            if (suspensionTypesDTO.SuspensionTypeName != suspensionType.SuspensionTypeName &&
                await SuspensionTypes.IsSuspensionTypeExistsByName(suspensionTypesDTO.SuspensionTypeName))
            {
                return BadRequest("This suspension type name already exists");
            }

            suspensionType.SuspensionTypeName = suspensionTypesDTO.SuspensionTypeName;

            if (await suspensionType.Save())
                return Ok(true);

            return Ok(false);
        }


        [HttpPost("AddNewSuspensionType/{SuspensionTypeName}", Name = "AddNewSuspensionType")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SuspensionTypesDTO>> AddNewSuspensionType(string SuspensionTypeName)
        {
            if (string.IsNullOrWhiteSpace(SuspensionTypeName) || SuspensionTypeName.Trim().Length < 3)
                return BadRequest("The input should not be less than 3 characters");

            if (await SuspensionTypes.IsSuspensionTypeExistsByName(SuspensionTypeName.Trim()))
                return BadRequest("This suspension type already exists");

            SuspensionTypes suspensionType = new SuspensionTypes(
                new SuspensionTypesDTO(
                    suspensionTypeID: 999,
                    suspensionTypeName: SuspensionTypeName.Trim()
                ),
                SuspensionTypes.enMode.AddMew
            );

            if (await suspensionType.Save())
            {
                return CreatedAtRoute(
                    "GetSuspensionTypeByID",
                    new { SuspensionTypeID = suspensionType.SuspensionTypeID },
                    suspensionType.SuspensionTypeDTO
                );
            }

            return StatusCode(500, "Server error");
        }

    }
}
