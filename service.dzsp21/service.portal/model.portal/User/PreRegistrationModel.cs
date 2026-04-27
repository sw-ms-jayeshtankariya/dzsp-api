using System;

namespace model.portal
{
    public class PreRegistrationModel
    {
        public string EmployeeId { get; set; }
        public int FailedRegistrationAttempt { get; set; }
        public DateTime? FailedRegistrationAttemptDate { get; set; }
    }


}
