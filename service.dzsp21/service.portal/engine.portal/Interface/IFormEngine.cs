using model.portal;
using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IFormEngine
    {
        Task<GetFormEngineResponseModel> GetAllAsync(GetFormEngineRequestModel model);
        Task<ViewFormEngineModel> GetFormDetailById(string formKey);
        Task<ViewFormContentModel> GetFormContentById(string formKey);
        Task<ViewFormApproversModel> GetFormApproversById(string formKey);
        Task<AddUpdateFormDetailResponseModel> UpsertFormDetails(AddUpdateFormDetailRequestModel model);
        Task<AddUpdateFormContentResponseModel> UpsertFormContent(AddUpdateFormContentRequestModel model);
        Task<AddUpdateFormApproversResponseModel> UpsertFormApprovers(AddUpdateFormApproversRequestModel model);
    }
}
