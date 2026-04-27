using component.common.model.EPortal.Entity;

using model.mytraining;
using System;
using System.Threading.Tasks;

namespace engine.mytraining.Interface
{
    public interface IEmployeeEngine
    {
        Task<GetEmployeeFilterResponseModel> GetFilterAsync(GetEmployeeFilterModel model);
        Task<GetEmployeeResponseModel> GetAllAsync(GetEmployeeRequestModel model);

        Task<ViewEmployeeModel> GetByIdAsync(string employeeId);

        Task<GetEmployeeCourseFilterResponseModel> GetCurrentRecordFilterAsync(string employeeId);
        Task<GetEmployeeCourseResponseModel> GetAllCurrentRecordsAsync(GetEmployeeCourseRequestModel model);

        Task<GetEmployeeCourseFilterResponseModel> GetArchivedRecordFilterAsync(string employeeId);
        Task<GetEmployeeCourseResponseModel> GetAllArchivedAsync(GetEmployeeCourseRequestModel model);

        Task<GetEmployeeScheduleResponseModel> GetAllScheduleAsync(GetEmployeeScheduleRequestModel model);

        Task<bool> DeleteAsync(string courseEmployeeId, int type);
        Task<DownloadFileResponseModel> DownloadFile(FileInfoModel model, string filePath, string courseEmployeeId, int type);
        Task<AddUpdateCourseEmployeeResponseModel> AddUpdateCourseEmployeeAsync(AddUpdateCourseEmployeeRequestModel model, EmailTemplateModel emailTemplate, bool isSystemGenerate);
        Task<GenerateCertificateResponseModel> GenerateCertificate(GenerateCertificateRequestModel model);
        string CreateCertificateFile(string certificateHtml, string employeeName, string courseFullName, DateTime scheduledDate, string location, string trainer);
    }
}
