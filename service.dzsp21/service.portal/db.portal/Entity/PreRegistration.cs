using System;

namespace db.portal.Entity
{
    public class PreRegistration
    {
        public string EmployeeId { get; set; }
        public int FailedRegistrationAttempt { get; set; }
        public DateTime? FailedRegistrationAttemptDate { get; set; }

    }
}
