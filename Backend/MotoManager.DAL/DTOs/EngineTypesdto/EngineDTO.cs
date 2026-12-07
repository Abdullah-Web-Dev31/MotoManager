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

        public EngineDTO(int engineTypeID,string engineTypeName)
        {
            this.EngineTypeID = engineTypeID;
            this.EngineTypeName = engineTypeName;
        }
    }
}
