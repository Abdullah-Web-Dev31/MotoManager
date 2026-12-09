using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.BrakeTypesdto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrakeTypesController : ControllerBase
    {


        [HttpGet("IsBrakeTypeByIDExists/{BrakeTypeID}", Name = "IsBrakeTypeByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsBrakeTypeByIDExists(int BrakeTypeID)
        {
            if (BrakeTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            if (await BrakeTypes.IsBrakeTypeExistsByID(BrakeTypeID))
                return true;

            return NotFound($"Not found the type with {BrakeTypeID}");
        }


        [HttpGet("IsBrakeTypeByNameExists/{BrakeTypeName}", Name = "IsBrakeTypeByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsBrakeTypeByNameExists(string BrakeTypeName)
        {
            if (string.IsNullOrWhiteSpace(BrakeTypeName))
                return BadRequest("The input shouldn't be empty");

            if (await BrakeTypes.IsBrakeTypeExistsByName(BrakeTypeName))
                return true;

            return NotFound($"Not found the type with {BrakeTypeName}");
        }


        [HttpDelete("DeleteBrakeType/{BrakeTypeID}", Name = "DeleteBrakeType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteBrakeType(int BrakeTypeID)
        {
            if (BrakeTypeID <= 0)
                return BadRequest("Input should be greater than zero");

            return Ok(await BrakeTypes.Delete(BrakeTypeID));
        }


        [HttpGet("GetBrakeTypeByID/{BrakeTypeID}", Name = "GetBrakeTypeByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BrakeTypesDTO>> GetBrakeTypeByID(int BrakeTypeID)
        {
            if (BrakeTypeID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            var brakeType = await BrakeTypes.Find(BrakeTypeID);

            if (brakeType == null)
                return NotFound($"Not found any type of brake with {BrakeTypeID}");

            return Ok(brakeType.BrakeTypeDTO);
        }


        [HttpGet("GetBrakeTypeByName/{BrakeTypeName}", Name = "GetBrakeTypeByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BrakeTypesDTO>> GetBrakeTypeByName(string BrakeTypeName)
        {
            if (string.IsNullOrWhiteSpace(BrakeTypeName))
                return BadRequest("The input shouldn't be empty");

            var brakeType = await BrakeTypes.Find(BrakeTypeName);

            if (brakeType == null)
                return NotFound($"Not found any type of brake with {BrakeTypeName}");

            return Ok(brakeType.BrakeTypeDTO);
        }


        [HttpGet("GetAllBrakeTypes", Name = "GetAllBrakeTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<BrakeTypesDTO>>> GetAllBrakeTypes()
        {
            var brakeTypes = await BrakeTypes.GetAllBrakeTypes();

            if (brakeTypes == null || !brakeTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(brakeTypes);
        }


        [HttpGet("GetAllBrakeTypesOnlyNames", Name = "GetAllBrakeTypesOnlyNames")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<string>>> GetAllBrakeTypesOnlyNames()
        {
            var brakeTypes = await BrakeTypes.GetAllBrakeTypesOnlyNames();

            if (brakeTypes == null || !brakeTypes.Any())
            {
                return NotFound("Not Found Any type");
            }

            return Ok(brakeTypes);
        }


        [HttpPut("UpdateBrakeType", Name = "UpdateBrakeType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateBrakeType(BrakeTypesDTO brakeTypesDTO)
        {
            if (brakeTypesDTO == null ||
                brakeTypesDTO.BrakeTypeID <= 0 ||
                string.IsNullOrWhiteSpace(brakeTypesDTO.BrakeTypeName))
            {
                return BadRequest("You should follow the requirements");
            }

            BrakeTypes? brakeType = await BrakeTypes.Find(brakeTypesDTO.BrakeTypeID);

            if (brakeType == null)
                return NotFound($"Not found any brake type with {brakeTypesDTO.BrakeTypeID}");

            if (brakeTypesDTO.BrakeTypeName != brakeType.BrakeTypeName &&
                await BrakeTypes.IsBrakeTypeExistsByName(brakeTypesDTO.BrakeTypeName))
            {
                return BadRequest("This brake type name already exists");
            }

            brakeType.BrakeTypeName = brakeTypesDTO.BrakeTypeName;

            if (await brakeType.Save())
                return Ok(true);

            return Ok(false);
        }


        [HttpPost("AddNewBrakeType/{BrakeTypeName}", Name = "AddNewBrakeType")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BrakeTypesDTO>> AddNewBrakeType(string BrakeTypeName)
        {
            if (string.IsNullOrWhiteSpace(BrakeTypeName) || BrakeTypeName.Trim().Length < 3)
                return BadRequest("The input should not be less than 3 characters");

            if (await BrakeTypes.IsBrakeTypeExistsByName(BrakeTypeName.Trim()))
                return BadRequest("This brake type already exists");

            BrakeTypes brakeType = new BrakeTypes(
                new BrakeTypesDTO(
                    brakeTypeID: 999,
                    brakeTypeName: BrakeTypeName.Trim()
                ),
                BrakeTypes.enMode.AddMew
            );

            if (await brakeType.Save())
            {
                return CreatedAtRoute(
                    "GetBrakeTypeByID",
                    new { BrakeTypeID = brakeType.BrakeTypeID },
                    brakeType.BrakeTypeDTO
                );
            }

            return StatusCode(500, "Server error");
        }


    }
}
