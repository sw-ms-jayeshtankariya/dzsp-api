using System;

namespace model.portal
{
    public class ViewRoleModuleModel
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int AppId { get; set; }
        public string AppName { get; set; }
        public int IsView { get; set; }
        public bool ViewDisabled { get; set; }
        public int IsAdd { get; set; }
        public bool AddDisabled { get; set; }
        public int IsEdit { get; set; }
        public bool EditDisabled { get; set; }
        public int IsDelete { get; set; }
        public bool DeleteDisabled { get; set; }
        public bool IsEditable { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
    }
}
