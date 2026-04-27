using db.portal.Entity;

using model.portal;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IFormEngineData
    {
        Task<GetFormEngineResponseModel> GetAllAsync(GetFormEngineRequestModel model);
        Task<ViewFormEngineModel> GetFormDetailById(string formKey);
        Task<FormEngineModel> GetFormDetailByFormNumber(string formNumber);
        Task<ViewFormContentModel> GetFormContentById(string formKey);
        Task<ViewFormApproversModel> GetFormApproversById(string formKey);
        Task<string> UpsertFormDetails(AddUpdateFormDetailRequestModel model, string userId);
        Task<int> UpsertFormContent(AddUpdateFormContentRequestModel model, string userId);
        Task<int> UpsertFormApprovers(AddUpdateFormApproversRequestModel model, string userId);
        Task<string> CreateFormEngineDuplicate(string formKey, string userId);
        Task<List<ViewFormEngineModel>> GetFormDetailByGroupId(string groupKey);
    }
}
