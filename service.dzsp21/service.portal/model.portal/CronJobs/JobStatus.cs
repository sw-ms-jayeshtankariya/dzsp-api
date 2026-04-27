using System;

namespace model.portal
{
    public class JobStatus
    {
        public int Id { get; set; }
        public string Job_Name { get; set; }
        public DateTime? Last_Execution_Date { get; set; }
        public bool Is_Processing { get; set; }
    }
}
