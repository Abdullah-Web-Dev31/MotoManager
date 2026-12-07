using MotoManager.DAL;
using MotoManager.DAL.DTOs.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MotoManager.BLL
{
    public class Models
    {
        public int ModelID { get; set; }
        public string ModelName { get; set; }

        public enum enMode { AddMew, UpdateMode };

        public enMode _Mode = enMode.UpdateMode;

        public ModelsDTO ModelDTO { get { return new ModelsDTO(this.ModelID, this.ModelName); } }

        public Models(ModelsDTO model, enMode enMode = enMode.AddMew)
        {
            this.ModelID = model.ModelID;
            this.ModelName = model.ModelName;
            this._Mode = enMode;
        }

        private Models(ModelsDTO model)
        {
            this.ModelID = model.ModelID;
            this.ModelName = model.ModelName;
            this._Mode = enMode.UpdateMode;
        }
        public static async Task<Models?> Find(int ModelID)
        {
            ModelsDTO model = await ModelsData.GetModelByID(ModelID);

            if (model != null)
            {
                return new Models(model);
            }
            return null;
        }

        public static async Task<Models?> Find(string ModelName)
        {
            ModelsDTO model = await ModelsData.GetModelByName(ModelName);

            if (model != null)
            {
                return new Models(model);
            }
            return null;
        }

        public static async Task<bool> IsModelExistsByID(int ModelID)
       => await ModelsData.IsModelExistsByID(ModelID);

        public static async Task<bool> IsModelExistsByName(string ModelName)
        => await ModelsData.IsModelExistsByName(ModelName);

        private async Task<bool> _Update()
        {
            return await ModelsData.Update(this.ModelDTO);
        }

        public static async Task<bool> Delete(int ModelID)
        => await ModelsData.Delete(ModelID);

        public static async Task<List<ModelsDTO>> GetAllModels()
        => await ModelsData.GetAllModela();

        public static async Task<List<string>> GetAllModelsOnlyNames()
        => await ModelsData.GetAllModelsOnlyNames();

        private async Task<bool> _AddNew()
        {
            this.ModelID = await ModelsData.AddNew(this.ModelName);

            return this.ModelID != -1;
        }

        public async Task<bool> Save()
        {
            return (_Mode == enMode.AddMew ? await _AddNew() : await _Update());
        }
    }
}
