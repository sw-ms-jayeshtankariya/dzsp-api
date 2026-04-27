namespace model.portal
{
    public class AdminUsersModel
    {
        public string EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PrimaryEmail { get; set; }
        public string SecondaryEmail { get; set; }
        public string SecondaryEmailNotify { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int AppId { get; set; }
        public string AppName { get; set; }
    }
}
