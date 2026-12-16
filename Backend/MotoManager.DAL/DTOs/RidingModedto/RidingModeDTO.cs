using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.RidingModedto
{

    public class RidingModeDTO
    {
        public int RidingModeID { get; set; }
        public string RidingModeName { get; set; }

        public RidingModeDTO(int ridingModeID, string ridingModeName)
        {
            RidingModeID = ridingModeID;
            RidingModeName = ridingModeName;
        }
    }

}
