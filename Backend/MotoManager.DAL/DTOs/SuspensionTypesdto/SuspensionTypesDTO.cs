using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.SuspensionTypesdto
{
    public class SuspensionTypesDTO
    {
        public int SuspensionTypeID { get; set; }
        public string SuspensionTypeName { get; set; }

        public SuspensionTypesDTO(int suspensionTypeID, string suspensionTypeName)
        {
            SuspensionTypeID = suspensionTypeID;
            SuspensionTypeName = suspensionTypeName;
        }
    }
}
