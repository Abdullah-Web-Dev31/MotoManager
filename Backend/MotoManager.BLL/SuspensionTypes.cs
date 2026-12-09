using MotoManager.DAL;
using MotoManager.DAL.DTOs.SuspensionTypesdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class SuspensionTypes
    {

        public int SuspensionTypeID { get; set; }
        public string SuspensionTypeName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public SuspensionTypesDTO SuspensionTypeDTO
        {
            get
            {
                return new SuspensionTypesDTO(this.SuspensionTypeID, this.SuspensionTypeName);
            }
        }

        public SuspensionTypes(SuspensionTypesDTO suspensionTypeDto, enMode enMode = enMode.AddMew)
        {
            this.SuspensionTypeID = suspensionTypeDto.SuspensionTypeID;
            this.SuspensionTypeName = suspensionTypeDto.SuspensionTypeName;
            this._Mode = enMode;
        }

        private SuspensionTypes(SuspensionTypesDTO suspensionType)
        {
            this.SuspensionTypeID = suspensionType.SuspensionTypeID;
            this.SuspensionTypeName = suspensionType.SuspensionTypeName;
            this._Mode = enMode.UpdateMode;
        }

        public static async Task<SuspensionTypes?> Find(int suspensionTypeID)
        {
            SuspensionTypesDTO suspensionType = await SuspensionTypesData.GetSuspensionTypeByID(suspensionTypeID);

            if (suspensionType != null)
            {
                return new SuspensionTypes(suspensionType);
            }

            return null;
        }

        public static async Task<SuspensionTypes?> Find(string suspensionTypeName)
        {
            SuspensionTypesDTO suspensionType = await SuspensionTypesData.GetSuspensionTypeByName(suspensionTypeName);

            if (suspensionType != null)
            {
                return new SuspensionTypes(suspensionType);
            }

            return null;
        }

        public static async Task<bool> IsSuspensionTypeExistsByID(int suspensionTypeID)
            => await SuspensionTypesData.IsSuspensionTypeExistsByID(suspensionTypeID);

        public static async Task<bool> IsSuspensionTypeExistsByName(string suspensionTypeName)
            => await SuspensionTypesData.IsSuspensionTypeExistsByName(suspensionTypeName);

        private async Task<bool> _Update()
        {
            return await SuspensionTypesData.Update(this.SuspensionTypeDTO);
        }

        public static async Task<bool> Delete(int suspensionTypeID)
            => await SuspensionTypesData.Delete(suspensionTypeID);

        public static async Task<List<SuspensionTypesDTO>> GetAllSuspensionTypes()
            => await SuspensionTypesData.GetAllSuspensionTypes();

        public static async Task<List<string>> GetAllSuspensionTypesOnlyNames()
            => await SuspensionTypesData.GetAllSuspensionTypesOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.SuspensionTypeID = await SuspensionTypesData.AddNew(this.SuspensionTypeName);

            return this.SuspensionTypeID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }

    }
}
