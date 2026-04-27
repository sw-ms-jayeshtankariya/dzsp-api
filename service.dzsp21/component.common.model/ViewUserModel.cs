using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace component.common.model
{
    public class ViewUserModel
    {
        public string EmployeeId { get; set; }
        //public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PrimaryEmail { get; set; }
        public string SecondaryEmail { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneNumberType { get; set; }
        public string Annex { get; set; }
        public string AnnexDesc { get; set; }
        public string Department { get; set; }
        public string JobPosition { get; set; }
        public string SupervisorName { get; set; }
        public string SupervisorEmail { get; set; }
        public string Status { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        [JsonIgnore]
        public DateTime? DateOfBirth { get; set; }
        public string AnnexKey { get; set; }
        public string DepartmentKey { get; set; }
        public bool SecondaryEmailNotify { get; set; }
        //public string FailedRegistrationAttempt { get; set; }
        //public string FailedLoginAttempt { get; set; }
        //public DateTime? LastLogon { get; set; }
        //public DateTime? FailedLoginDate { get; set; }
        public string Thumbprint { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string IssuerName { get; set; }
        public List<GetEmployeeRole> Roles { get; set; }

    }
}
