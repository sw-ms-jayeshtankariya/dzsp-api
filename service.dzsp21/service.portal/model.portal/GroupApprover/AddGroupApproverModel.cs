using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class AddGroupApproverRequestModel
    {
        [Required]
        public string GroupName { get; set; }
        [Required]
        public string GroupType { get; set; }
        public List<string> Approvers { get; set; }
    }
    public class AddGroupApproverResponseModel
    {
        public bool Success { get; set; }
    }
}
