using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.FuelTypedto;
using MotoManager.DAL.DTOs.Models;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModelsController : ControllerBase
    {

        [HttpGet("IsModelByIDExists/{ModelID}", Name = "IsModelByIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsModelByIDExists(int ModelID)
        {
            if (ModelID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");
            if (await Models.IsModelExistsByID(ModelID))
                return (true);
            return NotFound($"Not found the type with {ModelID}");
        }


        [HttpGet("IsModelByNameExists/{ModelName}", Name = "IsModelByNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsFuelByNameExists(string ModelName)
        {
            if (string.IsNullOrWhiteSpace(ModelName))
                return BadRequest("the input shouldnt be empty ");
            if (await Models.IsModelExistsByName(ModelName))
                return (true);
            return NotFound($"Not found the type with {ModelName}");
        }

        [HttpDelete("DeleteModel/{ModelID}", Name = "DeleteModel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeleteModel(int ModelID)
        {
            if (ModelID <= 0) return BadRequest("Input should be greater than zero");
            return Ok(await Models.Delete(ModelID));
        }

        [HttpGet("GetModelByID/{ModelID}", Name = "GetModelByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<ActionResult<ModelsDTO>> GetModelByID(int ModelID)
        {
            if (ModelID <= 0)
                return BadRequest("Bad input typed , the number should be greater than zero");

            var Model = await Models.Find(ModelID);

            if (Model == null)
                return NotFound($"Not found any type of model with {ModelID}");
            return Ok(Model.ModelDTO);

        }

        [HttpGet("GetModelByName/{ModelName}", Name = "GetModelByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<ModelsDTO>> GetModelByName(string ModelName)
        {
            if (string.IsNullOrWhiteSpace(ModelName))
                return BadRequest(" the input shouldnt be empty");

            var Model = await Models.Find(ModelName);

            if (Model == null)
                return NotFound($"Not found any type of Model with {ModelName}");
            return Ok(Model.ModelDTO);

        }

        [HttpGet("GetAllModels", Name = "GetAllModels")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<ModelsDTO>>> GetAllModels()
        {
            var models = await Models.GetAllModels();

            if (models == null || !models.Any())
            {
                return NotFound("Not Found Any type");

            }
            return Ok(models);
        }

        [HttpPut("UpdateModel", Name = "UpdateModel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateModel(ModelsDTO modelsDTO)
        {
            if (modelsDTO == null || modelsDTO.ModelID <= 0 || modelsDTO.ModelName.Trim().Length <= 0)
            {
                return BadRequest("you should follow the requirments ");

            }
            Models? model = await Models.Find(modelsDTO.ModelID);
            if (model == null) return NotFound($"Not found any Model woth {modelsDTO.ModelID}");

            if (modelsDTO.ModelName != model.ModelName && await Models.IsModelExistsByName(modelsDTO.ModelName))
                return BadRequest("This Model of name is already exists");

            model.ModelName = modelsDTO.ModelName;
            if (await model.Save())
                return Ok(true);
            return Ok(false);


        }

        [HttpPost("AddNewModel/{ModelName}", Name = "AddNewModel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ModelsDTO>> AddNewModel(string ModelName)
        {
            if (ModelName.Trim().Length < 3) return BadRequest("the input should not be les than 3 characters");
            if (await Models.IsModelExistsByName(ModelName.Trim()))
                return BadRequest("This Model is already exists");
            Models model = new Models(new ModelsDTO(modelid: 999, modelname: ModelName), Models.enMode.AddMew);

            if (await model.Save())
            {
                return CreatedAtRoute("GetModelByID", new { ModelID = model.ModelID }, model.ModelDTO);
            }
            return StatusCode(500, "Servr error");

        }

    }
}
