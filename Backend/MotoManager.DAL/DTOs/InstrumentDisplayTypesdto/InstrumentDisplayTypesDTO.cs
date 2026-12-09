using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.InstrumentDisplayTypesdto
{
    public class InstrumentDisplayTypesDTO
    {

        public int InstrumentDisplayTypeID { get; set; }
        public string InstrumentDisplayTypeName { get; set; }

        public InstrumentDisplayTypesDTO(int instrumentDisplayTypeID, string instrumentDisplayTypeName)
        {
            InstrumentDisplayTypeID = instrumentDisplayTypeID;
            InstrumentDisplayTypeName = instrumentDisplayTypeName;
        }
    }
}
