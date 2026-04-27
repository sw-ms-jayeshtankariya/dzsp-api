using model.portal;

using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IGroupApproverEngine
    {
        Task<GetGroupApproverResponseModel> GetAllAsync(GetGroupApproverRequestModel model);
        Task<ViewGroupApproverModel> GetAsync(string id);
        Task<AddGroupApproverResponseModel> AddAsync(AddGroupApproverRequestModel model);
        Task<UpdateGroupApproverResponseModel> UpdateAsync(UpdateGroupApproverRequestModel model);
        Task<UpdateGroupApproverResponseModel> DeleteAsync(string id);
    }
}
