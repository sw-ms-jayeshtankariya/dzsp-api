using model.mytraining;

using System.Threading.Tasks;

namespace engine.mytraining.Interface
{
    public interface IProviderEngine
    {
        Task<AddUpdateProviderResponseModel> AddAsync(AddUpdateProviderRequestModel model);
        Task<AddUpdateProviderResponseModel> UpdateAsync(AddUpdateProviderRequestModel model);
        Task<bool> DeleteAsync(string providerId);
        Task<ViewProviderModel> GetAsync(string providerId);
        Task<GetProviderResponseModel> GetAllAsync(GetProviderRequestModel model);
        Task<GetProviderFilterResponseModel> GetFilterAsync();

        Task<GetProviderEmployeeResponseModel> GetAllEmployeeAsync(GetProviderEmployeeRequestModel model);
        Task<AddProviderEmployeeResponseModel> AddEmployeeAsync(AddProviderEmployeeRequestModel model);
        Task<ViewProviderEmployeeModel> GetEmployeeAsync(string providerId, string employeeId);
        Task<bool> DeleteEmployeeAsync(string providerEmployeeId);
    }
}
