using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.Models
{
    public class ModelsDTO
    {
        public int ModelID { get; set; }
        public string ModelName { get; set; }

        public ModelsDTO(int modelid, string modelname)
        {
            ModelID = modelid;
            ModelName = modelname;


        }
    }
}
