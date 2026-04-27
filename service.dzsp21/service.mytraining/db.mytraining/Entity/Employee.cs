using System;

namespace db.mytraining.Entity
{
    public class Employee
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string AnnexId { get; set; }
        public string AnnexNo { get; set; }
        public string AnnexName { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string PLCId { get; set; }
        public string PLCCode { get; set; }
        public string PLCName { get; set; }
        public string SupervisorId { get; set; }
        public string SupervisorName { get; set; }
        public string Class { get; set; }
        public string StatusId { get; set; }

        public string Contact { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string SecondaryEmail { get; set; }
        public string SecondaryEmailNotify { get; set; }
        public string Organization { get; set; }
        public DateTime? OriginalHireDate { get; set; }
    }
}
