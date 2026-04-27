using System;

namespace db.portal.Entity
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string EmplName { get; set; }
        public int AppId { get; set; }
        public string AppName { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string Action { get; set; }
        public DateTime? LogDate { get; set; }
    }
}
