using System;
using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class AddUserRequsetModel
    {
        [Required]
        public string EmployeeId { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string YearOfBirth { get; set; }
        [Required]
        public string Annex { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string PhoneNumberType { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        public string Thumbprint { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string IssuerName { get; set; }
    }

    public class AddUserResponseModel
    {
        public bool Success { get; set; }
    }
}
