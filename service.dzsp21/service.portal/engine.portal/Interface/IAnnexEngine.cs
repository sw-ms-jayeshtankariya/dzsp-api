using model.portal;

using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IAnnexEngine
    {
        Task<GetAnnexResponseModel> GetAllAsync(GetAnnexRequestModel model);
    }
}
