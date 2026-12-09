using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.BrakeTypesdto
{
    public class BrakeTypesDTO
    {
        public int BrakeTypeID { get; set; }
        public string BrakeTypeName { get; set; }

            public BrakeTypesDTO(int brakeTypeID, string brakeTypeName)
        {
            BrakeTypeID = brakeTypeID;
            BrakeTypeName = brakeTypeName;
        }
    }
}
