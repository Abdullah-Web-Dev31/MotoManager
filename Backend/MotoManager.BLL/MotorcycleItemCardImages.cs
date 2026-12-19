using MotoManager.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class MotorcycleItemCardImages
    {
        public int MotorcycleItemCardImageID { get; set; }
        public int MotorcycleItemID { get; set; }
        public int CardImageID { get; set; }
        public bool IsAddMode { get; set; }

        public MotorcycleItemCardImages(int MotorcycleItemID, int CardImageID)
        {
            this.MotorcycleItemCardImageID = -1;
            this.MotorcycleItemID = MotorcycleItemID;
            this.CardImageID = CardImageID;
            IsAddMode = true;
        }

        private async Task<bool> _AddNew()
        {
            MotorcycleItemCardImageID = await MotorcycleItemCardImagesData.AddNew(
                MotorcycleItemID, CardImageID);

            return MotorcycleItemCardImageID != -1;
        }

        public static async Task<bool> Delete(int MotorcycleItemID)
        {
            return await MotorcycleItemCardImagesData.Delete(MotorcycleItemID);
        }

        public static async Task<bool> IsMotorcycleItemHasCard(int MotorcycleItemID)
        {
            return await MotorcycleItemCardImagesData.IsMotorcycleItemHasCard(MotorcycleItemID);
        }

        public async Task<bool> Save()
        {
            if (IsAddMode)
                return await _AddNew();

            return false;
        }
    }
}
