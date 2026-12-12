using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleModelsdto.MotorcycleModelCarddto
{
    /// <summary>
    /// <summary>
    /// Represents a summary card of a motorcycle model, containing its
    /// MotorcycleModelID, Brand, ModelName, ModelYear, CategoryName,
    /// EngineCapacityCC, BasePrice, and ImageURL.
    /// </summary>
    /// </summary>
    public class MotorcycleModelCard1DTO
    {

        public int MotorcycleModelID { get; set; }


        public string Brand { get; set; }
        public string ModelName { get; set; }
        public short ModelYear { get; set; }
        public string CategoryName { get; set; }
        public int EngineCapacityCC { get; set; }
        public decimal BasePrice { get; set; }

        public bool IsAvailable { get; set; }
        
        
        public MotorcycleModelCard1DTO(int motorcycleModelID,string brand,string modelName ,short modelYear,string categoryName,int engineCapacityCC,decimal basePrice,bool isAvailable)
        {
            this.MotorcycleModelID = motorcycleModelID;
            this.Brand = brand;
            this.ModelName = modelName;
            this.ModelYear = modelYear;
            this.CategoryName = categoryName;
            this.EngineCapacityCC = engineCapacityCC;
            this.BasePrice = basePrice;
            this.IsAvailable = isAvailable;
        }

        
    }
}
