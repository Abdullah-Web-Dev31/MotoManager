using MotoManager.DAL;
using MotoManager.DAL.DTOs.Statusdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class Statuses
    {

        public int StatusID { get; set; }

        public string StatusName { get; set; }

        private Statuses(StatusDTO statusDTO)
        {
            StatusID = statusDTO.StatusID;
            StatusName = statusDTO.StatusName;
        }

        public enum enStatus
        {
            Available = 1,
            Reserved = 2,
            Rented = 3,
            UnderMaintenance = 4,
            Sold = 5,
            Inactive = 6
        }


        public static async Task<List<StatusDTO>> GetAllStatuses()
        {
            return await StatusesData.GetAllStatuses();
        }


        public static async Task<Statuses?> Find(int StatusID)
        {
          var status = await StatusesData.GetStatusByID(StatusID);

            if (status != null)
                {
                    return new Statuses(status);
                }
                else
                {
                    return null;
            }

        }


        public static async Task<bool> IsStatusByIDExists(int StatusID)
        {
            return await StatusesData.IsStatusByIDExists(StatusID);
        }
    }
}
