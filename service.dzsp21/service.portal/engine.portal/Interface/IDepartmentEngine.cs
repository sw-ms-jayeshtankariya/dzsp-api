using model.portal;

using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IDepartmentEngine
    {
        Task<GetDepartmentResponseModel> GetAllAsync(GetDepartmentRequestModel model);
    }
}
