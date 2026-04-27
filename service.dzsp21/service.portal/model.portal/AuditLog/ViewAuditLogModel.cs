using System;

namespace model.portal
{
    public class ViewAuditLogModel
    {
        public int Id { get; set; }
        public string EmplName { get; set; }
        public int AppId { get; set; }
        public string AppName { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string Activity { get; set; }
        public DateTime? LogDate { get; set; }
    }
}
