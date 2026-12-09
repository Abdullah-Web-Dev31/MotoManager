using MotoManager.DAL;
using MotoManager.DAL.DTOs.HeadLightTypesdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class HeadlightTypes
    {


        public int HeadlightTypeID { get; set; }
        public string HeadlightTypeName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public HeadlightTypesDTO HeadlightTypeDTO
        {
            get
            {
                return new HeadlightTypesDTO(this.HeadlightTypeID, this.HeadlightTypeName);
            }
        }

        public HeadlightTypes(HeadlightTypesDTO headlightTypeDto, enMode enMode = enMode.AddMew)
        {
            this.HeadlightTypeID = headlightTypeDto.HeadlightTypeID;
            this.HeadlightTypeName = headlightTypeDto.HeadlightTypeName;
            this._Mode = enMode;
        }

        private HeadlightTypes(HeadlightTypesDTO headlightType)
        {
            this.HeadlightTypeID = headlightType.HeadlightTypeID;
            this.HeadlightTypeName = headlightType.HeadlightTypeName;
            this._Mode = enMode.UpdateMode;
        }

        public static async Task<HeadlightTypes?> Find(int headlightTypeID)
        {
            HeadlightTypesDTO headlightType = await HeadlightTypesData.GetHeadlightTypeByID(headlightTypeID);

            if (headlightType != null)
            {
                return new HeadlightTypes(headlightType);
            }

            return null;
        }

        public static async Task<HeadlightTypes?> Find(string headlightTypeName)
        {
            HeadlightTypesDTO headlightType = await HeadlightTypesData.GetHeadlightTypeByName(headlightTypeName);

            if (headlightType != null)
            {
                return new HeadlightTypes(headlightType);
            }

            return null;
        }

        public static async Task<bool> IsHeadlightTypeExistsByID(int headlightTypeID)
            => await HeadlightTypesData.IsHeadlightTypeExistsByID(headlightTypeID);

        public static async Task<bool> IsHeadlightTypeExistsByName(string headlightTypeName)
            => await HeadlightTypesData.IsHeadlightTypeExistsByName(headlightTypeName);

        private async Task<bool> _Update()
        {
            return await HeadlightTypesData.Update(this.HeadlightTypeDTO);
        }

        public static async Task<bool> Delete(int headlightTypeID)
            => await HeadlightTypesData.Delete(headlightTypeID);

        public static async Task<List<HeadlightTypesDTO>> GetAllHeadlightTypes()
            => await HeadlightTypesData.GetAllHeadlightTypes();

        public static async Task<List<string>> GetAllHeadlightTypesOnlyNames()
            => await HeadlightTypesData.GetAllHeadlightTypesOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.HeadlightTypeID = await HeadlightTypesData.AddNew(this.HeadlightTypeName);

            return this.HeadlightTypeID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }


    }
}
