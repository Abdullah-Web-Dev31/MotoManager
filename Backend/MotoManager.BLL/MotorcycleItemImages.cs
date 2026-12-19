using MotoManager.DAL;
using MotoManager.DAL.DTOs.MotorcycleItemImagesdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{

    public class MotorcycleItemImages
    {
        public enum enMode { AddNewImage, AddAnotherImage };

        private enMode _Mode;

        public int MotorcycleItemImageID { get; set; }
        public int CardImageID { get; set; }
        public byte[] ImageSource { get; set; }
        public byte ImageAsc { get; set; }
        public int ContentTypeID { get; set; }

        public MotorcycleItemImages(MotorcycleItemImageCreateDTO DTO)
        {
            MotorcycleItemImageID = -1;
            CardImageID = -1;
            ImageSource = DTO.ImageSource;
            ImageAsc = 1;
            ContentTypeID = DTO.ContentTypeID;

            _Mode = enMode.AddNewImage;
        }

        public MotorcycleItemImages(MotorcycleItemImageAddAnotherDTO DTO)
        {
            MotorcycleItemImageID = -1;
            CardImageID = DTO.CardImageID;
            ImageSource = DTO.ImageSource;
            ImageAsc = 0;
            ContentTypeID = DTO.ContentTypeID;

            _Mode = enMode.AddAnotherImage;
        }

        private async Task<bool> _AddNewImage()
        {
            CardImageID = await MotorcycleItemImagesData.AddNewImage(
                new MotorcycleItemImageCreateDTO
                {
                    ImageSource = ImageSource,
                    ContentTypeID = ContentTypeID
                });

            return CardImageID != -1;
        }
        private async Task<bool> _AddAnotherImage()
        {
            MotorcycleItemImageID = await MotorcycleItemImagesData.AddAnotherImage(
                new MotorcycleItemImageAddAnotherDTO
                {
                    ImageSource = ImageSource,
                    ContentTypeID = ContentTypeID,
                    CardImageID = CardImageID
                });

            return MotorcycleItemImageID != -1;
        }

        public async Task<bool> Save()
        {
            switch (_Mode)
            {
                case enMode.AddNewImage:
                    return await _AddNewImage();

                case enMode.AddAnotherImage:
                    return await _AddAnotherImage();
            }

            return false;
        }

        public static async Task<MotorcycleItemMainImageDTO> GetMainImageByCardID(int CardImageID)
        {
            return await MotorcycleItemImagesData.GetMainImageByCardID(CardImageID);
        }

        public static async Task<MotorcycleItemMainImageDTO> GetMainImageByMotorcycleItemID(int MotorcycleItemID)
        {
            return await MotorcycleItemImagesData.GetMainImageByMotorItemID(MotorcycleItemID);
        }

        public static async Task<List<MotorcycleItemImageDTO>> GetAllImageByCardID(int CardImageID)
        {
            return await MotorcycleItemImagesData.GetAllImageByCardID(CardImageID);
        }

        public static async Task<List<MotorcycleItemImageDTO>> GetAllImageByMotorcycleItemID(int MotorcycleItemID)
        {
            return await MotorcycleItemImagesData.GetAllImageByMotorcycleItemID(MotorcycleItemID);
        
        }
        public static async Task<List<MotorcycleItemMainImageDTO>> GetAllMainCardImages()
        {
            return await MotorcycleItemImagesData.GetAllMainCardImages();
        }

        public static async Task<MotorcycleItemImageDTO> GetImageByAsc(int CardImageID, byte ImageAsc)
        {
            return await MotorcycleItemImagesData.GetImageByAsc(CardImageID, ImageAsc);
        }

        public static async Task<MotorcycleItemImageDTO> GetImageByAscAndMotorcycleItemID(int MotorcycleItemID, byte ImageAsc)
        {
            return await MotorcycleItemImagesData.GetImageByAscAndMotorcycleItemID(MotorcycleItemID, ImageAsc);
        }

        public static async Task<List<int>> GetAllCardImageIDs()
        {
            return await MotorcycleItemImagesData.GetAllCardImageIDs();
        }

        public static async Task<bool?> IsCardImageIDExists(int CardImageID)
        {
            return await MotorcycleItemImagesData.IsCardImageIDExists(CardImageID);
        }


    }

}
