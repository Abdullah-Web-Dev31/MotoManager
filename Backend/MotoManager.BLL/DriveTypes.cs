using MotoManager.DAL;
using MotoManager.DAL.DTOs.DriveTypesdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class DriveTypes
    {


        public int DriveTypeID { get; set; }
        public string DriveTypeName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public DriveTypesDTO DriveTypeDTO
        {
            get
            {
                return new DriveTypesDTO(this.DriveTypeID, this.DriveTypeName);
            }
        }

        public DriveTypes(DriveTypesDTO driveTypeDto, enMode enMode = enMode.AddMew)
        {
            this.DriveTypeID = driveTypeDto.DriveTypeID;
            this.DriveTypeName = driveTypeDto.DriveTypeName;
            this._Mode = enMode;
        }

        private DriveTypes(DriveTypesDTO driveType)
        {
            this.DriveTypeID = driveType.DriveTypeID;
            this.DriveTypeName = driveType.DriveTypeName;
            this._Mode = enMode.UpdateMode;
        }

        public static async Task<DriveTypes?> Find(int driveTypeID)
        {
            DriveTypesDTO driveType = await DriveTypesData.GetDriveTypeByID(driveTypeID);

            if (driveType != null)
            {
                return new DriveTypes(driveType);
            }

            return null;
        }

        public static async Task<DriveTypes?> Find(string driveTypeName)
        {
            DriveTypesDTO driveType = await DriveTypesData.GetDriveTypeByName(driveTypeName);

            if (driveType != null)
            {
                return new DriveTypes(driveType);
            }

            return null;
        }

        public static async Task<bool> IsDriveTypeExistsByID(int driveTypeID)
            => await DriveTypesData.IsDriveTypeExistsByID(driveTypeID);

        public static async Task<bool> IsDriveTypeExistsByName(string driveTypeName)
            => await DriveTypesData.IsDriveTypeExistsByName(driveTypeName);

        private async Task<bool> _Update()
        {
            return await DriveTypesData.Update(this.DriveTypeDTO);
        }

        public static async Task<bool> Delete(int driveTypeID)
            => await DriveTypesData.Delete(driveTypeID);

        public static async Task<List<DriveTypesDTO>> GetAllDriveTypes()
            => await DriveTypesData.GetAllDriveTypes();

        public static async Task<List<string>> GetAllDriveTypesOnlyNames()
            => await DriveTypesData.GetAllDriveTypesOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.DriveTypeID = await DriveTypesData.AddNew(this.DriveTypeName);

            return this.DriveTypeID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }



    }
}
