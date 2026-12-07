using MotoManager.DAL;
using MotoManager.DAL.DTOs.EngineTypesdto;
using MotoManager.DAL.DTOs.FuelTypedto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class EngineTypes
    {

        public int EngineTypeID { get; set; }
        public string EngineTypeName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public EngineDTO EngineTypeDTO { get { return new EngineDTO(this.EngineTypeID, this.EngineTypeName); } }

        public EngineTypes(EngineDTO Engine, enMode enMode = enMode.AddMew)
        {
            this.EngineTypeID = Engine.EngineTypeID;
            this.EngineTypeName = Engine.EngineTypeName;
            this._Mode = enMode;
        }

        private EngineTypes(EngineDTO Engine)
        {
            this.EngineTypeID = Engine.EngineTypeID;
            this.EngineTypeName = Engine.EngineTypeName;
            this._Mode = enMode.UpdateMode;
        }
        public static async Task<EngineTypes?> Find(int EngineTypeID)
        {
            EngineDTO engine = await EngineTypesData.GetEngineByID(EngineTypeID);

            if (engine != null)
            {
                return new EngineTypes(engine);
            }
            return null;
        }

        public static async Task<EngineTypes?> Find(string EngineTypeName)
        {
            EngineDTO engine = await EngineTypesData.GetEngineByName(EngineTypeName);

            if (engine != null)
            {
                return new EngineTypes(engine);
            }
            return null;
        }

        public static async Task<bool> IsEngineExistsByID(int engineTypeID)
       => await EngineTypesData.IsEngineExistsByID(engineTypeID);

        public static async Task<bool> IsFuelTypeExistsByName(string engineTypeName)
        => await EngineTypesData.IsEngineExistsByName(engineTypeName);

        private async Task<bool> _Update()
        {
            return await EngineTypesData.Update(this.EngineTypeDTO);
        }

        public static async Task<bool> Delete(int EngineID)
        => await EngineTypesData.Delete(EngineID);

        public static async Task<List<EngineDTO>> GetAllEngineTypes()
        => await EngineTypesData.GetAllEngines();

        public static async Task<List<string>> GetAllFuelTypesOnlyNames()
        => await EngineTypesData.GetAllEngineTypesOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.EngineTypeID = await EngineTypesData.AddNew(this.EngineTypeName);

            return this.EngineTypeID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }
    }
}
