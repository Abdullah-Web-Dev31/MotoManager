using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleItemImagesdto
{
    public class MotorcycleItemImageAddAnotherDTO
    {

        public byte[] ImageSource { get; set; }
        public int ContentTypeID { get; set; }
        public int CardImageID { get; set; }

        public MotorcycleItemImageAddAnotherDTO()
        {
            ImageSource = null;
            ContentTypeID = -1;
            CardImageID = -1;
        }

    }
}
