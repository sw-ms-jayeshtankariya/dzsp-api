using System.Collections.Generic;

namespace component.common.model
{
    public class RoleModel
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int IsDefault { get; set; }
        public List<RoleModuleMappingModel> Modules { get; set; }
    }
}