namespace component.common.model
{
    public class RoleModuleMappingModel
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int IsView { get; set; }
        public int IsAdd { get; set; }
        public int IsEdit { get; set; }
        public int IsDelete { get; set; }
        public int IsDepartmentBase { get; set; }
    }
}