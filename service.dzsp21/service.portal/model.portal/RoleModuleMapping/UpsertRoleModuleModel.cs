using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class UpsertModuleRoleRequestModel
    {
        [Required]
        public int ModuleId { get; set; }
        [Required]
        public int IsView { get; set; }
        [Required]
        public int IsAdd { get; set; }
        [Required]
        public int IsEdit { get; set; }
        [Required]
        public int IsDelete { get; set; }
    }
    public class UpsertRoleModuleResponseModel
    {
        public bool Success { get; set; }
    }
}
