using model.portal;

using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IPLCData
    {
        Task<GetPLCResponseModel> GetAllAsync(GetPLCRequestModel model);
    }
}
