using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class UpdateRoleRequestModel
    {
        [Required]
        public int RoleId { get; set; }
        [Required]
        public string RoleName { get; set; }
        [Required]
        public int AppId { get; set; }
        public string RoleDescription { get; set; }
        [Required]
        public int Status { get; set; }
        public bool SendNotification { get; set; }
        public List<UpsertModuleRoleRequestModel> RoleModules { get; set; }
    }
    public class UpdateRoleResponseModel
    {
        public bool Success { get; set; }
    }
    public class GetAssignedUserResponseModel
    {
        public bool Success { get; set; }
        public int Assigned { get; set; }
    }
}
