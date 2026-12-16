using MotoManager.DAL;
using MotoManager.DAL.DTOs.MotorcycleItemsCreatdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class MotorcycleItems
    {
        public enum enMode { AddNew, UpdateMode };

        public enum enCondition
        {
            New = 1,
            Used = 2
        };

        public enMode _Mode = enMode.UpdateMode;

        public int MotorcycleItemID { get; set; }
        public int MotorcycleModelID { get; set; }
        public string VIN { get; set; }
        public string EngineNumber { get; set; }
        public string Color { get; set; }
        public int Mileage { get; set; }
        public decimal SellingPrice { get; set; }
        public enCondition Condition { get; set; }

        public string ConditionName
        {
            get
            {
                return Condition.ToString();
            }
        }
        public int? StatusID { get; set; }


        public MotorcycleItemsCreatDTO MotorcycleItemDto
        {
            get
            {
                return new MotorcycleItemsCreatDTO(
                    this.MotorcycleModelID,
                    this.VIN,
                    this.EngineNumber,
                    this.Color,
                    this.Mileage,
                    this.SellingPrice,
                    (byte)this.Condition,
                    this.StatusID
                );
            }
        }

        public MotorcycleItemsModifyDTO MotorcycleItemModifyDto
        {
            get
            {
                return new MotorcycleItemsModifyDTO(
                    this.MotorcycleItemID,
                    this.MotorcycleModelID,
                    this.VIN,
                    this.EngineNumber,
                    this.Color,
                    this.Mileage,
                    this.SellingPrice,
                    (byte)this.Condition,
                    this.StatusID
                );
            }
        }

        public MotorcycleItems(MotorcycleItemsCreatDTO motorcycleItem,enMode mode = enMode.AddNew)
        {
            MotorcycleModelID = motorcycleItem.MotorcycleModelID;
            VIN = motorcycleItem.VIN;
            EngineNumber = motorcycleItem.EngineNumber;
            Color = motorcycleItem.Color;
            Mileage = motorcycleItem.Mileage;
            SellingPrice = motorcycleItem.SellingPrice;
            Condition = (enCondition)motorcycleItem.Condition;
            StatusID = motorcycleItem.StatusID;

            _Mode = mode;
        }


       private MotorcycleItems(MotorcycleItemsModifyDTO motorcycleItem)
        {
            MotorcycleItemID = motorcycleItem.MotorcycleItemID;
            MotorcycleModelID = motorcycleItem.MotorcycleModelID;
            VIN = motorcycleItem.VIN;
            EngineNumber = motorcycleItem.EngineNumber;
            Color = motorcycleItem.Color;
            Mileage = motorcycleItem.Mileage;
            SellingPrice = motorcycleItem.SellingPrice;
            Condition = (enCondition)motorcycleItem.Condition;
            StatusID = motorcycleItem.StatusID;

            _Mode = enMode.UpdateMode;
        }


        public static async Task<MotorcycleItems?> Find(int MotorcycleItemID)
        {
            MotorcycleItemsModifyDTO? DTO =
                await MotorcycleItemsData.GetByItemID_ForModify(MotorcycleItemID);

            if (DTO == null)
                return null;

            return new MotorcycleItems(DTO);
        }


        private async Task<bool> _AddNew()
        {
            this.MotorcycleItemID = await MotorcycleItemsData.AddNew(MotorcycleItemDto);

            return MotorcycleItemID != -1;
        }

        private async Task<bool> _Update()
        {
            return await MotorcycleItemsData.Update(MotorcycleItemModifyDto);
        }

        public static async Task<bool> DeleteByItemID(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.DeleteByItemID(MotorcycleItemID);
        }

        public static async Task<bool> IsVINExists(string VIN)
        {
            return await MotorcycleItemsData.IsMotoModelExistsByVIN(VIN);
        }

        public static async Task<bool> IsEngineNumberExists(string EngineNumber)
        {
            return await MotorcycleItemsData.IsMotoModelExistsByEngineNumber(EngineNumber);
        }

        public static async Task<bool> IsItemIDExists(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.IsMotoModelExistsByItemID(MotorcycleItemID);
        }

        public static async Task<bool> IsModelIDExists(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.IsMotoModelExistsByModelID(MotorcycleModelID);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetAllByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDWithoutConditionAndStatus(MotorcycleModelID);
        }


        public static async Task<int> GetTotalCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetTotalCountByModelID(MotorcycleModelID);
        }

        public static async Task<MotorcycleItemsInfoDTO?> GetItemShowCardByID(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.GetByItemID(MotorcycleItemID);
        }

        public static async Task<bool> SetMotorToNew(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.SetConditionByItemID(
                MotorcycleItemID, (byte)enCondition.New);
        }

        public static async Task<bool> SetMotorToUsed(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.SetConditionByItemID(
                MotorcycleItemID, (byte)enCondition.Used);
        }


        public static async Task<bool> SetMotoToAvailable(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.SetStatusByItemID(
                MotorcycleItemID, (int)Statuses.enStatus.Available);
        }

        public static async Task<bool> SetMotoToReserved(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.SetStatusByItemID(
                MotorcycleItemID, (int)Statuses.enStatus.Reserved);
        }

        public static async Task<bool> SetMotoToRented(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.SetStatusByItemID(
                MotorcycleItemID, (int)Statuses.enStatus.Rented);
        }

        public static async Task<bool> SetMotoToUnderMaintenance(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.SetStatusByItemID(
                MotorcycleItemID, (int)Statuses.enStatus.UnderMaintenance);
        }

        public static async Task<bool> SetMotoToSold(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.SetStatusByItemID(
                MotorcycleItemID, (int)Statuses.enStatus.Sold);
        }

        public static async Task<bool> SetMotoToInactive(int MotorcycleItemID)
        {
            return await MotorcycleItemsData.SetStatusByItemID(
                MotorcycleItemID, (int)Statuses.enStatus.Inactive);
        }

        // New

        public static async Task<int> GetNewAvailableCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Available);
        }

        public static async Task<int> GetNewReservedCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Reserved);
        }

        public static async Task<int> GetNewRentedCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Rented);
        }

        public static async Task<int> GetNewUnderMaintenanceCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.UnderMaintenance);
        }

        public static async Task<int> GetNewSoldCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Sold);
        }

        public static async Task<int> GetNewInactiveCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Inactive);
        }


        // Used

        public static async Task<int> GetUsedAvailableCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Available);
        }

        public static async Task<int> GetUsedReservedCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Reserved);
        }

        public static async Task<int> GetUsedRentedCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Rented);
        }

        public static async Task<int> GetUsedUnderMaintenanceCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.UnderMaintenance);
        }

        public static async Task<int> GetUsedSoldCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Sold);
        }

        public static async Task<int> GetUsedInactiveCountByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetCountByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Inactive);
        }

        //All New For getting data

        public static async Task<List<MotorcycleItemsInfoDTO>> GetNewAvailableItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Available);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetNewReservedItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Reserved);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetNewRentedItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Rented);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetNewUnderMaintenanceItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.UnderMaintenance);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetNewSoldItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Sold);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetNewInactiveItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.New, (int)Statuses.enStatus.Inactive);
        }


        //All Used For getting data


        public static async Task<List<MotorcycleItemsInfoDTO>> GetUsedAvailableItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Available);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetUsedReservedItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Reserved);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetUsedRentedItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Rented);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetUsedUnderMaintenanceItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.UnderMaintenance);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetUsedSoldItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Sold);
        }

        public static async Task<List<MotorcycleItemsInfoDTO>> GetUsedInactiveItemsByModelID(int MotorcycleModelID)
        {
            return await MotorcycleItemsData.GetAllItemsByModelIDBy(
                MotorcycleModelID, (byte)enCondition.Used, (int)Statuses.enStatus.Inactive);
        }

        public async Task<bool> Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    return await _AddNew();

                case enMode.UpdateMode:
                    return await _Update();

                default:
                    return false;
            }
        }

    }
}
