using db.mytraining.Entity;

using model.mytraining;

using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IMaterialData
    {
        Task<Material> AddAsync(AddMaterialRequestModel model);
        Task<GetMaterialResponseModel> GetAllAsync(GetMaterialRequestModel model);
        Task<Material> GetByIdAsync(string materailId);
    }
}
