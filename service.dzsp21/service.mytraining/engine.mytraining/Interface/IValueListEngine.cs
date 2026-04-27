using model.mytraining;

using System.Threading.Tasks;

namespace engine.mytraining.Interface
{
    public interface IValueListEngine
    {
        Task<GetValueListResponseModel> GetAllAsync(GetValueListRequestModel model);
        Task<GetValueListResponseModel> GetAllByListNameAsync(string listName);
    }
}
