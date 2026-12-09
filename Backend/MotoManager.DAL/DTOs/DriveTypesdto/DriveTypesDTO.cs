using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.DriveTypesdto
{
    public class DriveTypesDTO
    {
        public int DriveTypeID { get; set; }
        public string DriveTypeName { get; set; }

        public DriveTypesDTO(int  driveTypeID, string driveTypeName)
        {
            DriveTypeID = driveTypeID;
            DriveTypeName = driveTypeName;
        }


    }
}
