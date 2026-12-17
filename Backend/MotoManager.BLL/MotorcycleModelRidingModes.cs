using MotoManager.DAL;
using MotoManager.DAL.DTOs.MotorcycleModelRidingModedto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class MotorcycleModelRidingModes
    {

        public int MotorcycleModelRidingModelID { get; set; }
        public int RidingModeID { get; set; }
        public int MotorcycleModelID { get; set; }

        private bool AddNewMode  = false;


        public MotorcycleModelRidingModes( MotorcycleModelRidingModeDTO motorcycleModelRidingModeDTO)
        {
            this.MotorcycleModelRidingModelID = motorcycleModelRidingModeDTO.MotorcycleModelRidingModelID;
            this.RidingModeID = motorcycleModelRidingModeDTO.RidingModeID;
            this.MotorcycleModelID = motorcycleModelRidingModeDTO.MotorcycleModelID;
            AddNewMode = true;
        }

       public async Task< bool> Save()
        {
            return this.AddNewMode? await AddNew():false;
        }

        public MotorcycleModelRidingModeDTO MotorcycleModelRidingModeDTO
        {
            get
            {
                return new MotorcycleModelRidingModeDTO(
                    this.MotorcycleModelRidingModelID,
                    this.RidingModeID,
                    this.MotorcycleModelID);
            }
        }

        private  async Task<bool> AddNew()
        {
            int MotorcycleModelRidingModelID =
                await MotorcycleModelRidingModesData.AddNew(this.MotorcycleModelRidingModeDTO.MotorcycleModelID, this.MotorcycleModelRidingModeDTO.RidingModeID);

            return MotorcycleModelRidingModelID != -1;
        }

        public static async Task<bool> Delete(int MotorcycleModelID, int RidingModeID)
            => await MotorcycleModelRidingModesData.Delete(MotorcycleModelID, RidingModeID);

        public static async Task<List<MotorcycleModelRidingModeShowDTO>> GetAllByModelID(int MotorcycleModelID)
            => await MotorcycleModelRidingModesData.GetAllByModelID(MotorcycleModelID);

        public static async Task<List<MotorcycleModelRidingModeDTO>> GetAllByRidingModeID(int RidingModeID)
            => await MotorcycleModelRidingModesData.GetAllByRidingModeID(RidingModeID);

        public static async Task<bool> IsExistsByID(int MotorcycleModelRidingModelID)
            => await MotorcycleModelRidingModesData.IsExistsByID(MotorcycleModelRidingModelID);

        public static async Task<bool> IsExistsByModelIDAndRidingModeID(int MotorcycleModelID, int RidingModeID)
            => await MotorcycleModelRidingModesData.IsExistsByModelIDAndRidingModeID(MotorcycleModelID, RidingModeID);

    }
}
