using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelUpdatedto
{
    public class MotorcycleModelsModifyDTO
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
        public int HeadLightTypeID { get; set; }
        public int InstrumentDisplayTypeID { get; set; }
        public bool TractionControl { get; set; }
        public decimal BasePrice { get; set; }

        public MotorcycleModelsModifyDTO( int motorcycleModelID ,string brand, int fuelTypeID, int modelID, int categoryID, short modelYear, int engineCapacityCC, byte cylinderCount, int engineTypeID, int coolingTypeID, int transmissionTypeID, int driveTypeID, byte gearCount, decimal weightKG, short seatHeightMM, short lengthMM, short widthMM, short heightMM, bool aBS, int frontBrakeTypeID, int rearBrakeTypeID, int frontSuspensionID, int rearSuspensionID, decimal batteryVoltage, int headLightTypeID, int instrumentDisplayTypeID, bool tractionControl, decimal basePrice)
        {
            this.MotorcycleModelID = motorcycleModelID;
            Brand = brand;
            FuelTypeID = fuelTypeID;
            ModelID = modelID;
            CategoryID = categoryID;
            ModelYear = modelYear;
            EngineCapacityCC = engineCapacityCC;
            CylinderCount = cylinderCount;
            EngineTypeID = engineTypeID;
            CoolingTypeID = coolingTypeID;
            TransmissionTypeID = transmissionTypeID;
            DriveTypeID = driveTypeID;
            GearCount = gearCount;
            WeightKG = weightKG;
            SeatHeightMM = seatHeightMM;
            LengthMM = lengthMM;
            WidthMM = widthMM;
            HeightMM = heightMM;
            ABS = aBS;
            FrontBrakeTypeID = frontBrakeTypeID;
            RearBrakeTypeID = rearBrakeTypeID;
            FrontSuspensionID = frontSuspensionID;
            RearSuspensionID = rearSuspensionID;
            BatteryVoltage = batteryVoltage;
            HeadLightTypeID = headLightTypeID;
            InstrumentDisplayTypeID = instrumentDisplayTypeID;
            TractionControl = tractionControl;
            BasePrice = basePrice;
        }

    }
}
