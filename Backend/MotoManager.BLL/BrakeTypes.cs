using MotoManager.DAL;
using MotoManager.DAL.DTOs.BrakeTypesdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class BrakeTypes
    {

        public int BrakeTypeID { get; set; }
        public string BrakeTypeName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public BrakeTypesDTO BrakeTypeDTO
        {
            get
            {
                return new BrakeTypesDTO(this.BrakeTypeID, this.BrakeTypeName);
            }
        }

        public BrakeTypes(BrakeTypesDTO brakeTypeDto, enMode enMode = enMode.AddMew)
        {
            this.BrakeTypeID = brakeTypeDto.BrakeTypeID;
            this.BrakeTypeName = brakeTypeDto.BrakeTypeName;
            this._Mode = enMode;
        }

        private BrakeTypes(BrakeTypesDTO brakeType)
        {
            this.BrakeTypeID = brakeType.BrakeTypeID;
            this.BrakeTypeName = brakeType.BrakeTypeName;
            this._Mode = enMode.UpdateMode;
        }

        public static async Task<BrakeTypes?> Find(int brakeTypeID)
        {
            BrakeTypesDTO brakeType = await BrakeTypesData.GetBrakeTypeByID(brakeTypeID);

            if (brakeType != null)
            {
                return new BrakeTypes(brakeType);
            }

            return null;
        }

        public static async Task<BrakeTypes?> Find(string brakeTypeName)
        {
            BrakeTypesDTO brakeType = await BrakeTypesData.GetBrakeTypeByName(brakeTypeName);

            if (brakeType != null)
            {
                return new BrakeTypes(brakeType);
            }

            return null;
        }

        public static async Task<bool> IsBrakeTypeExistsByID(int brakeTypeID)
            => await BrakeTypesData.IsBrakeTypeExistsByID(brakeTypeID);

        public static async Task<bool> IsBrakeTypeExistsByName(string brakeTypeName)
            => await BrakeTypesData.IsBrakeTypeExistsByName(brakeTypeName);

        private async Task<bool> _Update()
        {
            return await BrakeTypesData.Update(this.BrakeTypeDTO);
        }

        public static async Task<bool> Delete(int brakeTypeID)
            => await BrakeTypesData.Delete(brakeTypeID);

        public static async Task<List<BrakeTypesDTO>> GetAllBrakeTypes()
            => await BrakeTypesData.GetAllBrakeTypes();

        public static async Task<List<string>> GetAllBrakeTypesOnlyNames()
            => await BrakeTypesData.GetAllBrakeTypesOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.BrakeTypeID = await BrakeTypesData.AddNew(this.BrakeTypeName);

            return this.BrakeTypeID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }


    }
}
