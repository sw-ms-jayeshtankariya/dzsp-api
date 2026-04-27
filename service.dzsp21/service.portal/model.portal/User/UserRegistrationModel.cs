using component.common.model;

using System;
using System.ComponentModel.DataAnnotations;

using static component.helper.EnumHelper;

namespace model.portal
{
    public class UserRegistrationRequestModel
    {
        [Required]
        public string EmployeeId { get; set; }
        [Required]
        public string YearOfBirth { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Annex { get; set; }
        public string Password { get; set; }
        [Required]
        public string PhoneNumberType { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        public string Thumbprint { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string IssuerName { get; set; }
    }

    public class UserRegistrationResponseModel
    {
        public UserRegistrationResponseModel()
        {
            Success = false;
            Status = (int)AccountStatus.NotFound;
        }
        public int Status { get; set; }
        public bool Success { get; set; }
        public ViewUserModel User { get; set; }
    }

    public class UpdatePKIRequestModel
    {
        [Required]
        public string Thumbprint { get; set; }
        [Required]
        public DateTime? ExpirationDate { get; set; }
        [Required]
        public string IssuerName { get; set; }
    }
}
