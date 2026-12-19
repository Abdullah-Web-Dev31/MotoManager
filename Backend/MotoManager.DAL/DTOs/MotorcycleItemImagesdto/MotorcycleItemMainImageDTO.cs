using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleItemImagesdto
{
    public class MotorcycleItemMainImageDTO
    {

        public byte[] ImageSource { get; set; }
        public int ContentTypeID { get; set; }
        public int CardImageID { get; set; }

        public MotorcycleItemMainImageDTO(
            byte[] ImageSource,
            int ContentTypeID,
            int CardImageID)
        {
            this.ImageSource = ImageSource;
            this.ContentTypeID = ContentTypeID;
            this.CardImageID = CardImageID;
        }

    }
}
