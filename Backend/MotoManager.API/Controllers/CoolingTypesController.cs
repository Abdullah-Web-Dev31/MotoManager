using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.CoolingTypesdto;
using MotoManager.DAL.DTOs.FuelTypedto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoolingTypesController : ControllerBase
    {

        [HttpGet("IsCoolingByIDExists/{CoolingTypeID}", Name = "IsCoolingByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsCoolingByIDExists(int CoolingTypeID)
        {
            if (CoolingTypeID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");
            if (await CoolingTypes.IsCoolingTypeExistsByID(CoolingTypeID))
                return (true);
            return NotFound($"Not found the type with {CoolingTypeID}");
        }


        [HttpGet("IsCoolingByNameExists/{CoolingTypeName}", Name = "IsCoolingByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsCoolingByNameExists(string CoolingTypeName)
        {
            if (string.IsNullOrWhiteSpace(CoolingTypeName))
                return BadRequest("the input shouldnt be empty ");
            if (await CoolingTypes.IsCoolingTypeExistsByName(CoolingTypeName))
                return (true);
            return NotFound($"Not found the type with {CoolingTypeName}");
        }

        [HttpDelete("DeleteCoolingType/{CoolingTypeID}", Name = "DeleteCoolingType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteCoolingType(int CoolingTypeID)
        {
            if (CoolingTypeID <= 0) return BadRequest("Input should be greater than zero");
            return Ok(await CoolingTypes.Delete(CoolingTypeID));
        }

        [HttpGet("GetCoolingTypeByID/{CoolingTypeID}", Name = "GetCoolingTypeByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<ActionResult<CoolingTypesDTO>> GetCoolingTypeByID(int CoolingTypeID)
        {
            if (CoolingTypeID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");

            var coolingType = await CoolingTypes.Find(CoolingTypeID);

            if (coolingType == null)
                return NotFound($"Not found any type of cooling type with {CoolingTypeID}");
            return Ok(coolingType.CoolingTypeDto);

        }

        [HttpGet("GetCoolingTypeByName/{CoolingTypeName}", Name = "GetCoolingTypeByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<CoolingTypesDTO>> GetCoolingTypeByName(string CoolingTypeName)
        {
            if (string.IsNullOrWhiteSpace(CoolingTypeName))
                return BadRequest(" the input shouldnt be empty");

            var coolingType = await CoolingTypes.Find(CoolingTypeName);

            if (coolingType == null)
                return NotFound($"Not found any type of cooling type with {CoolingTypeName}");
            return Ok(coolingType.CoolingTypeDto);

        }

        [HttpGet("GetAllCoolingTypes", Name = "GetAllCoolingTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<CoolingTypesDTO>>> GetAllCoolingTypes()
        {
            var coolingTypes = await CoolingTypes.GetAllCoolingTypes();

            if (coolingTypes == null || !coolingTypes.Any())
            {
                return NotFound("Not Found Any type");

            }
            return Ok(coolingTypes);
        }

        [HttpPut("UpdateCoolingType", Name = "UpdateCoolingType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateCoolingType(CoolingTypesDTO coolingTypedto)
        {
            if (coolingTypedto == null || coolingTypedto.CoolingTypeID <= 0 || coolingTypedto.CoolingTypeName.Trim().Length <= 0)
            {
                return BadRequest("you should follow the requirments ");

            }
            CoolingTypes? coolingType = await CoolingTypes.Find(coolingTypedto.CoolingTypeID);
            if (coolingType == null) return NotFound($"Not found any Cooling type with {coolingTypedto.CoolingTypeID}");

            if (coolingTypedto.CoolingTypeName != coolingType.CoolingTypeName && await CoolingTypes.IsCoolingTypeExistsByName(coolingTypedto.CoolingTypeName))
                return BadRequest("This Cooling Name is already exists");

            coolingType.CoolingTypeName = coolingTypedto.CoolingTypeName;
            if (await coolingType.Save())
                return Ok(true);
            return Ok(false);


        }

        [HttpPost("AddNewCoolingType/{CoolingTypeName}", Name = "AddNewCoolingType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CoolingTypesDTO>> AddNewCoolingType(string CoolingTypeName)
        {
            if (CoolingTypeName.Trim().Length < 3) return BadRequest("the input should not be les than 3 characters");
            if (await CoolingTypes.IsCoolingTypeExistsByName(CoolingTypeName.Trim()))
                return BadRequest("This cooling type is already exists");
            CoolingTypes coolingType = new CoolingTypes(new CoolingTypesDTO(coolingTypeID: 999, coolingTypeName: CoolingTypeName), CoolingTypes.enMode.AddMew);

            if (await coolingType.Save())
            {
                return CreatedAtRoute("GetCoolingTypeByID", new { CoolingTypeID = coolingType.CoolingTypeID }, coolingType.CoolingTypeDto);
            }
            return StatusCode(500, "Servr error");

        }


    }
}
