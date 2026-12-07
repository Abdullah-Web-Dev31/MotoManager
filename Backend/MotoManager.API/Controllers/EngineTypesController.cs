using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.EngineTypesdto;
using MotoManager.DAL.DTOs.FuelTypedto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EngineTypesController : ControllerBase
    {

        [HttpGet("IsEngineByIDExists/{EngineTypeID}", Name = "IsEngineByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsEngineByIDExists(int EngineTypeID)
        {
            if (EngineTypeID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");
            if (await EngineTypes.IsEngineExistsByID(EngineTypeID))
                return (true);
            return NotFound($"Not found the type with {EngineTypeID}");
        }


        [HttpGet("IsEngineByNameExists/{EngineTypeName}", Name = "IsEngineByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsEngineByNameExists(string EngineTypeName)
        {
            if (string.IsNullOrWhiteSpace(EngineTypeName))
                return BadRequest("the input shouldnt be empty ");
            if (await EngineTypes.IsEngineExistsByName(EngineTypeName))
                return (true);
            return NotFound($"Not found the type with {EngineTypeName}");
        }

        [HttpDelete("DeleteEngine/{EngineTypeID}", Name = "DeleteEngine")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteEngine(int EngineTypeID)
        {
            if (EngineTypeID <= 0) return BadRequest("Input should be greater than zero");
            return Ok(await EngineTypes.Delete(EngineTypeID));
        }

        [HttpGet("GetEngineByID/{EngineTypeID}", Name = "GetEngineByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<ActionResult<EngineDTO>> GetEngineByID(int EngineTypeID)
        {
            if (EngineTypeID<= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");

            var EngineType = await EngineTypes.Find(EngineTypeID);

            if (EngineType == null)
                return NotFound($"Not found any type of Engine with {EngineTypeID}");
            return Ok(EngineType.EngineTypeDTO);

        }

        [HttpGet("GetEngineByName/{EngineTypeName}", Name = "GetEngineByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<EngineDTO>> GetEngineByName(string EngineTypeName)
        {
            if (string.IsNullOrWhiteSpace(EngineTypeName))
                return BadRequest(" the input shouldnt be empty");

            var engineType = await EngineTypes.Find(EngineTypeName);

            if (engineType == null)
                return NotFound($"Not found any type of Engine with {EngineTypeName}");
            return Ok(engineType.EngineTypeDTO);
        }

        [HttpGet("GetAllEngineTypes", Name = "GetAllEngineTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<EngineDTO>>> GetAllEngineTypes()
        {
            var engineTypes = await EngineTypes.GetAllEngineTypes();

            if (engineTypes == null || !engineTypes.Any())
            {
                return NotFound("Not Found Any type");

            }
            return Ok(engineTypes);
        }

        [HttpPut("UpdateEngineType", Name = "UpdateEngineType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateEngineType(EngineDTO engineDto)
        {
            if (engineDto == null || engineDto.EngineTypeID <= 0 || engineDto.EngineTypeName.Trim().Length <= 0)
            {
                return BadRequest("you should follow the requirments ");

            }
            EngineTypes? engineType = await EngineTypes.Find(engineDto.EngineTypeID);
            if (engineType == null) return NotFound($"Not found any engine with {engineType.EngineTypeID}");

            if (engineDto.EngineTypeName != engineType.EngineTypeName && await EngineTypes.IsEngineExistsByName(engineDto.EngineTypeName))
                return BadRequest("This Engine of name is already exists");

            engineType.EngineTypeName = engineDto.EngineTypeName;
            if (await engineType.Save())
                return Ok(true);
            return Ok(false);


        }

        [HttpPost("AddNewEngine/{EngineTypeName}", Name = "AddNewEngine")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EngineDTO>> AddNewEngine(string EngineTypeName)
        {
            if (EngineTypeName.Trim().Length < 3) return BadRequest("the input should not be les than 3 characters");
            if (await EngineTypes.IsEngineExistsByName(EngineTypeName.Trim()))
                return BadRequest("This Engine is already exists");
            EngineTypes Engine = new EngineTypes(new EngineDTO(engineTypeID: 999, engineTypeName: EngineTypeName), EngineTypes.enMode.AddMew);

            if (await Engine.Save())
            {
                return CreatedAtRoute("GetEngineByID", new { EngineTypeID = Engine.EngineTypeID }, Engine.EngineTypeDTO);
            }
            return StatusCode(500, "Servr error");

        }


    }
}
