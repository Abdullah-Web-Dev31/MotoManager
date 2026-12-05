using MotoManager.DAL;
using MotoManager.DAL.DTOs.FuelTypedto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class FuelTypes
    {
        public int FuelTypeID { get; set; }
        public string FuelTypeName { get; set; }

       public enum enMode { AddMew , UpdateMode};

        public enMode _Mode = enMode.UpdateMode;

        public FuelTypeDTO FuelTypeDto { get { return new FuelTypeDTO(this.FuelTypeID, this.FuelTypeName); } } 

        public FuelTypes( FuelTypeDTO fuelTypeDTO , enMode enMode = enMode.AddMew )
        {
            this.FuelTypeID = fuelTypeDTO.FuelTypeID;
            this.FuelTypeName = fuelTypeDTO.FuelTypeName;
            this._Mode = enMode;
        }

        private  FuelTypes(FuelTypeDTO fuelTypeDTO)
        {
            this.FuelTypeID= fuelTypeDTO.FuelTypeID;
            this.FuelTypeName= fuelTypeDTO.FuelTypeName;
            this._Mode = enMode.UpdateMode;
        }
        public static async Task<FuelTypes?> Find(int fueltypeID)
        {
            FuelTypeDTO fuelType = await FuelTypesData.GetFuelTypeByID(fueltypeID);

            if (fuelType != null)
            {
                return new  FuelTypes(fuelType);
            }
            return null;
        }

        public static async Task<FuelTypes?> Find(string fueltypeName)
        {
            FuelTypeDTO fuelType = await FuelTypesData.GetFuelTypeByName(fueltypeName);

            if (fuelType != null)
            {
                return new FuelTypes(fuelType);
            }
            return null;
        }

        public static async Task<bool> IsFuelTypeExistsByID(int fueltypeID)
       => await FuelTypesData.IsFuelTypeExistsByID(fueltypeID);

        public static async Task<bool> IsFuelTypeExistsByName(string fueltypeName)
        => await FuelTypesData.IsFuelTypeExistsByName(fueltypeName);

        private  async Task<bool> _Update()
        {
            return await FuelTypesData.Update(this.FuelTypeDto);
        }

        public static async Task<bool> Delete(int FueltypeID)
        => await FuelTypesData.Delete(FueltypeID);

        public static async Task<List<FuelTypeDTO>> GetAllFuelTypes()
        => await FuelTypesData.GetAllFuelTypes();

        public static async Task<List<string>> GetAllFuelTypesOnlyNames()
        => await FuelTypesData.GetAllFuelTypesOnlyNames();

        private  async Task<bool> _AddNew()
        {
            this.FuelTypeID = await FuelTypesData.AddNew(this.FuelTypeName);

          return this.FuelTypeID != -1 ;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew():await _Update());
        }

    }
}
