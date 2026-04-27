using model.portal;

using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IDepartmentData
    {
        Task<GetDepartmentResponseModel> GetAllAsync(GetDepartmentRequestModel model);
    }
}
