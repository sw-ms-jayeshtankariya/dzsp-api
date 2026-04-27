namespace component.common.model
{
    public class UserModel
    {
        public string EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmployeeName { get { return $"{LastName} {FirstName}"; } }
        public string PrimaryEmail { get; set; }
        public string SecondaryEmail { get; set; }
        //public List<ApplicationModel> Applications { get; set; }
        public bool IsPasswordExpired { get; set; }
        public bool NotifyChangePassword { get; set; }
        public int PasswordReminderDays { get; set; }
        public bool IsPKILogin { get; set; }
    }
}