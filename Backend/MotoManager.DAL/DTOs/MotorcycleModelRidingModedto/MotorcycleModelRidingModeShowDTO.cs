using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleModelRidingModedto
{

    public class MotorcycleModelRidingModeShowDTO
    {
        public int MotorcycleModelRidingModelID { get; set; }
        public int RidingModeID { get; set; }
        public string RidingModeName { get; set; }

        public MotorcycleModelRidingModeShowDTO(
            int motorcycleModelRidingModelID,
            int ridingModeID,
            string ridingModeName)
        {
            MotorcycleModelRidingModelID = motorcycleModelRidingModelID;
            RidingModeID = ridingModeID;
            RidingModeName = ridingModeName;
        }
    }

}
