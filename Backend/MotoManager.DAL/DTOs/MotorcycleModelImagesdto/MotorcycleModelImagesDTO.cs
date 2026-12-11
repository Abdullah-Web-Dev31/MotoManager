using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleModelImagesdto
{
    public class MotorcycleModelImagesDTO
    {
        public int MotorcycleModelImageID { get; set; }
        public int MotorcycleModelID { get; set; }
        public byte[]? ImageSouce { get; set; }
        public int ContentTypeID { get; set; }
        public byte ImageAsc { get; set; }

        public string ContentTypeName { get; set; } = string.Empty;

        public MotorcycleModelImagesDTO(int motorcycleModelImageID, int motorcycleModelID, byte[]? imageSource, int contentTypeID, byte imageAsc,string contentTypeName )
        {
            MotorcycleModelImageID = motorcycleModelImageID;
            MotorcycleModelID = motorcycleModelID;
            ImageSouce = imageSource;
            ContentTypeID = contentTypeID;
            ImageAsc = imageAsc;
            ContentTypeName = contentTypeName;
        }
    }
}
