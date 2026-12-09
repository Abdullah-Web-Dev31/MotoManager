using MotoManager.DAL;
using MotoManager.DAL.DTOs.TransmissionTypedto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class TransmissionTypes
    {


        public int TransmissionTypeID { get; set; }
        public string TransmissionTypeName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public TransmissionTypesDTO TransmissionTypeDTO
        {
            get
            {
                return new TransmissionTypesDTO(this.TransmissionTypeID, this.TransmissionTypeName);
            }
        }

        public TransmissionTypes(TransmissionTypesDTO transmissionTypeDto, enMode enMode = enMode.AddMew)
        {
            this.TransmissionTypeID = transmissionTypeDto.TransmissionTypeID;
            this.TransmissionTypeName = transmissionTypeDto.TransmissionTypeName;
            this._Mode = enMode;
        }

        private TransmissionTypes(TransmissionTypesDTO transmissionType)
        {
            this.TransmissionTypeID = transmissionType.TransmissionTypeID;
            this.TransmissionTypeName = transmissionType.TransmissionTypeName;
            this._Mode = enMode.UpdateMode;
        }

        public static async Task<TransmissionTypes?> Find(int transmissionTypeID)
        {
            TransmissionTypesDTO transmissionType = await TransmissionTypesData.GetTransmissionTypeByID(transmissionTypeID);

            if (transmissionType != null)
            {
                return new TransmissionTypes(transmissionType);
            }

            return null;
        }

        public static async Task<TransmissionTypes?> Find(string transmissionTypeName)
        {
            TransmissionTypesDTO transmissionType = await TransmissionTypesData.GetTransmissionTypeByName(transmissionTypeName);

            if (transmissionType != null)
            {
                return new TransmissionTypes(transmissionType);
            }

            return null;
        }

        public static async Task<bool> IsTransmissionTypeExistsByID(int transmissionTypeID)
            => await TransmissionTypesData.IsTransmissionTypeExistsByID(transmissionTypeID);

        public static async Task<bool> IsTransmissionTypeExistsByName(string transmissionTypeName)
            => await TransmissionTypesData.IsTransmissionTypeExistsByName(transmissionTypeName);

        private async Task<bool> _Update()
        {
            return await TransmissionTypesData.Update(this.TransmissionTypeDTO);
        }

        public static async Task<bool> Delete(int transmissionTypeID)
            => await TransmissionTypesData.Delete(transmissionTypeID);

        public static async Task<List<TransmissionTypesDTO>> GetAllTransmissionTypes()
            => await TransmissionTypesData.GetAllTransmissionTypes();

        public static async Task<List<string>> GetAllTransmissionTypesOnlyNames()
            => await TransmissionTypesData.GetAllTransmissionTypesOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.TransmissionTypeID = await TransmissionTypesData.AddNew(this.TransmissionTypeName);

            return this.TransmissionTypeID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }

    }
}
