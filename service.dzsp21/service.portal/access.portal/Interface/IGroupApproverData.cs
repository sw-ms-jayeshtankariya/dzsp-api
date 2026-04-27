using component.common.model.EPortal.Entity;

using model.portal;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IGroupApproverData
    {
        Task<GetGroupApproverResponseModel> GetAllAsync(GetGroupApproverRequestModel model);
        Task<(List<GroupApprover>, List<GroupUsers>)> GetByIdAsync(List<string> groupIds);
        Task<GroupApprover> GetByNameAsync(string groupName);
        Task<string> AddAsync(GroupApprover groupApprover);
        Task<int> UpdateAsync(GroupApprover groupApprover);
        Task<int> AddGroupUsersAsync(string groupKey, List<string> employeeIds);
        Task<int> DeleteAsync(string grpKey, string modifiedBy);

    }
}
