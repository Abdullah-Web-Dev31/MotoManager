using MotoManager.DAL;
using MotoManager.DAL.DTOs.InstrumentDisplayTypesdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class InstrumentDisplayTypes
    {

        public int InstrumentDisplayTypeID { get; set; }
        public string InstrumentDisplayTypeName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public InstrumentDisplayTypesDTO InstrumentDisplayTypeDTO
        {
            get
            {
                return new InstrumentDisplayTypesDTO(this.InstrumentDisplayTypeID, this.InstrumentDisplayTypeName);
            }
        }

        public InstrumentDisplayTypes(InstrumentDisplayTypesDTO instrumentDisplayTypeDto, enMode enMode = enMode.AddMew)
        {
            this.InstrumentDisplayTypeID = instrumentDisplayTypeDto.InstrumentDisplayTypeID;
            this.InstrumentDisplayTypeName = instrumentDisplayTypeDto.InstrumentDisplayTypeName;
            this._Mode = enMode;
        }

        private InstrumentDisplayTypes(InstrumentDisplayTypesDTO instrumentDisplayType)
        {
            this.InstrumentDisplayTypeID = instrumentDisplayType.InstrumentDisplayTypeID;
            this.InstrumentDisplayTypeName = instrumentDisplayType.InstrumentDisplayTypeName;
            this._Mode = enMode.UpdateMode;
        }

        public static async Task<InstrumentDisplayTypes?> Find(int instrumentDisplayTypeID)
        {
            InstrumentDisplayTypesDTO instrumentDisplayType = await InstrumentDisplayTypesData.GetInstrumentDisplayTypeByID(instrumentDisplayTypeID);

            if (instrumentDisplayType != null)
            {
                return new InstrumentDisplayTypes(instrumentDisplayType);
            }

            return null;
        }

        public static async Task<InstrumentDisplayTypes?> Find(string instrumentDisplayTypeName)
        {
            InstrumentDisplayTypesDTO instrumentDisplayType = await InstrumentDisplayTypesData.GetInstrumentDisplayTypeByName(instrumentDisplayTypeName);

            if (instrumentDisplayType != null)
            {
                return new InstrumentDisplayTypes(instrumentDisplayType);
            }

            return null;
        }

        public static async Task<bool> IsInstrumentDisplayTypeExistsByID(int instrumentDisplayTypeID)
            => await InstrumentDisplayTypesData.IsInstrumentDisplayTypeExistsByID(instrumentDisplayTypeID);

        public static async Task<bool> IsInstrumentDisplayTypeExistsByName(string instrumentDisplayTypeName)
            => await InstrumentDisplayTypesData.IsInstrumentDisplayTypeExistsByName(instrumentDisplayTypeName);

        private async Task<bool> _Update()
        {
            return await InstrumentDisplayTypesData.Update(this.InstrumentDisplayTypeDTO);
        }

        public static async Task<bool> Delete(int instrumentDisplayTypeID)
            => await InstrumentDisplayTypesData.Delete(instrumentDisplayTypeID);

        public static async Task<List<InstrumentDisplayTypesDTO>> GetAllInstrumentDisplayTypes()
            => await InstrumentDisplayTypesData.GetAllInstrumentDisplayTypes();

        public static async Task<List<string>> GetAllInstrumentDisplayTypesOnlyNames()
            => await InstrumentDisplayTypesData.GetAllInstrumentDisplayTypesOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.InstrumentDisplayTypeID = await InstrumentDisplayTypesData.AddNew(this.InstrumentDisplayTypeName);

            return this.InstrumentDisplayTypeID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }

    }
}
