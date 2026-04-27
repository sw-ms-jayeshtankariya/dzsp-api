namespace model.portal
{
    public class ForgotPasswordRequestModel
    {
        public string EmployeeId { get; set; }
        public string Password { get; set; }
        public string CurrentPassword { get; set; }

    }

    public class ForgotPasswordResponseModel
    {
        public string EmployeeId { get; set; }
        public string PrimaryEmail { get; set; }
        public int Status { get; set; }
        public bool Success { get; set; }
    }
}
