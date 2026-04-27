using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace component.helper
{
    public static class EnumHelper
    {
        public enum FileExtension
        {
            pdf,
            doc,
            docx
        }

        public enum AccountStatus
        {
            NotFound = 0,
            Active = 1,
            InActive = 2,
            Locked = 3,
            Terminated = 4,
        }

        public static string GetAccountStatus(int status)
        {
            string accountStatus = "NOTFOUND";
            switch (status)
            {
                case 1:
                    accountStatus = "ACTIVE";
                    break;
                case 2:
                    accountStatus = "INACTIVE";
                    break;
                case 3:
                    accountStatus = "LOCKED";
                    break;
                case 4:
                    accountStatus = "TERMINATED";
                    break;
            }
            return accountStatus;
        }
        public static AccountStatus GetAccountStatus(string status)
        {
            AccountStatus accountStatus = AccountStatus.Active;
            switch (status.ToLower())
            {
                case "inactive":
                case "2":
                    accountStatus = AccountStatus.InActive;
                    break;
                case "locked":
                case "3":
                    accountStatus = AccountStatus.Locked;
                    break;
                case "terminated":
                case "4":
                    accountStatus = AccountStatus.Terminated;
                    break;
            }
            return accountStatus;
        }

        public enum ProviderType
        {
            Internal = 1,
            External = 2,
        }

        public enum EPortalRolesEnum
        {
            Admin = 1,
            Employee = 2
        }

        public enum MyTrainingRolesEnum
        {
            Admin = 3,
            Employee = 4
        }

        public enum ModuleEnum
        {
            [Description("User Management")]
            UserManagement = 1,
            [Description("Role Management")]
            RoleManagement = 2,
            [Description("Form Engine")]
            FormEngine = 3,
            [Description("Audit Logs")]
            AuditLogs = 4,
            [Description("Provider Management")]
            ProviderManagement = 5,
            [Description("Course Management")]
            CourseManagement = 6,
            [Description("Schedule Management")]
            ScheduleManagement = 7,
            [Description("Roster Management")]
            RosterManagement = 8,
            [Description("Groups of Approvers")]
            GroupsOfApprovers = 9,
            //[Description("Portal App Form")]
            //PortalAppForm = 10,
            //[Description("Other Forms")]
            //OtherForms = 11,
            [Description("PLC & Job Descriptions")]
            PLCJobDescriptions = 10,
            [Description("Employee Record")]
            EmployeeRecord = 11,
        }
        public enum ApplicationEnum
        {
            [Description("EPORTAL")]
            Eportal = 1,
            [Description("MY TRAINING")]
            MyTraining = 2
        }

        public enum ActionEnum
        {
            Add = 1,
            Edit = 2,
            Delete = 3
        }
        public enum EmployeeRecordEnum
        {
            [Description("Current")]
            Current = 0,
            [Description("Archived")]
            Archived = 1
        }
        public static string GetEnumDescription(Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());

            DescriptionAttribute[] attributes = fi.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

            if (attributes != null && attributes.Any())
            {
                return attributes.First().Description;
            }

            return value.ToString();
        }
    }
}
