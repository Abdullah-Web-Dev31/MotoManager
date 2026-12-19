using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleItemImagesdto
{
    public class MotorcycleItemImageDTO
    {
        public byte[] ImageSource { get; set; }
        public byte ImageAsc { get; set; }
        public int ContentTypeID { get; set; }

        public MotorcycleItemImageDTO(
            byte[] ImageSource,
            byte ImageAsc,
            int ContentTypeID)
        {
            this.ImageSource = ImageSource;
            this.ImageAsc = ImageAsc;
            this.ContentTypeID = ContentTypeID;
        }
    }
}
