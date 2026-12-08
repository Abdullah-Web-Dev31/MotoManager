using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.CoolingTypesdto
{
    public class CoolingTypesDTO
    {

       public int   CoolingTypeID { get; set; }
        public string CoolingTypeName { get; set; }

        public CoolingTypesDTO(int coolingTypeID, string coolingTypeName)
        {
            CoolingTypeID = coolingTypeID;
            CoolingTypeName = coolingTypeName;
        }



    }
}
