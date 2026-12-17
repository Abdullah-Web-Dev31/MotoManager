using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleModelRidingModedto
{

    public class MotorcycleModelRidingModeDTO
    {
        public int MotorcycleModelRidingModelID { get; set; }
        public int RidingModeID { get; set; }
        public int MotorcycleModelID { get; set; }

        public MotorcycleModelRidingModeDTO(
            int motorcycleModelRidingModelID,
            int ridingModeID,
            int motorcycleModelID)
        {
            MotorcycleModelRidingModelID = motorcycleModelRidingModelID;
            RidingModeID = ridingModeID;
            MotorcycleModelID = motorcycleModelID;
        }
    }

}
