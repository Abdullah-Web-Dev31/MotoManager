using MotoManager.DAL;
using MotoManager.DAL.DTOs.MotorcycleModelImagesdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class MotorcycleModelImages
    {

        public int MotorcycleModelImageID { get; set; }
        public int MotorcycleModelID { get; set; }
        public byte[]? ImageSource { get; set; }
        public int ContentTypeID { get; set; }
        public byte ImageAsc { get; set; }
  

        public string ContentTypeName { get; set; } = string.Empty;

        private MotorcycleModelImages(MotorcycleModelImagesDTO data)
        {
            MotorcycleModelImageID = data.MotorcycleModelImageID;
            MotorcycleModelID = data.MotorcycleModelID;
            ImageSource = data.ImageSouce;
            ContentTypeID = data.ContentTypeID;
            ImageAsc = data.ImageAsc;
            ContentTypeName = data.ContentTypeName;
        }

        public static async Task<MotorcycleModelImages?>FindMainImage(int MotorcycleModelID)
        {
            MotorcycleModelImagesDTO? data = await MotorcycleModelImagesData.GetMainImageWithModelID(MotorcycleModelID);
            if (data != null)
            {
                return new MotorcycleModelImages(data);
            }
            return null;
        }

        public static async Task<MotorcycleModelImages?> FindMainImage(int MotorcycleModelID,byte ImageAsc)
        {
            MotorcycleModelImagesDTO? data = await MotorcycleModelImagesData.GetImageWithModelIDAndImageAsc(MotorcycleModelID,ImageAsc);
            if (data != null)
            {
                return new MotorcycleModelImages(data);
            }
            return null;
        }

        public static async Task<List<MotorcycleModelImagesDTO?>> GetAllImagesWithModelID(int MotorcycleModelID)
        => await MotorcycleModelImagesData.GetAllImagesWithModelID(MotorcycleModelID);
    }
}
