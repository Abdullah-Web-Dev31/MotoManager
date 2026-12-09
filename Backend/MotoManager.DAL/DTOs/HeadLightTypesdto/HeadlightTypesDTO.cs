using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.HeadLightTypesdto
{
    public class HeadlightTypesDTO
    {
        public int HeadlightTypeID { get; set; }
        public string HeadlightTypeName { get; set; }

        public HeadlightTypesDTO(int headlightTypeID, string headlightTypeName)
        {
            HeadlightTypeID = headlightTypeID;
            HeadlightTypeName = headlightTypeName;
        }
    }
}
