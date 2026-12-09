using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.DriveTypesdto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriveTypesController : ControllerBase
    {

        [HttpGet("IsDriveTypeByIDExists/{DriveTypeID}", Name = "IsDriveTypeByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsDriveTypeByIDExists(int DriveTypeID)
        {
            if (DriveTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            if (await DriveTypes.IsDriveTypeExistsByID(DriveTypeID))
                return true;

            return NotFound($"Not found the type with {DriveTypeID}");
        }


        [HttpGet("IsDriveTypeByNameExists/{DriveTypeName}", Name = "IsDriveTypeByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsDriveTypeByNameExists(string DriveTypeName)
        {
            if (string.IsNullOrWhiteSpace(DriveTypeName))
                return BadRequest("The input shouldn't be empty");

            if (await DriveTypes.IsDriveTypeExistsByName(DriveTypeName))
                return true;

            return NotFound($"Not found the type with {DriveTypeName}");
        }


        [HttpDelete("DeleteDriveType/{DriveTypeID}", Name = "DeleteDriveType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteDriveType(int DriveTypeID)
        {
            if (DriveTypeID <= 0)
                return BadRequest("Input should be greater than zero");

            return Ok(await DriveTypes.Delete(DriveTypeID));
        }


        [HttpGet("GetDriveTypeByID/{DriveTypeID}", Name = "GetDriveTypeByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DriveTypesDTO>> GetDriveTypeByID(int DriveTypeID)
        {
            if (DriveTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            var driveType = await DriveTypes.Find(DriveTypeID);

            if (driveType == null)
                return NotFound($"Not found any type of drive with {DriveTypeID}");

            return Ok(driveType.DriveTypeDTO);
        }


        [HttpGet("GetDriveTypeByName/{DriveTypeName}", Name = "GetDriveTypeByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DriveTypesDTO>> GetDriveTypeByName(string DriveTypeName)
        {
            if (string.IsNullOrWhiteSpace(DriveTypeName))
                return BadRequest("The input shouldn't be empty");

            var driveType = await DriveTypes.Find(DriveTypeName);

            if (driveType == null)
                return NotFound($"Not found any type of drive with {DriveTypeName}");

            return Ok(driveType.DriveTypeDTO);
        }


        [HttpGet("GetAllDriveTypes", Name = "GetAllDriveTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<DriveTypesDTO>>> GetAllDriveTypes()
        {
            var driveTypes = await DriveTypes.GetAllDriveTypes();

            if (driveTypes == null || !driveTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(driveTypes);
        }


        [HttpGet("GetAllDriveTypesOnlyNames", Name = "GetAllDriveTypesOnlyNames")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<string>>> GetAllDriveTypesOnlyNames()
        {
            var driveTypes = await DriveTypes.GetAllDriveTypesOnlyNames();

            if (driveTypes == null || !driveTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(driveTypes);
        }


        [HttpPut("UpdateDriveType", Name = "UpdateDriveType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateDriveType(DriveTypesDTO driveTypesDTO)
        {
            if (driveTypesDTO == null ||
                driveTypesDTO.DriveTypeID <= 0 ||
                string.IsNullOrWhiteSpace(driveTypesDTO.DriveTypeName))
            {
                return BadRequest("You should follow the requirements");
            }

            DriveTypes? driveType = await DriveTypes.Find(driveTypesDTO.DriveTypeID);

            if (driveType == null)
                return NotFound($"Not found any drive type with {driveTypesDTO.DriveTypeID}");

            if (driveTypesDTO.DriveTypeName != driveType.DriveTypeName &&
                await DriveTypes.IsDriveTypeExistsByName(driveTypesDTO.DriveTypeName))
            {
                return BadRequest("This drive type name already exists");
            }

            driveType.DriveTypeName = driveTypesDTO.DriveTypeName;

            if (await driveType.Save())
                return Ok(true);

            return Ok(false);
        }


        [HttpPost("AddNewDriveType/{DriveTypeName}", Name = "AddNewDriveType")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DriveTypesDTO>> AddNewDriveType(string DriveTypeName)
        {
            if (string.IsNullOrWhiteSpace(DriveTypeName) || DriveTypeName.Trim().Length < 3)
                return BadRequest("The input should not be less than 3 characters");

            if (await DriveTypes.IsDriveTypeExistsByName(DriveTypeName.Trim()))
                return BadRequest("This drive type already exists");

            DriveTypes driveType = new DriveTypes(
                new DriveTypesDTO(
                    driveTypeID: 999,
                    driveTypeName: DriveTypeName.Trim()
                ),
                DriveTypes.enMode.AddMew
            );

            if (await driveType.Save())
            {
                return CreatedAtRoute(
                    "GetDriveTypeByID",
                    new { DriveTypeID = driveType.DriveTypeID },
                    driveType.DriveTypeDTO
                );
            }

            return StatusCode(500, "Server error");
        }

    }
}
