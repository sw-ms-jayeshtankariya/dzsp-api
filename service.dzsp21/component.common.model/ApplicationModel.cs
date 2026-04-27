using System.Collections.Generic;

namespace component.common.model
{
    public class ApplicationModel
    {
        public int AppId { get; set; }
        public string AppName { get; set; }
        public List<RoleModuleMappingModel> Modules { get; set; }
        public List<string> Departments { get; set; }
        public bool IsAdmin { get; set; }
    }

    public class PermisssionModel
    {
        public int AppId { get; set; }
        public int ModuleId { get; set; }
        public int IsView { get; set; }
        public int IsAdd { get; set; }
        public int IsEdit { get; set; }
        public int IsDelete { get; set; }
        public bool IsAdmin { get; set; }
    }
}