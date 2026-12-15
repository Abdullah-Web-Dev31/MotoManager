using MotoManager.DAL;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelCarddto;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelCreatedto;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelUpdatedto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MotoManager.BLL
{
    public class MotorcycleModels
    {
        

        public int MotorcycleModelID { get; set; }
        public string Brand { get; set; }
        public int FuelTypeID { get; set; }
        public int ModelID { get; set; }
        public int CategoryID { get; set; }
        public short ModelYear { get; set; }
        public int EngineCapacityCC { get; set; }
        public byte CylinderCount { get; set; }
        public int EngineTypeID { get; set; }
        public int CoolingTypeID { get; set; }
        public int TransmissionTypeID { get; set; }
        public int DriveTypeID { get; set; }
        public byte GearCount { get; set; }
        public decimal WeightKG { get; set; }
        public short SeatHeightMM { get; set; }
        public short LengthMM { get; set; }
        public short WidthMM { get; set; }
        public short HeightMM { get; set; }
        public bool ABS { get; set; }
        public int FrontBrakeTypeID { get; set; }
        public int RearBrakeTypeID { get; set; }
        public int FrontSuspensionID { get; set; }
        public int RearSuspensionID { get; set; }
        public decimal BatteryVoltage { get; set; }
        public int HeadlightTypeID { get; set; }
        public int InstrumentDisplayTypeID { get; set; }
        public bool TractionControl { get; set; }
        public decimal BasePrice { get; set; }



        public enum enMode { AddNew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;


        public MotorcycleModelsCreatDTO MotorcycleModelDto
        {
            get
            {
                return new MotorcycleModelsCreatDTO(
                    this.Brand,
                    this.FuelTypeID,
                    this.ModelID,
                    this.CategoryID,
                    this.ModelYear,
                    this.EngineCapacityCC,
                    this.CylinderCount,
                    this.EngineTypeID,
                    this.CoolingTypeID,
                    this.TransmissionTypeID,
                    this.DriveTypeID,
                    this.GearCount,
                    this.WeightKG,
                    this.SeatHeightMM,
                    this.LengthMM,
                    this.WidthMM,
                    this.HeightMM,
                    this.ABS,
                    this.FrontBrakeTypeID,
                    this.RearBrakeTypeID,
                    this.FrontSuspensionID,
                    this.RearSuspensionID,
                    this.BatteryVoltage,
                    this.HeadlightTypeID,
                    this.InstrumentDisplayTypeID,
                    this.TractionControl,
                    this.BasePrice
                );
            }
        }



        public MotorcycleModelsModifyDTO MotorcycleModelModifyDTO
        {
            get
            {
                return new MotorcycleModelsModifyDTO(
                    this.MotorcycleModelID,
                    this.Brand,
                    this.FuelTypeID,
                    this.ModelID,
                    this.CategoryID,
                    this.ModelYear,
                    this.EngineCapacityCC,
                    this.CylinderCount,
                    this.EngineTypeID,
                    this.CoolingTypeID,
                    this.TransmissionTypeID,
                    this.DriveTypeID,
                    this.GearCount,
                    this.WeightKG,
                    this.SeatHeightMM,
                    this.LengthMM,
                    this.WidthMM,
                    this.HeightMM,
                    this.ABS,
                    this.FrontBrakeTypeID,
                    this.RearBrakeTypeID,
                    this.FrontSuspensionID,
                    this.RearSuspensionID,
                    this.BatteryVoltage,
                    this.HeadlightTypeID,
                    this.InstrumentDisplayTypeID,
                    this.TractionControl,
                    this.BasePrice
                );
            }
        }



        public MotorcycleModels(MotorcycleModelsCreatDTO motorcycleModelDto, enMode enMode = enMode.AddNew)
        {
            this.Brand = motorcycleModelDto.Brand;
            this.FuelTypeID = motorcycleModelDto.FuelTypeID;
            this.ModelID = motorcycleModelDto.ModelID;
            this.CategoryID = motorcycleModelDto.CategoryID;
            this.ModelYear = motorcycleModelDto.ModelYear;
            this.EngineCapacityCC = motorcycleModelDto.EngineCapacityCC;
            this.CylinderCount = motorcycleModelDto.CylinderCount;
            this.EngineTypeID = motorcycleModelDto.EngineTypeID;
            this.CoolingTypeID = motorcycleModelDto.CoolingTypeID;
            this.TransmissionTypeID = motorcycleModelDto.TransmissionTypeID;
            this.DriveTypeID = motorcycleModelDto.DriveTypeID;
            this.GearCount = motorcycleModelDto.GearCount;
            this.WeightKG = motorcycleModelDto.WeightKG;
            this.SeatHeightMM = motorcycleModelDto.SeatHeightMM;
            this.LengthMM = motorcycleModelDto.LengthMM;
            this.WidthMM = motorcycleModelDto.WidthMM;
            this.HeightMM = motorcycleModelDto.HeightMM;
            this.ABS = motorcycleModelDto.ABS;
            this.FrontBrakeTypeID = motorcycleModelDto.FrontBrakeTypeID;
            this.RearBrakeTypeID = motorcycleModelDto.RearBrakeTypeID;
            this.FrontSuspensionID = motorcycleModelDto.FrontSuspensionID;
            this.RearSuspensionID = motorcycleModelDto.RearSuspensionID;
            this.BatteryVoltage = motorcycleModelDto.BatteryVoltage;
            this.HeadlightTypeID = motorcycleModelDto.HeadLightTypeID;
            this.InstrumentDisplayTypeID = motorcycleModelDto.InstrumentDisplayTypeID;
            this.TractionControl = motorcycleModelDto.TractionControl;
            this.BasePrice = motorcycleModelDto.BasePrice;

            this._Mode = enMode;
        }



        private MotorcycleModels(MotorcycleModelsModifyDTO motorcycleModelDto)
        {
            this.MotorcycleModelID = motorcycleModelDto.MotorcycleModelID;
            this.Brand = motorcycleModelDto.Brand;
            this.FuelTypeID = motorcycleModelDto.FuelTypeID;
            this.ModelID = motorcycleModelDto.ModelID;
            this.CategoryID = motorcycleModelDto.CategoryID;
            this.ModelYear = motorcycleModelDto.ModelYear;
            this.EngineCapacityCC = motorcycleModelDto.EngineCapacityCC;
            this.CylinderCount = motorcycleModelDto.CylinderCount;
            this.EngineTypeID = motorcycleModelDto.EngineTypeID;
            this.CoolingTypeID = motorcycleModelDto.CoolingTypeID;
            this.TransmissionTypeID = motorcycleModelDto.TransmissionTypeID;
            this.DriveTypeID = motorcycleModelDto.DriveTypeID;
            this.GearCount = motorcycleModelDto.GearCount;
            this.WeightKG = motorcycleModelDto.WeightKG;
            this.SeatHeightMM = motorcycleModelDto.SeatHeightMM;
            this.LengthMM = motorcycleModelDto.LengthMM;
            this.WidthMM = motorcycleModelDto.WidthMM;
            this.HeightMM = motorcycleModelDto.HeightMM;
            this.ABS = motorcycleModelDto.ABS;
            this.FrontBrakeTypeID = motorcycleModelDto.FrontBrakeTypeID;
            this.RearBrakeTypeID = motorcycleModelDto.RearBrakeTypeID;
            this.FrontSuspensionID = motorcycleModelDto.FrontSuspensionID;
            this.RearSuspensionID = motorcycleModelDto.RearSuspensionID;
            this.BatteryVoltage = motorcycleModelDto.BatteryVoltage;
            this.HeadlightTypeID = motorcycleModelDto.HeadLightTypeID;
            this.InstrumentDisplayTypeID = motorcycleModelDto.InstrumentDisplayTypeID;
            this.TractionControl = motorcycleModelDto.TractionControl;
            this.BasePrice = motorcycleModelDto.BasePrice;

            this._Mode = enMode.UpdateMode;
        }




        public static async Task<MotorcycleModels?> Find(int MotorcycleModelID)
        {
            MotorcycleModelsModifyDTO ?motorcycleModel =
                await MotorcycleModelsData.Find(MotorcycleModelID);

            if (motorcycleModel != null)
            {
                return new MotorcycleModels(motorcycleModel);
            }

            return null;
        }


        public static bool IsBadRequest(MotorcycleModelsCreatDTO motorcycleModelDto)
        {
            if (motorcycleModelDto == null)
                return true;

            return
                string.IsNullOrWhiteSpace(motorcycleModelDto.Brand) ||

                motorcycleModelDto.FuelTypeID <= 0 ||
                motorcycleModelDto.ModelID <= 0 ||
                motorcycleModelDto.CategoryID <= 0 ||

                motorcycleModelDto.ModelYear < 1990 ||
                motorcycleModelDto.ModelYear > DateTime.Now.Year + 1 ||

                motorcycleModelDto.EngineCapacityCC <= 0 ||
                motorcycleModelDto.CylinderCount <= 0 ||
                motorcycleModelDto.EngineTypeID <= 0 ||
                motorcycleModelDto.CoolingTypeID <= 0 ||
                motorcycleModelDto.TransmissionTypeID <= 0 ||
                motorcycleModelDto.DriveTypeID <= 0 ||
                motorcycleModelDto.GearCount <= 0 ||

                motorcycleModelDto.WeightKG <= 0 ||
                motorcycleModelDto.SeatHeightMM <= 0 ||
                motorcycleModelDto.LengthMM <= 0 ||
                motorcycleModelDto.WidthMM <= 0 ||
                motorcycleModelDto.HeightMM <= 0 ||

                motorcycleModelDto.FrontBrakeTypeID <= 0 ||
                motorcycleModelDto.RearBrakeTypeID <= 0 ||
                motorcycleModelDto.FrontSuspensionID <= 0 ||
                motorcycleModelDto.RearSuspensionID <= 0 ||

                motorcycleModelDto.BatteryVoltage <= 0 ||
                motorcycleModelDto.HeadLightTypeID <= 0 ||
                motorcycleModelDto.InstrumentDisplayTypeID <= 0 ||

                motorcycleModelDto.BasePrice <= 0;
        }

        public static bool IsBadRequest(MotorcycleModelsModifyDTO motorcycleModelDto)
        {
            if (motorcycleModelDto == null)
                return true;

            return
                string.IsNullOrWhiteSpace(motorcycleModelDto.Brand) ||
                motorcycleModelDto.MotorcycleModelID <= 0 ||
                motorcycleModelDto.FuelTypeID <= 0 ||
                motorcycleModelDto.ModelID <= 0 ||
                motorcycleModelDto.CategoryID <= 0 ||

                motorcycleModelDto.ModelYear < 1990 ||
                motorcycleModelDto.ModelYear > DateTime.Now.Year + 1 ||

                motorcycleModelDto.EngineCapacityCC <= 0 ||
                motorcycleModelDto.CylinderCount <= 0 ||
                motorcycleModelDto.EngineTypeID <= 0 ||
                motorcycleModelDto.CoolingTypeID <= 0 ||
                motorcycleModelDto.TransmissionTypeID <= 0 ||
                motorcycleModelDto.DriveTypeID <= 0 ||
                motorcycleModelDto.GearCount <= 0 ||

                motorcycleModelDto.WeightKG <= 0 ||
                motorcycleModelDto.SeatHeightMM <= 0 ||
                motorcycleModelDto.LengthMM <= 0 ||
                motorcycleModelDto.WidthMM <= 0 ||
                motorcycleModelDto.HeightMM <= 0 ||

                motorcycleModelDto.FrontBrakeTypeID <= 0 ||
                motorcycleModelDto.RearBrakeTypeID <= 0 ||
                motorcycleModelDto.FrontSuspensionID <= 0 ||
                motorcycleModelDto.RearSuspensionID <= 0 ||

                motorcycleModelDto.BatteryVoltage <= 0 ||
                motorcycleModelDto.HeadLightTypeID <= 0 ||
                motorcycleModelDto.InstrumentDisplayTypeID <= 0 ||

                motorcycleModelDto.BasePrice <= 0;
        }

        public Task<MotorcycleModelCard1DTO> MotorCard1
        {
            get
            {
                return MotorcycleModels.GetInfoForMainMotoModel(this.MotorcycleModelID);
            }
        }



        private async Task<bool> _AddNew()
        {
            this.MotorcycleModelID = await MotorcycleModelsData.AddNewMotoModel(this.MotorcycleModelDto);

            if(this.MotorcycleModelID!=-1)
            {
                this._Mode = enMode.UpdateMode;
                return true;
            }
            return false;
                
        }

        private async Task<bool> _Update()
        {
            return await MotorcycleModelsData.UpdateMotorModel(this.MotorcycleModelModifyDTO);
        }

        public static async Task<MotorcycleModelCard1DTO> GetInfoForMainMotoModel(int MotorcycleModelID)
        => await MotorcycleModelsData.GetInfoForMainMotoModel(MotorcycleModelID);

        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModel()
        => await MotorcycleModelsData.GetInfoFor_All_MainMotoModel();

        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModelByCategoryName(string CategoryName)
        => await MotorcycleModelsData.GetInfoFor_All_MainMotoModelByCategoryName(CategoryName);


        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModelByBrand(string Brand)
        => await MotorcycleModelsData.GetInfoFor_All_MainMotoModelByBrand(Brand);

        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModelByModelName(string ModelName)
        => await MotorcycleModelsData.GetInfoFor_All_MainMotoModelByModelName(ModelName);

        public static async Task<List<MotorcycleModelCard1DTO>> GetInfoFor_All_MainMotoModelByFuelTypeName(string FuelTypeName)
        => await MotorcycleModelsData.GetInfoFor_All_MainMotoModelByFuelTypeName(FuelTypeName);

        public void SetProperties(MotorcycleModelsModifyDTO modifyDTO)
        {
            Brand = modifyDTO.Brand;
            FuelTypeID = modifyDTO.FuelTypeID;
            ModelID = modifyDTO.ModelID;
            CategoryID = modifyDTO.CategoryID;
            ModelYear = modifyDTO.ModelYear;
            EngineCapacityCC = modifyDTO.EngineCapacityCC;
            CylinderCount = modifyDTO.CylinderCount;
            EngineTypeID = modifyDTO.EngineTypeID;
            CoolingTypeID = modifyDTO.CoolingTypeID;
            TransmissionTypeID = modifyDTO.TransmissionTypeID;
            DriveTypeID = modifyDTO.DriveTypeID;
            GearCount = modifyDTO.GearCount;
            WeightKG = modifyDTO.WeightKG;
            SeatHeightMM = modifyDTO.SeatHeightMM;
            LengthMM = modifyDTO.LengthMM;
            WidthMM = modifyDTO.WidthMM;
            HeightMM = modifyDTO.HeightMM;
            ABS = modifyDTO.ABS;
            FrontBrakeTypeID = modifyDTO.FrontBrakeTypeID;
            RearBrakeTypeID = modifyDTO.RearBrakeTypeID;
            FrontSuspensionID = modifyDTO.FrontSuspensionID;
            RearSuspensionID = modifyDTO.RearSuspensionID;
            BatteryVoltage = modifyDTO.BatteryVoltage;
            HeadlightTypeID = modifyDTO.HeadLightTypeID;
            InstrumentDisplayTypeID = modifyDTO.InstrumentDisplayTypeID;
            TractionControl = modifyDTO.TractionControl;
            BasePrice = modifyDTO.BasePrice;
        }

        public async Task<bool> Save()
        {
            switch (this._Mode)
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
