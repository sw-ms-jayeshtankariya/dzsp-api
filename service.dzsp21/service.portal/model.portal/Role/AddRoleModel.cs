using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class AddRoleRequestModel
    {
        [Required]
        public string RoleName { get; set; }
        [Required]
        public int AppId { get; set; }
        public string RoleDescription { get; set; }
        [Required]
        public int Status { get; set; }
        //public string IsDeleted { get; set; }
        public bool SendNotification { get; set; }
        public List<UpsertModuleRoleRequestModel> RoleModules { get; set; }
    }
    public class AddRoleResponseModel
    {
        public bool Success { get; set; }
    }
}
