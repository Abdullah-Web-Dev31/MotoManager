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
        public string? ImageURL { get; set; }


        public MotorcycleModelCard1DTO(int motorcycleModelID, string brand, string modelName, short modelYear, string categoryName, int engineCapacityCC, decimal basePrice, string? imageURL)
        {
            MotorcycleModelID = motorcycleModelID;
            Brand = brand;
            ModelName = modelName;
            ModelYear = modelYear;
            CategoryName = categoryName;
            EngineCapacityCC = engineCapacityCC;
            BasePrice = basePrice;
            ImageURL = imageURL;
        }
    }
}
