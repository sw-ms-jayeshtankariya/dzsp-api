namespace component.common.model
{
    public class LoginModel
    {
        public string EmployeeId { get; set; }
        public string Password { get; set; }
    }
    public class LogoutModel
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
    }
    public class ForgotPasswordModel
    {
        public string EmployeeId { get; set; }

    }
}
