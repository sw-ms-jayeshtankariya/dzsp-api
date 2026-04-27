using db.mytraining.Entity;

using model.mytraining;
using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IEmployeeData
    {
        Task<GetEmployeeFilterResponseModel> GetFilterAsync(GetEmployeeFilterModel model);
        Task<GetEmployeeResponseModel> GetAllAsync(GetEmployeeRequestModel model);

        Task<ViewEmployeeModel> GetEmployeeDetailById(string employeeId);

        Task<GetEmployeeCourseFilterResponseModel> GetCurrentRecordFilterAsync(string employeeId);
        Task<GetEmployeeCourseResponseModel> GetAllCurrentRecordsAsync(GetEmployeeCourseRequestModel model);

        Task<GetEmployeeCourseFilterResponseModel> GetArchivedRecordFilterAsync(string employeeId);
        Task<GetEmployeeCourseResponseModel> GetAllArchivedRecordsAsync(GetEmployeeCourseRequestModel model);
        Task<GetEmployeeScheduleResponseModel> GetAllScheduleRecordsAsync(GetEmployeeScheduleRequestModel model);
        Task<EmployeeCourse> GetByIdAsync(string recordId, int type);
        Task<bool> DeleteAsync(string recordId, string userId);
    }
}
