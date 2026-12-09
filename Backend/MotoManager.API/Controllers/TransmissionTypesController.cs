using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.TransmissionTypedto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransmissionTypesController : ControllerBase
    {


        [HttpGet("IsTransmissionTypeByIDExists/{TransmissionTypeID}", Name = "IsTransmissionTypeByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsTransmissionTypeByIDExists(int TransmissionTypeID)
        {
            if (TransmissionTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            if (await TransmissionTypes.IsTransmissionTypeExistsByID(TransmissionTypeID))
                return true;

            return NotFound($"Not found the type with {TransmissionTypeID}");
        }


        [HttpGet("IsTransmissionTypeByNameExists/{TransmissionTypeName}", Name = "IsTransmissionTypeByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsTransmissionTypeByNameExists(string TransmissionTypeName)
        {
            if (string.IsNullOrWhiteSpace(TransmissionTypeName))
                return BadRequest("The input shouldn't be empty");

            if (await TransmissionTypes.IsTransmissionTypeExistsByName(TransmissionTypeName))
                return true;

            return NotFound($"Not found the type with {TransmissionTypeName}");
        }


        [HttpDelete("DeleteTransmissionType/{TransmissionTypeID}", Name = "DeleteTransmissionType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteTransmissionType(int TransmissionTypeID)
        {
            if (TransmissionTypeID <= 0)
                return BadRequest("Input should be greater than zero");

            return Ok(await TransmissionTypes.Delete(TransmissionTypeID));
        }


        [HttpGet("GetTransmissionTypeByID/{TransmissionTypeID}", Name = "GetTransmissionTypeByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TransmissionTypesDTO>> GetTransmissionTypeByID(int TransmissionTypeID)
        {
            if (TransmissionTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            var transmissionType = await TransmissionTypes.Find(TransmissionTypeID);

            if (transmissionType == null)
                return NotFound($"Not found any type of transmission with {TransmissionTypeID}");

            return Ok(transmissionType.TransmissionTypeDTO);
        }


        [HttpGet("GetTransmissionTypeByName/{TransmissionTypeName}", Name = "GetTransmissionTypeByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TransmissionTypesDTO>> GetTransmissionTypeByName(string TransmissionTypeName)
        {
            if (string.IsNullOrWhiteSpace(TransmissionTypeName))
                return BadRequest("The input shouldn't be empty");

            var transmissionType = await TransmissionTypes.Find(TransmissionTypeName);

            if (transmissionType == null)
                return NotFound($"Not found any type of transmission with {TransmissionTypeName}");

            return Ok(transmissionType.TransmissionTypeDTO);
        }


        [HttpGet("GetAllTransmissionTypes", Name = "GetAllTransmissionTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<TransmissionTypesDTO>>> GetAllTransmissionTypes()
        {
            var transmissionTypes = await TransmissionTypes.GetAllTransmissionTypes();

            if (transmissionTypes == null || !transmissionTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(transmissionTypes);
        }


        [HttpGet("GetAllTransmissionTypesOnlyNames", Name = "GetAllTransmissionTypesOnlyNames")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<string>>> GetAllTransmissionTypesOnlyNames()
        {
            var transmissionTypes = await TransmissionTypes.GetAllTransmissionTypesOnlyNames();

            if (transmissionTypes == null || !transmissionTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(transmissionTypes);
        }


        [HttpPut("UpdateTransmissionType", Name = "UpdateTransmissionType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateTransmissionType(TransmissionTypesDTO transmissionTypesDTO)
        {
            if (transmissionTypesDTO == null ||
                transmissionTypesDTO.TransmissionTypeID <= 0 ||
                string.IsNullOrWhiteSpace(transmissionTypesDTO.TransmissionTypeName))
            {
                return BadRequest("You should follow the requirements");
            }

            TransmissionTypes? transmissionType = await TransmissionTypes.Find(transmissionTypesDTO.TransmissionTypeID);

            if (transmissionType == null)
                return NotFound($"Not found any transmission type with {transmissionTypesDTO.TransmissionTypeID}");

            if (transmissionTypesDTO.TransmissionTypeName != transmissionType.TransmissionTypeName &&
                await TransmissionTypes.IsTransmissionTypeExistsByName(transmissionTypesDTO.TransmissionTypeName))
            {
                return BadRequest("This transmission type name already exists");
            }

            transmissionType.TransmissionTypeName = transmissionTypesDTO.TransmissionTypeName;

            if (await transmissionType.Save())
                return Ok(true);

            return Ok(false);
        }


        [HttpPost("AddNewTransmissionType/{TransmissionTypeName}", Name = "AddNewTransmissionType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TransmissionTypesDTO>> AddNewTransmissionType(string TransmissionTypeName)
        {
            if (string.IsNullOrWhiteSpace(TransmissionTypeName) || TransmissionTypeName.Trim().Length < 3)
                return BadRequest("The input should not be less than 3 characters");

            if (await TransmissionTypes.IsTransmissionTypeExistsByName(TransmissionTypeName.Trim()))
                return BadRequest("This transmission type already exists");

            TransmissionTypes transmissionType = new TransmissionTypes(
                new TransmissionTypesDTO(
                    transmissionTypeID: 999,
                    transmissionTypeName: TransmissionTypeName.Trim()
                ),
                TransmissionTypes.enMode.AddMew
            );

            if (await transmissionType.Save())
            {
                return CreatedAtRoute(
                    "GetTransmissionTypeByID",
                    new { TransmissionTypeID = transmissionType.TransmissionTypeID },
                    transmissionType.TransmissionTypeDTO
                );
            }

            return StatusCode(500, "Server error");
        }


    }
}
