
using System;
using System.Collections.Generic;

namespace component.common.model.EPortal.Entity
{
    public class EmployeeRole
    {
        public string EMPROLE_ID { get; set; }
        public string EMPL_ID { get; set; }
        public int ROLE_ID { get; set; }
        public string ROLE_NAME { get; set; }
        public int APP_ID { get; set; }
        public string APP_NAME { get; set; }
        public DateTime? MODIFIED { get; set; }
        public string MODIFIEDBY { get; set; }
        public DateTime? ASSIGN_DT { get; set; }
        public DateTime? EXPIRE_DT { get; set; }
        public int STATUS { get; set; }
        public List<string> DEP_KEYS { get; set; }

    }
}
