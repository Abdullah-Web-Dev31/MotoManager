using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoManager.BLL;
using MotoManager.DAL.DTOs.MotorcycleItemsCreatdto;

namespace MotoManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorcycleItemsController : ControllerBase
    {
        [HttpGet("IsVINExists/{VIN}", Name = "IsVINExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsVINExists(string VIN)
        {
            if (string.IsNullOrWhiteSpace(VIN))
                return BadRequest("The input shouldn't be empty.");

            if (await MotorcycleItems.IsVINExists(VIN))
                return true;

            return NotFound($"Not found the VIN: {VIN}");
        }


        [HttpGet("IsEngineNumberExists/{EngineNumber}", Name = "IsEngineNumberExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsEngineNumberExists(string EngineNumber)
        {
            if (string.IsNullOrWhiteSpace(EngineNumber))
                return BadRequest("The input shouldn't be empty.");

            if (await MotorcycleItems.IsEngineNumberExists(EngineNumber))
                return true;

            return NotFound($"Not found the Engine Number: {EngineNumber}");
        }


        [HttpGet("IsItemIDExists/{MotorcycleItemID}", Name = "IsItemIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsItemIDExists(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            if (await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return true;

            return NotFound($"Not found the Item with ID: {MotorcycleItemID}");
        }


        [HttpGet("IsModelIDExists/{MotorcycleModelID}", Name = "IsModelIDExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> IsModelIDExists(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            if (await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return true;

            return NotFound($"Not found the Model with ID: {MotorcycleModelID}");
        }

        [HttpGet("GetItemShowCardByID/{MotorcycleItemID}", Name = "GetItemShowCardByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MotorcycleItemsInfoDTO>> GetItemShowCardByID(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero");

            MotorcycleItemsInfoDTO? Item =
                await MotorcycleItems.GetItemShowCardByID(MotorcycleItemID);

            if (Item == null)
                return NotFound($"Not found the Item with ID: {MotorcycleItemID}");

            return Ok(Item);
        }

        [HttpPost("AddNewMotorcycleItem", Name = "AddNewMotorcycleItem")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<MotorcycleItemsInfoDTO>> AddNewMotorcycleItem(
    MotorcycleItemsCreatDTO DTO)
        {
            if (string.IsNullOrWhiteSpace(DTO.VIN) || DTO.VIN.Trim().Length < 8)
                return BadRequest("VIN should not be less than 8 characters.");

            if (string.IsNullOrWhiteSpace(DTO.EngineNumber) || DTO.EngineNumber.Trim().Length < 8)
                return BadRequest("Engine Number should not be less than 8 characters.");

            if (DTO.SellingPrice < 5000)
                return BadRequest("Selling Price should not be less than 5000.");

            if (await MotorcycleItems.IsVINExists(DTO.VIN))
                return BadRequest("This VIN already exists.");

            if (await MotorcycleItems.IsEngineNumberExists(DTO.EngineNumber))
                return BadRequest("This Engine Number already exists.");

            MotorcycleItems MotorcycleItem = new MotorcycleItems(DTO);
            

            if (await MotorcycleItem.Save())
            {
                return CreatedAtRoute("GetItemShowCardByID",
                    new { MotorcycleItemID = MotorcycleItem.MotorcycleItemID },
                    await MotorcycleItems.GetItemShowCardByID(MotorcycleItem.MotorcycleItemID));
            }

            return StatusCode(500, "Server error");
        }


        [HttpPut("UpdateMotorcycleItem", Name = "UpdateMotorcycleItem")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateMotorcycleItem(MotorcycleItemsModifyDTO motorcycleItemsDTO)
        {
            if (motorcycleItemsDTO == null || motorcycleItemsDTO.MotorcycleItemID <= 0)
                return BadRequest("You should follow the requirements.");

            MotorcycleItems? MotorcycleItem = await MotorcycleItems.Find(motorcycleItemsDTO.MotorcycleItemID);

            if (MotorcycleItem == null)
                return NotFound($"Not found any item with ID {motorcycleItemsDTO.MotorcycleItemID}");

            if (string.IsNullOrWhiteSpace(motorcycleItemsDTO.VIN) || motorcycleItemsDTO.VIN.Trim().Length < 8)
                return BadRequest("VIN should not be less than 8 characters.");

            if (string.IsNullOrWhiteSpace(motorcycleItemsDTO.EngineNumber) || motorcycleItemsDTO.EngineNumber.Trim().Length < 8)
                return BadRequest("Engine Number should not be less than 8 characters.");

            if (motorcycleItemsDTO.SellingPrice < 5000)
                return BadRequest("Selling Price should not be less than 5000.");

            if (motorcycleItemsDTO.VIN != MotorcycleItem.VIN &&
                await MotorcycleItems.IsVINExists(motorcycleItemsDTO.VIN))
                return BadRequest("This VIN already exists.");

            if (motorcycleItemsDTO.EngineNumber != MotorcycleItem.EngineNumber &&
                await MotorcycleItems.IsEngineNumberExists(motorcycleItemsDTO.EngineNumber))
                return BadRequest("This Engine Number already exists.");

          //  MotorcycleItem.MotorcycleModelID = motorcycleItemsDTO.MotorcycleModelID;
            MotorcycleItem.VIN = motorcycleItemsDTO.VIN;
            MotorcycleItem.EngineNumber = motorcycleItemsDTO.EngineNumber;
            MotorcycleItem.Color = motorcycleItemsDTO.Color;
            MotorcycleItem.Mileage = motorcycleItemsDTO.Mileage;
            MotorcycleItem.SellingPrice = motorcycleItemsDTO.SellingPrice;
            MotorcycleItem.Condition = (MotorcycleItems.enCondition)motorcycleItemsDTO.Condition;
            MotorcycleItem.StatusID = motorcycleItemsDTO.StatusID;

            if (await MotorcycleItem.Save())
                return Ok(true);

            return Ok(false);
        }

        [HttpDelete("DeleteMotorcycleItem/{MotorcycleItemID}", Name = "DeleteMotorcycleItem")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> DeleteMotorcycleItem(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound($"Not found any item with ID {MotorcycleItemID}");

            if (await MotorcycleItems.DeleteByItemID(MotorcycleItemID))
                return Ok(true);

            return Ok(false);
        }

        [HttpPut("SetMotoToNew/{MotorcycleItemID}", Name = "SetMotoToNew")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> SetMotoToNew(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound($"Not found any item with ID {MotorcycleItemID}");

            if (await MotorcycleItems.SetMotorToNew(MotorcycleItemID))
                return Ok(true);

            return Ok(false);
        }


        [HttpPut("SetMotoToUsed/{MotorcycleItemID}", Name = "SetMotoToUsed")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> SetMotoToUsed(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound($"Not found any item with ID {MotorcycleItemID}");

            if (await MotorcycleItems.SetMotorToUsed(MotorcycleItemID))
                return Ok(true);

            return Ok(false);
        }

        [HttpGet("GetAllByModelIDWithoutConditionAndStatus/{MotorcycleModelID}", Name = "GetAllByModelIDWithoutConditionAndStatus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetAllByModelIDWithoutConditionAndStatus(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetAllByModelID(MotorcycleModelID));
        }

        [HttpGet("GetTotalCountByModelID/{MotorcycleModelID}", Name = "GetTotalCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetTotalCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetTotalCountByModelID(MotorcycleModelID));
        }


        [HttpPut("SetMotoToAvailable/{MotorcycleItemID}", Name = "SetMotoToAvailable")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> SetMotoToAvailable(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound($"Not found any item with ID {MotorcycleItemID}");

            if (await MotorcycleItems.SetMotoToAvailable(MotorcycleItemID))
                return Ok(true);

            return Ok(false);
        }


        [HttpPut("SetMotoToReserved/{MotorcycleItemID}", Name = "SetMotoToReserved")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> SetMotoToReserved(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound($"Not found any item with ID {MotorcycleItemID}");

            if (await MotorcycleItems.SetMotoToReserved(MotorcycleItemID))
                return Ok(true);

            return Ok(false);
        }


        [HttpPut("SetMotoToRented/{MotorcycleItemID}", Name = "SetMotoToRented")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> SetMotoToRented(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound($"Not found any item with ID {MotorcycleItemID}");

            if (await MotorcycleItems.SetMotoToRented(MotorcycleItemID))
                return Ok(true);

            return Ok(false);
        }


        [HttpPut("SetMotoToUnderMaintenance/{MotorcycleItemID}", Name = "SetMotoToUnderMaintenance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> SetMotoToUnderMaintenance(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound($"Not found any item with ID {MotorcycleItemID}");

            if (await MotorcycleItems.SetMotoToUnderMaintenance(MotorcycleItemID))
                return Ok(true);

            return Ok(false);
        }


        [HttpPut("SetMotoToSold/{MotorcycleItemID}", Name = "SetMotoToSold")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> SetMotoToSold(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound($"Not found any item with ID {MotorcycleItemID}");

            if (await MotorcycleItems.SetMotoToSold(MotorcycleItemID))
                return Ok(true);

            return Ok(false);
        }


        [HttpPut("SetMotoToInactive/{MotorcycleItemID}", Name = "SetMotoToInactive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<bool>> SetMotoToInactive(int MotorcycleItemID)
        {
            if (MotorcycleItemID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsItemIDExists(MotorcycleItemID))
                return NotFound($"Not found any item with ID {MotorcycleItemID}");

            if (await MotorcycleItems.SetMotoToInactive(MotorcycleItemID))
                return Ok(true);

            return Ok(false);
        }

        [HttpGet("GetNewAvailableCountByModelID/{MotorcycleModelID}", Name = "GetNewAvailableCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetNewAvailableCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewAvailableCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewReservedCountByModelID/{MotorcycleModelID}", Name = "GetNewReservedCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetNewReservedCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewReservedCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewRentedCountByModelID/{MotorcycleModelID}", Name = "GetNewRentedCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetNewRentedCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewRentedCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewUnderMaintenanceCountByModelID/{MotorcycleModelID}", Name = "GetNewUnderMaintenanceCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetNewUnderMaintenanceCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewUnderMaintenanceCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewSoldCountByModelID/{MotorcycleModelID}", Name = "GetNewSoldCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetNewSoldCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewSoldCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewInactiveCountByModelID/{MotorcycleModelID}", Name = "GetNewInactiveCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetNewInactiveCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewInactiveCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedAvailableCountByModelID/{MotorcycleModelID}", Name = "GetUsedAvailableCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetUsedAvailableCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedAvailableCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedReservedCountByModelID/{MotorcycleModelID}", Name = "GetUsedReservedCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetUsedReservedCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedReservedCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedRentedCountByModelID/{MotorcycleModelID}", Name = "GetUsedRentedCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetUsedRentedCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedRentedCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedUnderMaintenanceCountByModelID/{MotorcycleModelID}", Name = "GetUsedUnderMaintenanceCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetUsedUnderMaintenanceCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedUnderMaintenanceCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedSoldCountByModelID/{MotorcycleModelID}", Name = "GetUsedSoldCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetUsedSoldCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedSoldCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedInactiveCountByModelID/{MotorcycleModelID}", Name = "GetUsedInactiveCountByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<int>> GetUsedInactiveCountByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedInactiveCountByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewAvailableItemsByModelID/{MotorcycleModelID}", Name = "GetNewAvailableItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetNewAvailableItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewAvailableItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewReservedItemsByModelID/{MotorcycleModelID}", Name = "GetNewReservedItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetNewReservedItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewReservedItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewRentedItemsByModelID/{MotorcycleModelID}", Name = "GetNewRentedItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetNewRentedItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewRentedItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewUnderMaintenanceItemsByModelID/{MotorcycleModelID}", Name = "GetNewUnderMaintenanceItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetNewUnderMaintenanceItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewUnderMaintenanceItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewSoldItemsByModelID/{MotorcycleModelID}", Name = "GetNewSoldItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetNewSoldItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewSoldItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetNewInactiveItemsByModelID/{MotorcycleModelID}", Name = "GetNewInactiveItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetNewInactiveItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any items for Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetNewInactiveItemsByModelID(MotorcycleModelID));
        }

        [HttpGet("GetUsedAvailableItemsByModelID/{MotorcycleModelID}", Name = "GetUsedAvailableItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetUsedAvailableItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any item with Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedAvailableItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedReservedItemsByModelID/{MotorcycleModelID}", Name = "GetUsedReservedItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetUsedReservedItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any item with Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedReservedItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedRentedItemsByModelID/{MotorcycleModelID}", Name = "GetUsedRentedItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetUsedRentedItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any item with Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedRentedItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedUnderMaintenanceItemsByModelID/{MotorcycleModelID}", Name = "GetUsedUnderMaintenanceItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetUsedUnderMaintenanceItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any item with Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedUnderMaintenanceItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedSoldItemsByModelID/{MotorcycleModelID}", Name = "GetUsedSoldItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetUsedSoldItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any item with Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedSoldItemsByModelID(MotorcycleModelID));
        }


        [HttpGet("GetUsedInactiveItemsByModelID/{MotorcycleModelID}", Name = "GetUsedInactiveItemsByModelID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<MotorcycleItemsInfoDTO>>> GetUsedInactiveItemsByModelID(int MotorcycleModelID)
        {
            if (MotorcycleModelID <= 0)
                return BadRequest("Bad input typed, the number should be greater than zero.");

            if (!await MotorcycleItems.IsModelIDExists(MotorcycleModelID))
                return NotFound($"Not found any item with Model ID {MotorcycleModelID}");

            return Ok(await MotorcycleItems.GetUsedInactiveItemsByModelID(MotorcycleModelID));
        }

    }
}
