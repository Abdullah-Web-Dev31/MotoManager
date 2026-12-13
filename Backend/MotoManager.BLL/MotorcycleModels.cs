using MotoManager.DAL;
using MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelCarddto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public int CoolingSystemID { get; set; }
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

    }
}
