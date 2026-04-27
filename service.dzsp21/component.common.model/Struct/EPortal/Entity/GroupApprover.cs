using System;
using System.Text.Json.Serialization;

namespace component.common.model.EPortal.Entity
{
    public class GroupApprover
    {
        public string GroupKey { get; set; }
        public string GroupName { get; set; }
        public string GroupType { get; set; }
        public int Users { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
    }
    public class GroupUsers
    {
        public string EmployeeId { get; set; }
        [JsonIgnore]
        public string FirstName { get; set; }
        [JsonIgnore]
        public string LastName { get; set; }
        [JsonIgnore]
        public string AnnexKey { get; set; }
        [JsonIgnore]
        public string DepartmentKey { get; set; }
        [JsonIgnore]
        public string PrimaryEmail { get; set; }
        [JsonIgnore]
        public string SecondaryEmail { get; set; }
        [JsonIgnore]
        public string SecondaryEmailNotify { get; set; }
        [JsonIgnore]
        public string GroupKey { get; set; }
    }
    public class GroupUserAnnex
    {
        public string AnnexKey { get; set; }
        //public string Annex { get; set; }
    }
    public class GroupUserDepartments
    {
        public string DepartmentKey { get; set; }
        // public string Department { get; set; }
    }
}
