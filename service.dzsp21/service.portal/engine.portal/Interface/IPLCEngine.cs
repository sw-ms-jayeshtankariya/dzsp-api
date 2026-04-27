using model.portal;

using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IPLCEngine
    {
        Task<GetPLCResponseModel> GetAllAsync(GetPLCRequestModel model);
    }
}
