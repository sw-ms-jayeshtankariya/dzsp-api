using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class UpdateUserProfileRequestModel
    {
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string PhoneNumberType { get; set; }
        [Required]
        public string PrimaryEmail { get; set; }
        public string SecondaryEmail { get; set; }
        public bool SecondaryEmailNotify { get; set; }
    }
    public class UpdateUserProfileResponseModel
    {
        public bool Success { get; set; }
    }
}
