using db.mytraining.Entity;
using model.mytraining;

using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IPLCData
    {
        Task<GetPLCCourseFilterResponseModel> GetCourseFilterAsync(string plcId);
        Task<CoursePLC> GetPLCCourseByIdAsync(string plcCourseId, string plcId, string courseId);
        Task<GetPLCCourseResponseModel> GetAllPLCCourseAsync(GetPLCCourseRequestModel model);
        Task<GetPLCCourseResponseModel> GetAllCourseAsync(string plcId);
        Task<int> AddPLCCourseAsync(string plcId, string courseId);
        Task<bool> DeletePLCCourseAsync(string plcCourseId);
        Task<JobDescription> GetPLCFileByIdAsync(string fileId);
        Task<GetPLCFileResponseModel> GetAllPLCFileAsync(GetPLCFileRequestModel model);
        Task<PLCFileResponseModel> AddPLCFileAsync(AddPLCFileRequestModel model);
    }
}
