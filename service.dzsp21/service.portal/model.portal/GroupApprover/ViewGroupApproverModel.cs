using System;
using System.Collections.Generic;

namespace model.portal
{
    public class ViewGroupApproverModel
    {
        public string GroupKey { get; set; }
        public string GroupName { get; set; }
        public string GroupType { get; set; }
        public int Users { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
        public List<string> Approvers { get; set; }
        public List<string> Annexes { get; set; }
        public List<string> Departments { get; set; }
    }
}
