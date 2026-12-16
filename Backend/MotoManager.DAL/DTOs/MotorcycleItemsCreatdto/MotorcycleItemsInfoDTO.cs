using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleItemsCreatdto
{

    public class MotorcycleItemsInfoDTO
    {
        public int MotorcycleItemID { get; set; }
        public int MotorcycleModelID { get; set; }
        public string VIN { get; set; }
        public string EngineNumber { get; set; }
        public string Color { get; set; }
        public int Mileage { get; set; }
        public decimal SellingPrice { get; set; }
        public string ConditionName { get; set; }
        public string StatusName { get; set; }

        public MotorcycleItemsInfoDTO(
            int motorcycleItemID,
            int motorcycleModelID,
            string vIN,
            string engineNumber,
            string color,
            int mileage,
            decimal sellingPrice,
            string conditionName,
            string statusName)
        {
            MotorcycleItemID = motorcycleItemID;
            MotorcycleModelID = motorcycleModelID;
            VIN = vIN;
            EngineNumber = engineNumber;
            Color = color;
            Mileage = mileage;
            SellingPrice = sellingPrice;
            ConditionName = conditionName;
            StatusName = statusName;
        }
    }

}
