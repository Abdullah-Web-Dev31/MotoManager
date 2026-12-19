using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.MotorcycleItemImagesdto
{
    public class MotorcycleItemImageCreateDTO
    {

        public byte[] ImageSource { get; set; }
        public int ContentTypeID { get; set; }

        public MotorcycleItemImageCreateDTO()
        {
            ImageSource = null;
            ContentTypeID = -1;
        }

    }
}
