using MotoManager.DAL.DTOs.ContentTypesdto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class ContentTypes
    {
        public int ContentTypeID { get; set; }
        public string ContentTypeName { get; set; }

        public ContentTypesDTO ContentTypesDTO { get { return new ContentTypesDTO(this.ContentTypeID, ContentTypeName); } }
 
        private ContentTypes(ContentTypesDTO typesDTO)
        {
            this.ContentTypeID = typesDTO.ContentTypeID;
            this.ContentTypeName = typesDTO.ContentTypeName;
        }

        public static async Task<List<ContentTypesDTO>> GetAllContentTypes()
        => await DAL.ContentTypesData.GetAllContentTypes();

        public static async Task<ContentTypes?> Find(int ContentTypeID)
        {
            var contentTypeDTO = await DAL.ContentTypesData.GetContentTypeByID(ContentTypeID);
            if (contentTypeDTO != null)
            {
                return new ContentTypes(contentTypeDTO);
            }
            return null;
        }


        public static async Task<ContentTypes?> Find(string ContentTypeName)
        {
            var contentTypeDTO = await DAL.ContentTypesData.GetContentTypeByName(ContentTypeName);
            if (contentTypeDTO != null)
            {
                return new ContentTypes(contentTypeDTO);
            }
            return null;
        }




    }
}
