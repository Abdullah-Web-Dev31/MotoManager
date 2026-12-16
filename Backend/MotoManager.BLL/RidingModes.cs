using MotoManager.DAL;
using MotoManager.DAL.DTOs.RidingModedto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class RidingModes
    {

        public int RidingModeID { get; set; }
        public string RidingModeName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public RidingModeDTO RidingModeDTO
        {
            get { return new RidingModeDTO(this.RidingModeID, this.RidingModeName); }
        }

        public RidingModes(RidingModeDTO RidingModeDto, enMode enMode = enMode.AddMew)
        {
            this.RidingModeID = RidingModeDto.RidingModeID;
            this.RidingModeName = RidingModeDto.RidingModeName;
            this._Mode = enMode;
        }

        private RidingModes(RidingModeDTO RidingMode)
        {
            this.RidingModeID = RidingMode.RidingModeID;
            this.RidingModeName = RidingMode.RidingModeName;
            this._Mode = enMode.UpdateMode;
        }

        public static async Task<RidingModes?> Find(int RidingModeID)
        {
            RidingModeDTO RidingMode = await RidingModesData.GetRidingModeByID(RidingModeID);

            if (RidingMode != null)
            {
                return new RidingModes(RidingMode);
            }

            return null;
        }

        public static async Task<RidingModes?> Find(string RidingModeName)
        {
            RidingModeDTO RidingMode = await RidingModesData.GetRidingModeByName(RidingModeName);

            if (RidingMode != null)
            {
                return new RidingModes(RidingMode);
            }

            return null;
        }

        public static async Task<bool> IsRidingModeExistsByID(int RidingModeID)
            => await RidingModesData.IsRidingModeExistsByID(RidingModeID);

        public static async Task<bool> IsRidingModeExistsByName(string RidingModeName)
            => await RidingModesData.IsRidingModeExistsByName(RidingModeName);

        private async Task<bool> _Update()
        {
            return await RidingModesData.Update(this.RidingModeDTO);
        }

        public static async Task<bool> Delete(int RidingModeID)
            => await RidingModesData.Delete(RidingModeID);

        public static async Task<List<RidingModeDTO>> GetAllRidingModes()
            => await RidingModesData.GetAllRidingModes();

        private async Task<bool> _AddNew()
        {
            this.RidingModeID = await RidingModesData.AddNew(this.RidingModeName);

            return this.RidingModeID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }

    }
}
