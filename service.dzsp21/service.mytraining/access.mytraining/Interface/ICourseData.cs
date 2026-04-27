using db.mytraining.Entity;

using model.mytraining;
using System;
using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface ICourseData
    {
        Task<object> AddAsync(AddUpdateCourseRequestModel model, string createdBy, string archive);
        Task<int> UpdateAsync(AddUpdateCourseRequestModel model, string lastModifiedBy, string archive, bool fullUpdate, Course oldCourse);
        Task<GetCourseFilterResponseModel> GetFilterAsync();
        Task<GetCourseResponseModel> GetAllCoursesAsync(GetCourseRequestModel model);
        Task<GetCourseResponseModel> GetAllCoursesByProviderAsync(GetCourseRequestModel model);
        Task<Course> GetByIdAsync(string courseId, bool includeProviderIfNotExist);

        Task<GetCoursePLCResponseModel> GetAllPLCAsync(GetCoursePLCRequestModel model);
        Task<int> AddPLCAsync(AddCoursePLCRequestModel model);
        Task<bool> DeletePLCAsync(string jobPositionIds, string courseId);

        Task<GetCourseProviderResponseModel> GetAllProviderAsync(GetCourseProviderRequestModel model);
        Task<int> AddProviderAsync(AddCourseProviderRequestModel model);
        Task<bool> DeleteProviderAsync(string courseProviderId);
        Task<bool> DeleteProviderAsync(string providerIds, string courseId);

        Task<GetCourseAlternateResponseModel> GetAllAlternateAsync(GetCourseAlternateRequestModel model);
        Task<int> AddAlternateAsync(AddCourseAlternateRequestModel model);
        Task<bool> DeleteAlternateAsync(string alternateIds, string courseId);

        Task<GetCourseEmployeeResponseModel> GetAllCourseEmployeeAsync(GetCourseEmployeeRequestModel model);
        Task<CourseEmployee> GetByCourseEmployeeIdAsync(string courseId, string employeeId, DateTime scheduleDate, string courseEmployeeId);
        Task<AddUpdateCourseEmployeeResponseModel> AddCourseEmployeeAsync(AddUpdateCourseEmployeeRequestModel model);
        Task<AddUpdateCourseEmployeeResponseModel> UpdateCourseEmployeeAsync(AddUpdateCourseEmployeeRequestModel model);
    }
}
