using System;
namespace component.common.model.EPortal.Entity
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int AppId { get; set; }
        public string RoleDescription { get; set; }
        public int Status { get; set; }
        public string IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
        public int IsDefault { get; set; }
        public bool IsDepartmentBase { get; set; }
        public int IsAdmin { get; set; }
        public int IsAutoAssign { get; set; }
    }
}
