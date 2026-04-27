using System.Collections.Generic;

namespace model.portal
{
    public class ViewFormApproversModel
    {
        public string FormKey { get; set; }
        public string MISId { get; set; }
        //public List<FormApprovers> FormApprovers { get; set; }

        public List<string> FormApprovers { get; set; }
    }

    public class FormApprovers
    {
        public string GroupKey { get; set; }
        public string GroupName { get; set; }
    }
}
