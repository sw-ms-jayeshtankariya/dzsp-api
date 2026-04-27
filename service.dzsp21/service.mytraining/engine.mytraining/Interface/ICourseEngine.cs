using model.mytraining;

using System.Threading.Tasks;

namespace engine.mytraining.Interface
{
    public interface ICourseEngine
    {
        Task<AddUpdateCourseResponseModel> AddAsync(AddUpdateCourseRequestModel model);
        Task<AddUpdateCourseResponseModel> UpdateAsync(AddUpdateCourseRequestModel model);
        Task<ViewCourseModel> GetAsync(string courseId);
        Task<GetCourseResponseModel> GetAllAsync(GetCourseRequestModel model);
        Task<GetCourseFilterResponseModel> GetFilterAsync();
        Task<GetCourseProviderResponseModel> GetAllProviderAsync(GetCourseProviderRequestModel model);
        Task<GetCourseEmployeeResponseModel> GetAllCourseEmployeeAsync(GetCourseEmployeeRequestModel model);
    }
}
