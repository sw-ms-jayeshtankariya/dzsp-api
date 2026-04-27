using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace model.portal
{
    public class AddUpdateFormApproversRequestModel
    {
        [Required]
        public string FormKey { get; set; }
        [Required]
        public string MISId { get; set; }
        public List<ApproversRequest> Approvers { get; set; }
    }

    public class ApproversRequest
    {
        public string GroupKey { get; set; }
        public int Action { get; set; }
    }

    public class AddUpdateFormApproversResponseModel
    {
        public bool Success { get; set; }
    }

}
