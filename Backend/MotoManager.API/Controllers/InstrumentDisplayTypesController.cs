using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.InstrumentDisplayTypesdto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstrumentDisplayTypesController : ControllerBase
    {

        [HttpGet("IsInstrumentDisplayTypeByIDExists/{InstrumentDisplayTypeID}", Name = "IsInstrumentDisplayTypeByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsInstrumentDisplayTypeByIDExists(int InstrumentDisplayTypeID)
        {
            if (InstrumentDisplayTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            if (await InstrumentDisplayTypes.IsInstrumentDisplayTypeExistsByID(InstrumentDisplayTypeID))
                return true;

            return NotFound($"Not found the type with {InstrumentDisplayTypeID}");
        }


        [HttpGet("IsInstrumentDisplayTypeByNameExists/{InstrumentDisplayTypeName}", Name = "IsInstrumentDisplayTypeByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsInstrumentDisplayTypeByNameExists(string InstrumentDisplayTypeName)
        {
            if (string.IsNullOrWhiteSpace(InstrumentDisplayTypeName))
                return BadRequest("The input shouldn't be empty");

            if (await InstrumentDisplayTypes.IsInstrumentDisplayTypeExistsByName(InstrumentDisplayTypeName))
                return true;

            return NotFound($"Not found the type with {InstrumentDisplayTypeName}");
        }


        [HttpDelete("DeleteInstrumentDisplayType/{InstrumentDisplayTypeID}", Name = "DeleteInstrumentDisplayType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteInstrumentDisplayType(int InstrumentDisplayTypeID)
        {
            if (InstrumentDisplayTypeID <= 0)
                return BadRequest("Input should be greater than zero");

            return Ok(await InstrumentDisplayTypes.Delete(InstrumentDisplayTypeID));
        }


        [HttpGet("GetInstrumentDisplayTypeByID/{InstrumentDisplayTypeID}", Name = "GetInstrumentDisplayTypeByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InstrumentDisplayTypesDTO>> GetInstrumentDisplayTypeByID(int InstrumentDisplayTypeID)
        {
            if (InstrumentDisplayTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            var instrumentDisplayType = await InstrumentDisplayTypes.Find(InstrumentDisplayTypeID);

            if (instrumentDisplayType == null)
                return NotFound($"Not found any instrument display type with {InstrumentDisplayTypeID}");

            return Ok(instrumentDisplayType.InstrumentDisplayTypeDTO);
        }


        [HttpGet("GetInstrumentDisplayTypeByName/{InstrumentDisplayTypeName}", Name = "GetInstrumentDisplayTypeByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<InstrumentDisplayTypesDTO>> GetInstrumentDisplayTypeByName(string InstrumentDisplayTypeName)
        {
            if (string.IsNullOrWhiteSpace(InstrumentDisplayTypeName))
                return BadRequest("The input shouldn't be empty");

            var instrumentDisplayType = await InstrumentDisplayTypes.Find(InstrumentDisplayTypeName);

            if (instrumentDisplayType == null)
                return NotFound($"Not found any instrument display type with {InstrumentDisplayTypeName}");

            return Ok(instrumentDisplayType.InstrumentDisplayTypeDTO);
        }


        [HttpGet("GetAllInstrumentDisplayTypes", Name = "GetAllInstrumentDisplayTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<InstrumentDisplayTypesDTO>>> GetAllInstrumentDisplayTypes()
        {
            var instrumentDisplayTypes = await InstrumentDisplayTypes.GetAllInstrumentDisplayTypes();

            if (instrumentDisplayTypes == null || !instrumentDisplayTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(instrumentDisplayTypes);
        }


        [HttpGet("GetAllInstrumentDisplayTypesOnlyNames", Name = "GetAllInstrumentDisplayTypesOnlyNames")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<string>>> GetAllInstrumentDisplayTypesOnlyNames()
        {
            var instrumentDisplayTypes = await InstrumentDisplayTypes.GetAllInstrumentDisplayTypesOnlyNames();

            if (instrumentDisplayTypes == null || !instrumentDisplayTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(instrumentDisplayTypes);
        }


        [HttpPut("UpdateInstrumentDisplayType", Name = "UpdateInstrumentDisplayType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateInstrumentDisplayType(InstrumentDisplayTypesDTO instrumentDisplayTypesDTO)
        {
            if (instrumentDisplayTypesDTO == null ||
                instrumentDisplayTypesDTO.InstrumentDisplayTypeID <= 0 ||
                string.IsNullOrWhiteSpace(instrumentDisplayTypesDTO.InstrumentDisplayTypeName))
            {
                return BadRequest("You should follow the requirements");
            }

            InstrumentDisplayTypes? instrumentDisplayType = await InstrumentDisplayTypes.Find(instrumentDisplayTypesDTO.InstrumentDisplayTypeID);

            if (instrumentDisplayType == null)
                return NotFound($"Not found any instrument display type with {instrumentDisplayTypesDTO.InstrumentDisplayTypeID}");

            if (instrumentDisplayTypesDTO.InstrumentDisplayTypeName != instrumentDisplayType.InstrumentDisplayTypeName &&
                await InstrumentDisplayTypes.IsInstrumentDisplayTypeExistsByName(instrumentDisplayTypesDTO.InstrumentDisplayTypeName))
            {
                return BadRequest("This instrument display type name already exists");
            }

            instrumentDisplayType.InstrumentDisplayTypeName = instrumentDisplayTypesDTO.InstrumentDisplayTypeName;

            if (await instrumentDisplayType.Save())
                return Ok(true);

            return Ok(false);
        }


        [HttpPost("AddNewInstrumentDisplayType/{InstrumentDisplayTypeName}", Name = "AddNewInstrumentDisplayType")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<InstrumentDisplayTypesDTO>> AddNewInstrumentDisplayType(string InstrumentDisplayTypeName)
        {
            if (string.IsNullOrWhiteSpace(InstrumentDisplayTypeName) || InstrumentDisplayTypeName.Trim().Length < 3)
                return BadRequest("The input should not be less than 3 characters");

            if (await InstrumentDisplayTypes.IsInstrumentDisplayTypeExistsByName(InstrumentDisplayTypeName.Trim()))
                return BadRequest("This instrument display type already exists");

            InstrumentDisplayTypes instrumentDisplayType = new InstrumentDisplayTypes(
                new InstrumentDisplayTypesDTO(
                    instrumentDisplayTypeID: 999,
                    instrumentDisplayTypeName: InstrumentDisplayTypeName.Trim()
                ),
                InstrumentDisplayTypes.enMode.AddMew
            );

            if (await instrumentDisplayType.Save())
            {
                return CreatedAtRoute(
                    "GetInstrumentDisplayTypeByID",
                    new { InstrumentDisplayTypeID = instrumentDisplayType.InstrumentDisplayTypeID },
                    instrumentDisplayType.InstrumentDisplayTypeDTO
                );
            }

            return StatusCode(500, "Server error");
        }

    }
}
