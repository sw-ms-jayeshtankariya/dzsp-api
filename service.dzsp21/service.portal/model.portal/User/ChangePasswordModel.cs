using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class ChangePasswordRequestModel
    {
        [Required]
        public string CurrentPassword { get; set; }
        [Required]
        public string NewPassword { get; set; }
        [Required]
        public string ConfirmPassword { get; set; }

    }
    public class ChangePasswordResponseModel
    {
        public bool Success { get; set; }
    }
}
