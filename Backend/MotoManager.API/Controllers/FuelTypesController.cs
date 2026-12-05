using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.FuelTypedto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuelTypesController : ControllerBase
    {
        [HttpGet("IsFuelByIDExists/{FuelTypeID}",Name = "IsFuelByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsFuelByIDExists(int FuelTypeID)
        {
            if (FuelTypeID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");
            if (await FuelTypes.IsFuelTypeExistsByID(FuelTypeID))
                return (true);
            return NotFound($"Not found the type with {FuelTypeID}");
        }


        [HttpGet("IsFuelByNameExists/{FuelTypeName}", Name = "IsFuelByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsFuelByNameExists(string FuelTypeName)
        {
            if (string.IsNullOrWhiteSpace(FuelTypeName))
                return BadRequest("the input shouldnt be empty ");
            if (await FuelTypes.IsFuelTypeExistsByName(FuelTypeName))
                return (true);
            return NotFound($"Not found the type with {FuelTypeName}");
        }

        [HttpDelete("DeleteFuel/{FuelTypeID}",Name = "DeleteFuel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>>DeleteFuel(int FuelTypeID)
        {
            if (FuelTypeID <= 0) return BadRequest("Input should be greater than zero");
            return Ok(await FuelTypes.Delete(FuelTypeID));
        }

        [HttpGet("GetFuelByID/{FuelTypeID}", Name = "GetFuelByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<ActionResult<FuelTypeDTO>>GetFuelTypeByID(int FuelTypeID)
        {
            if (FuelTypeID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");

            var fueltype = await FuelTypes.Find(FuelTypeID);

            if (fueltype == null)
                return NotFound($"Not found any type of fuel with {FuelTypeID}");
            return Ok(fueltype.FuelTypeDto);

        }

        [HttpGet("GetFuelByName/{FuelTypeName}", Name = "GetFuelByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<FuelTypeDTO>> GetFuelTypeByName(string FuelTypeName)
        {
            if (string.IsNullOrWhiteSpace(FuelTypeName))
                return BadRequest(" the input shouldnt be empty");

            var fueltype = await FuelTypes.Find(FuelTypeName);

            if (fueltype == null)
                return NotFound($"Not found any type of fuel with {FuelTypeName}");
            return Ok(fueltype.FuelTypeDto);

        }

        [HttpGet("GetAllFuelTypes",Name = "GetAllFuelTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<FuelTypeDTO>>> GetAllFuelTypes()
        {
            var fueltypes = await FuelTypes.GetAllFuelTypes();

            if (fueltypes == null || !fueltypes.Any())
            {
                return NotFound("Not Found Any type");

            }
            return Ok(fueltypes);
        }

        [HttpPut("UpdateFuelType",Name = "UpdateFuelType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateFuelType(FuelTypeDTO fueltypedto)
        {
            if(fueltypedto== null || fueltypedto.FuelTypeID<=0 || fueltypedto.FuelTypeName.Trim().Length <= 0)
            {
                return BadRequest("you should follow the requirments ");

            }
            FuelTypes ?fuelTypes = await FuelTypes.Find(fueltypedto.FuelTypeID);
            if (fuelTypes == null) return NotFound($"Not found any fuel woth {fueltypedto.FuelTypeID}");

            if (fueltypedto.FuelTypeName != fuelTypes.FuelTypeName && await FuelTypes.IsFuelTypeExistsByName(fueltypedto.FuelTypeName))
                return BadRequest("This Fuel of name is already exists");

            fuelTypes.FuelTypeName = fueltypedto.FuelTypeName;
            if(await fuelTypes.Save())
                return Ok(true);
            return Ok(false);

            
        }

        [HttpPost("AddNewFuel/{FuelTypeName}",Name = "AddNewFuel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<FuelTypeDTO>> AddNewFuel(string FuelTypeName)
        {
            if (FuelTypeName.Trim().Length<3) return BadRequest("the input should not be les than 3 characters");
            if (await FuelTypes.IsFuelTypeExistsByName(FuelTypeName.Trim()))
                return BadRequest("This fuel is already exists");
            FuelTypes fuelType = new FuelTypes(new FuelTypeDTO(fuelTypeID: 999, fuelTypeName: FuelTypeName), FuelTypes.enMode.AddMew);

            if(await fuelType.Save())
            {
                return CreatedAtRoute("GetFuelByID", new { FuelTypeID = fuelType.FuelTypeID }, fuelType.FuelTypeDto);
            }
            return StatusCode(500, "Servr error");
               
        }



    }
}
