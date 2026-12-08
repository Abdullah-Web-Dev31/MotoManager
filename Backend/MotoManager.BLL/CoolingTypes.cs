using MotoManager.DAL;
using MotoManager.DAL.DTOs.CoolingTypesdto;
using MotoManager.DAL.DTOs.FuelTypedto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class CoolingTypes
    {

        public int CoolingTypeID { get; set; }
        public string CoolingTypeName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public CoolingTypesDTO CoolingTypeDto { get { return new CoolingTypesDTO(this.CoolingTypeID, this.CoolingTypeName); } }

        public CoolingTypes(CoolingTypesDTO coolingTypedto, enMode enMode = enMode.AddMew)
        {
            this.CoolingTypeID = coolingTypedto.CoolingTypeID;
            this.CoolingTypeName = coolingTypedto.CoolingTypeName;
            this._Mode = enMode;
        }

        private CoolingTypes(CoolingTypesDTO coolingTypedto)
        {
            this.CoolingTypeID = coolingTypedto.CoolingTypeID;
            this.CoolingTypeName = coolingTypedto.CoolingTypeName;
            this._Mode = enMode.UpdateMode;
        }
        public static async Task<CoolingTypes?> Find(int CoolingTypeID)
        {
            CoolingTypesDTO coolingtype = await CoolingTypesData.GetCoolingTypeByID(CoolingTypeID);

            if (coolingtype != null)
            {
                return new CoolingTypes(coolingtype);
            }
            return null;
        }

        public static async Task<CoolingTypes?> Find(string CoolingTypeName)
        {
            CoolingTypesDTO coolingtype = await CoolingTypesData.GetCoolingTypeByName(CoolingTypeName);

            if (coolingtype != null)
            {
                return new CoolingTypes(coolingtype);
            }
            return null;
        }

        public static async Task<bool> IsCoolingTypeExistsByID(int CoolingTypeID)
       => await CoolingTypesData.IsCoolingTypeExistsByID(CoolingTypeID);

        public static async Task<bool> IsCoolingTypeExistsByName(string CoolingTypeName)
        => await CoolingTypesData.IsCoolingTypeExistsByName(CoolingTypeName);

        private async Task<bool> _Update()
        {
            return await CoolingTypesData.Update(this.CoolingTypeDto);
        }

        public static async Task<bool> Delete(int CoolingTypeID)
        => await CoolingTypesData.Delete(CoolingTypeID);

        public static async Task<List<CoolingTypesDTO>> GetAllCoolingTypes()
        => await CoolingTypesData.GetAllCoolingTypes();

        public static async Task<List<string>> GetAllCoolingTypesOnlyNames()
        => await CoolingTypesData.GetAllCoolingTypesOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.CoolingTypeID = await CoolingTypesData.AddNew(this.CoolingTypeName);

            return this.CoolingTypeID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }

    }
}
