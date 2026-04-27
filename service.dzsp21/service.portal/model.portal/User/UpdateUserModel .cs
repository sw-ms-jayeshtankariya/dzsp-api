using component.common.model;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class UpdateUserRequestModel
    {
        [Required]
        public string EmployeeId { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string PhoneNumberType { get; set; }
        [Required]
        public string PrimaryEmail { get; set; }
        public string SecondaryEmail { get; set; }
        [Required]
        public int Status { get; set; }
        public List<EmployeeRoleRequestModel> Roles { get; set; }
    }

    public class UpdateUserResponseModel
    {
        public bool Success { get; set; }
    }
}
