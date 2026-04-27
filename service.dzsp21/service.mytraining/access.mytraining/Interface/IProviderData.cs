using db.mytraining.Entity;

using model.mytraining;

using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IProviderData
    {
        Task<int> AddAsync(Provider provider);
        Task<int> UpdateAsync(Provider provider);
        Task<GetProviderFilterResponseModel> GetFilterAsync();
        Task<GetProviderResponseModel> GetAllAsync(GetProviderRequestModel model);
        Task<GetProviderResponseModel> GetAllProvidersAsync(GetProviderRequestModel model);
        Task<Provider> GetByIdAsync(string providerId);
        Task<int> DeleteAsync(string providerId);
        Task<Provider> GetByCodeAsync(string providerCode);
        Task<int> GetCourseCountAsync(string providerId);
        Task<int> GetEmployeeCountAsync(string providerId);

        Task<GetProviderEmployeeResponseModel> GetAllEmployeeAsync(GetProviderEmployeeRequestModel model);
        Task<int> AddEmployeeAsync(AddProviderEmployeeRequestModel model, string createdBy);
        Task<ProviderEmployee> GetEmployeeAsync(string providerId, string employeeId);
        Task<int> DeleteEmployeeAsync(string providerId, string employeeId);
    }
}
