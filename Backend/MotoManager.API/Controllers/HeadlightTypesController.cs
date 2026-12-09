using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.HeadLightTypesdto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HeadlightTypesController : ControllerBase
    {

        [HttpGet("IsHeadlightTypeByIDExists/{HeadlightTypeID}", Name = "IsHeadlightTypeByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsHeadlightTypeByIDExists(int HeadlightTypeID)
        {
            if (HeadlightTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            if (await HeadlightTypes.IsHeadlightTypeExistsByID(HeadlightTypeID))
                return true;

            return NotFound($"Not found the type with {HeadlightTypeID}");
        }


        [HttpGet("IsHeadlightTypeByNameExists/{HeadlightTypeName}", Name = "IsHeadlightTypeByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsHeadlightTypeByNameExists(string HeadlightTypeName)
        {
            if (string.IsNullOrWhiteSpace(HeadlightTypeName))
                return BadRequest("The input shouldn't be empty");

            if (await HeadlightTypes.IsHeadlightTypeExistsByName(HeadlightTypeName))
                return true;

            return NotFound($"Not found the type with {HeadlightTypeName}");
        }


        [HttpDelete("DeleteHeadlightType/{HeadlightTypeID}", Name = "DeleteHeadlightType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteHeadlightType(int HeadlightTypeID)
        {
            if (HeadlightTypeID <= 0)
                return BadRequest("Input should be greater than zero");

            return Ok(await HeadlightTypes.Delete(HeadlightTypeID));
        }


        [HttpGet("GetHeadlightTypeByID/{HeadlightTypeID}", Name = "GetHeadlightTypeByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HeadlightTypesDTO>> GetHeadlightTypeByID(int HeadlightTypeID)
        {
            if (HeadlightTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            var headlightType = await HeadlightTypes.Find(HeadlightTypeID);

            if (headlightType == null)
                return NotFound($"Not found any type of headlight with {HeadlightTypeID}");

            return Ok(headlightType.HeadlightTypeDTO);
        }


        [HttpGet("GetHeadlightTypeByName/{HeadlightTypeName}", Name = "GetHeadlightTypeByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HeadlightTypesDTO>> GetHeadlightTypeByName(string HeadlightTypeName)
        {
            if (string.IsNullOrWhiteSpace(HeadlightTypeName))
                return BadRequest("The input shouldn't be empty");

            var headlightType = await HeadlightTypes.Find(HeadlightTypeName);

            if (headlightType == null)
                return NotFound($"Not found any type of headlight with {HeadlightTypeName}");

            return Ok(headlightType.HeadlightTypeDTO);
        }


        [HttpGet("GetAllHeadlightTypes", Name = "GetAllHeadlightTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<HeadlightTypesDTO>>> GetAllHeadlightTypes()
        {
            var headlightTypes = await HeadlightTypes.GetAllHeadlightTypes();

            if (headlightTypes == null || !headlightTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(headlightTypes);
        }


        [HttpGet("GetAllHeadlightTypesOnlyNames", Name = "GetAllHeadlightTypesOnlyNames")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<string>>> GetAllHeadlightTypesOnlyNames()
        {
            var headlightTypes = await HeadlightTypes.GetAllHeadlightTypesOnlyNames();

            if (headlightTypes == null || !headlightTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(headlightTypes);
        }


        [HttpPut("UpdateHeadlightType", Name = "UpdateHeadlightType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateHeadlightType(HeadlightTypesDTO headlightTypesDTO)
        {
            if (headlightTypesDTO == null ||
                headlightTypesDTO.HeadlightTypeID <= 0 ||
                string.IsNullOrWhiteSpace(headlightTypesDTO.HeadlightTypeName))
            {
                return BadRequest("You should follow the requirements");
            }

            HeadlightTypes? headlightType = await HeadlightTypes.Find(headlightTypesDTO.HeadlightTypeID);

            if (headlightType == null)
                return NotFound($"Not found any headlight type with {headlightTypesDTO.HeadlightTypeID}");

            if (headlightTypesDTO.HeadlightTypeName != headlightType.HeadlightTypeName &&
                await HeadlightTypes.IsHeadlightTypeExistsByName(headlightTypesDTO.HeadlightTypeName))
            {
                return BadRequest("This headlight type name already exists");
            }

            headlightType.HeadlightTypeName = headlightTypesDTO.HeadlightTypeName;

            if (await headlightType.Save())
                return Ok(true);

            return Ok(false);
        }


        [HttpPost("AddNewHeadlightType/{HeadlightTypeName}", Name = "AddNewHeadlightType")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<HeadlightTypesDTO>> AddNewHeadlightType(string HeadlightTypeName)
        {
            if (string.IsNullOrWhiteSpace(HeadlightTypeName) || HeadlightTypeName.Trim().Length < 3)
                return BadRequest("The input should not be less than 3 characters");

            if (await HeadlightTypes.IsHeadlightTypeExistsByName(HeadlightTypeName.Trim()))
                return BadRequest("This headlight type already exists");

            HeadlightTypes headlightType = new HeadlightTypes(
                new HeadlightTypesDTO(
                    headlightTypeID: 999,
                    headlightTypeName: HeadlightTypeName.Trim()
                ),
                HeadlightTypes.enMode.AddMew
            );

            if (await headlightType.Save())
            {
                return CreatedAtRoute(
                    "GetHeadlightTypeByID",
                    new { HeadlightTypeID = headlightType.HeadlightTypeID },
                    headlightType.HeadlightTypeDTO
                );
            }

            return StatusCode(500, "Server error");
        }

    }
}
