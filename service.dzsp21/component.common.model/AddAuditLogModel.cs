using System;

namespace component.common.model
{
    public class AddAuditLogModel
    {
        public string EmplName { get; set; }
        public int AppId { get; set; }
        public int ModuleId { get; set; }
        public string Activity { get; set; }
        public DateTime? LogDate { get; set; }
    }

}
