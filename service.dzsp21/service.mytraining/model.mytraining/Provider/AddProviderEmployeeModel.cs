using System.ComponentModel.DataAnnotations;

namespace model.mytraining
{
    public class AddProviderEmployeeRequestModel
    {
        [Required]
        public string ProviderId { get; set; }
        [Required]
        public string EmployeeId { get; set; }
    }
    public class AddProviderEmployeeResponseModel
    {
        public bool Success { get; set; }
    }
}
