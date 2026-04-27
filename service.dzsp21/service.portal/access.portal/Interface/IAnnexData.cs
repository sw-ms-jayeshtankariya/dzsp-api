using model.portal;

using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IAnnexData
    {
        Task<GetAnnexResponseModel> GetAllAsync(GetAnnexRequestModel model);
    }
}
