using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.DAL.DTOs.ContentTypesdto
{
    public class ContentTypesDTO
    {

        public int ContentTypeID { get; set; }
        public string ContentTypeName { get; set; }

        public ContentTypesDTO(int contentTypeID, string contentTypeName)
        {
            ContentTypeID = contentTypeID;
            ContentTypeName = contentTypeName;
        }
    }
}
