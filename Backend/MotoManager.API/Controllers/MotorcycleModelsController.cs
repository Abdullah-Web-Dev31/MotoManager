using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelCarddto;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelCreatedto;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelUpdatedto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorcycleModelsController : ControllerBase
    {
        [HttpGet("GetInfoForMainMotoModel/{MotorcycleModelID:int}", Name = "GetInfoForMainMotoModel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetInfoForMainMotoModel(int MotorcycleModelID)
        {
            try
            {
               var  modelInfo = await BLL.MotorcycleModels.GetInfoForMainMotoModel(MotorcycleModelID);
                if (modelInfo == null )
                {
                    return NotFound($"Motorcycle model with ID {MotorcycleModelID} not found.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }

        [HttpGet("GetAllMotoModelForMainCard1", Name = "GetAllMotoModelForMainCard1")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1()
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModel();
                if (modelInfo == null || !modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }



        [HttpPost("AddNewMotorModel", Name = "AddNewMotorModel")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<MotorcycleModelCard1DTO>> AddNewMotorModel(MotorcycleModelsCreatDTO creatDTO)
        {
            if (BLL.MotorcycleModels.IsBadRequest(creatDTO))
            {
                return BadRequest("Invalid motorcycle model data.");
            }

            if(!await FuelTypes.IsFuelTypeExistsByID(creatDTO.FuelTypeID))
            {
                return BadRequest($"FuelType with ID {creatDTO.FuelTypeID} does not exist.");
            }

            if(!await Models.IsModelExistsByID(creatDTO.ModelID))
            {
                return BadRequest($"Model with ID {creatDTO.ModelID} does not exist.");
            }

            if(!await Categories.IsCategoryExistsByID(creatDTO.CategoryID))
            {
                return BadRequest($"Category with ID {creatDTO.CategoryID} does not exist.");
            }

            if(!await EngineTypes.IsEngineExistsByID(creatDTO.EngineTypeID))
            {
                return BadRequest($"EngineType with ID {creatDTO.EngineTypeID} does not exist.");
            }   

            if(!await CoolingTypes.IsCoolingTypeExistsByID(creatDTO.CoolingTypeID))
            {
                return BadRequest($"CoolingType with ID {creatDTO.CoolingTypeID} does not exist.");
            }

            if(!await TransmissionTypes.IsTransmissionTypeExistsByID(creatDTO.TransmissionTypeID))
            {
                return BadRequest($"TransmissionType with ID {creatDTO.TransmissionTypeID} does not exist.");
            }

            if(!await DriveTypes.IsDriveTypeExistsByID(creatDTO.DriveTypeID))
            {
                return BadRequest($"DriveType with ID {creatDTO.DriveTypeID} does not exist.");
            }

            if(!await BrakeTypes.IsBrakeTypeExistsByID(creatDTO.FrontBrakeTypeID))
            {
                return BadRequest($"FrontBrakeType with ID {creatDTO.FrontBrakeTypeID} does not exist.");
            }

            if(!await BrakeTypes.IsBrakeTypeExistsByID(creatDTO.RearBrakeTypeID))
            {
                return BadRequest($"RearBrakeType with ID {creatDTO.RearBrakeTypeID} does not exist.");
            }

            if(!await SuspensionTypes.IsSuspensionTypeExistsByID(creatDTO.FrontSuspensionID))
            {
                return BadRequest($"FrontSuspension with ID {creatDTO.FrontSuspensionID} does not exist.");
            }

            if(!await SuspensionTypes.IsSuspensionTypeExistsByID(creatDTO.RearSuspensionID))
            {
                return BadRequest($"RearSuspension with ID {creatDTO.RearSuspensionID} does not exist.");
            }

            if(!await HeadlightTypes.IsHeadlightTypeExistsByID(creatDTO.HeadLightTypeID))
            {
                return BadRequest($"HeadLightType with ID {creatDTO.HeadLightTypeID} does not exist.");
            }

            if(!await InstrumentDisplayTypes.IsInstrumentDisplayTypeExistsByID(creatDTO.InstrumentDisplayTypeID))
            {
                return BadRequest($"InstrumentDisplayType with ID {creatDTO.InstrumentDisplayTypeID} does not exist.");
            }

            MotorcycleModels motorcycle = new MotorcycleModels(creatDTO, MotorcycleModels.enMode.AddNew);

            if(await motorcycle.Save())
            {
                return CreatedAtAction(nameof(GetInfoForMainMotoModel), new { MotorcycleModelID = motorcycle.MotorcycleModelID }, await motorcycle.MotorCard1);
            }
            else
            {
                return StatusCode(500,"Failed to add the new motorcycle model , Server Error.");
            }



            
        }



        [HttpGet("GetAllMotoModelForMainCard1ByCategoryName/{CategoryName}", Name = "GetAllMotoModelForMainCard1ByCategoryName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1ByCategoryName(string CategoryName)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModelByCategoryName(CategoryName);
                if (modelInfo == null || !modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found with {CategoryName}.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }

        [HttpGet("GetAllMotoModelForMainCard1ByBrand/{Brand}", Name = "GetAllMotoModelForMainCard1ByBrand")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1ByBrand(string Brand)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModelByBrand(Brand);
                if (modelInfo == null || !modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found with {Brand}.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }


        }


        [HttpGet("GetAllMotoModelForMainCard1ByModelName/{ModelName}", Name = "GetAllMotoModelForMainCard1ByModelName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1ByModelName(string ModelName)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModelByModelName(ModelName);
                if (modelInfo == null || !modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found with {ModelName}.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }


        [HttpGet("GetAllMotoModelForMainCard1ByFuelTypeName/{FuelTypeName}", Name = "GetAllMotoModelForMainCard1ByFuelTypeName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllMotoModelForMainCard1ByFuelTypeName(string FuelTypeName)
        {
            try
            {
                var modelInfo = await BLL.MotorcycleModels.GetInfoFor_All_MainMotoModelByFuelTypeName(FuelTypeName);
                if (modelInfo == null||!modelInfo.Any())
                {
                    return NotFound($"Motorcycle model  not found with {FuelTypeName}.");
                }
                return Ok(modelInfo);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return BadRequest($"An error occurred while retrieving the motorcycle model information: {ex.Message}");
            }
        }


        [HttpPut("UpdateMotorcycleModel",Name = "UpdateMotorcycleModel")]
        [ProducesResponseType( StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateMotorcycleModel(MotorcycleModelsModifyDTO modifyDTO)
        {
            if (modifyDTO == null || MotorcycleModels.IsBadRequest(modifyDTO))
                return BadRequest();

            MotorcycleModels? motorcycle = await MotorcycleModels.Find(modifyDTO.MotorcycleModelID);

            if (motorcycle == null)
                return NotFound();

            if (motorcycle.FuelTypeID != modifyDTO.FuelTypeID)
                if (!await FuelTypes.IsFuelTypeExistsByID(modifyDTO.FuelTypeID))
                    return BadRequest("Invalid FuelTypeID.");

            if (motorcycle.ModelID != modifyDTO.ModelID)
                if (!await Models.IsModelExistsByID(modifyDTO.ModelID))
                    return BadRequest("Invalid ModelID.");

            if (motorcycle.CategoryID != modifyDTO.CategoryID)
                if (!await Categories.IsCategoryExistsByID(modifyDTO.CategoryID))
                    return BadRequest("Invalid CategoryID.");

            if (motorcycle.EngineTypeID != modifyDTO.EngineTypeID)
                if (!await EngineTypes.IsEngineExistsByID(modifyDTO.EngineTypeID))
                    return BadRequest("Invalid EngineTypeID.");

            if (motorcycle.CoolingTypeID != modifyDTO.CoolingTypeID)
                if (!await CoolingTypes.IsCoolingTypeExistsByID(modifyDTO.CoolingTypeID))
                    return BadRequest("Invalid CoolingTypeID.");

            if (motorcycle.TransmissionTypeID != modifyDTO.TransmissionTypeID)
                if (!await TransmissionTypes.IsTransmissionTypeExistsByID(modifyDTO.TransmissionTypeID))
                    return BadRequest("Invalid TransmissionTypeID.");

            if (motorcycle.DriveTypeID != modifyDTO.DriveTypeID)
                if (!await DriveTypes.IsDriveTypeExistsByID(modifyDTO.DriveTypeID))
                    return BadRequest("Invalid DriveTypeID.");

            if (motorcycle.FrontBrakeTypeID != modifyDTO.FrontBrakeTypeID)
                if (!await BrakeTypes.IsBrakeTypeExistsByID(modifyDTO.FrontBrakeTypeID))
                    return BadRequest("Invalid FrontBrakeTypeID.");

            if (motorcycle.RearBrakeTypeID != modifyDTO.RearBrakeTypeID)
                if (!await BrakeTypes.IsBrakeTypeExistsByID(modifyDTO.RearBrakeTypeID))
                    return BadRequest("Invalid RearBrakeTypeID.");

            if (motorcycle.FrontSuspensionID != modifyDTO.FrontSuspensionID)
                if (!await SuspensionTypes.IsSuspensionTypeExistsByID(modifyDTO.FrontSuspensionID))
                    return BadRequest("Invalid FrontSuspensionID.");

            if (motorcycle.RearSuspensionID != modifyDTO.RearSuspensionID)
                if (!await SuspensionTypes.IsSuspensionTypeExistsByID(modifyDTO.RearSuspensionID))
                    return BadRequest("Invalid RearSuspensionID.");

            if (motorcycle.HeadlightTypeID != modifyDTO.HeadLightTypeID)
                if (!await HeadlightTypes.IsHeadlightTypeExistsByID(modifyDTO.HeadLightTypeID))
                    return BadRequest("Invalid HeadLightTypeID.");

            if (motorcycle.InstrumentDisplayTypeID != modifyDTO.InstrumentDisplayTypeID)
                if (!await InstrumentDisplayTypes.IsInstrumentDisplayTypeExistsByID(modifyDTO.InstrumentDisplayTypeID))
                    return BadRequest("Invalid InstrumentDisplayTypeID.");

            motorcycle.SetProperties(modifyDTO);

            if (await motorcycle.Save())
                return Ok(true);

            return Ok(false);
        }

    }
}
