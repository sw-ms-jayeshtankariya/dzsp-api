using System;

namespace model.portal
{
    public class JobHistory
    {
        public int Id { get; set; }
        public string Job_Name { get; set; }
        public DateTime? Execution_Date { get; set; }
        public string Job_Status { get; set; }
        public string Error_Description { get; set; }
    }
}
