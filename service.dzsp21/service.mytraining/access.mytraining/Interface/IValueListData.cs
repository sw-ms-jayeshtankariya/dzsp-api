using model.mytraining;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IValueListData
    {
        Task<GetValueListResponseModel> GetAllAsync(GetValueListRequestModel model);
        Task<List<ViewValueListModel>> GetAllByListNameAsync(string listName);
    }
}
