using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.TransmissionTypedto
{
    public class TransmissionTypesDTO
    {
       public int  TransmissionTypeID { get; set; }
        public string TransmissionTypeName { get; set; }


        public TransmissionTypesDTO(int transmissionTypeID, string transmissionTypeName)
        {
            TransmissionTypeID = transmissionTypeID;
            TransmissionTypeName = transmissionTypeName;
        }
    }
}
