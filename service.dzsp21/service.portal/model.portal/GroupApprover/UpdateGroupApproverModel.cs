using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class UpdateGroupApproverRequestModel
    {
        [Required]
        public string GroupKey { get; set; }
        [Required]
        public string GroupName { get; set; }
        [Required]
        public string GroupType { get; set; }
        public List<string> Approvers { get; set; }
    }
    public class UpdateGroupApproverResponseModel
    {
        public bool Success { get; set; }
    }
}
