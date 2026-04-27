using System;

namespace db.portal.Entity
{
    public class FormEngineModel
    {
        public string FormKey { get; set; }
        public string FormName { get; set; }
        public string FormNumber { get; set; }
        public int FormType { get; set; }
        public string MisId { get; set; }
        public int IsPublic { get; set; }
        public int Version { get; set; }
        public int AppId { get; set; }
        public string AppName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
        public int PendingRequests { get; set; }
    }
}
