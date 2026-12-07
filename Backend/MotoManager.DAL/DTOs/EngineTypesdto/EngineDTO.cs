using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.EngineTypesdto
{
    public  class EngineDTO
    {

        public int EngineTypeID { get; set; }
        public string EngineTypeName { get; set; }

        public EngineDTO(int enginttypeID,string engineTypeName)
        {
            this.EngineTypeID = enginttypeID;
            this.EngineTypeName = engineTypeName;
        }
    }
}
