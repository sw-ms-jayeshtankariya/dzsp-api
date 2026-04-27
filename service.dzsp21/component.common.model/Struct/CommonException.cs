namespace component.common.model.Struct
{
    public struct CommonException
    {
        public const string NO_RECORD_FOUND = "NoRecordsFound";
        public const string EMPTY_DETAILS = "EmptyDetails";
        public const string REQUIRED_FIELD = "Required";
        public const string INVALID = "Invalid";
        public const string INVALID_DATA = "InvalidData";
        public const string INVALID_CERTIFICATE = "InvalidCertificate";
        public const string EXPIRED_CERTIFICATE = "ExpiredCertificate";
        public const string ALREADY_EXIST = "AlreadyExist";
        public const string REFERENCE_EXIST = "ReferenceExist";
        public const string UNAUTHORIZED = "Unauthorized";
        public const string INVALID_LENGTH = "InvalidLength";
        public const string INVALID_FORMAT = "InvalidFormat";
        public const string MINIMUM_LENGTH = "MinimumLength";
        public const string FILE_NOT_FOUND = "FileNotFound";
        public const string CANT_DELETE_DEFAULT_ROLE = "CantDeleteDefaultRole";
        public const string CANT_UPDATE_DEFAULT_ROLE = "CantUpdateDefaultRole";
        public const string UNASSIGN_USER_TO_ROLE = "UnAssignUsersToRole";
        public const string INVALID_REQUEST = "InvalidRequest";
        public const string NO_ROSTER_AVAILABLE = "NoRosterAvailable";
        public const string ROSTER_ATTENDANCE = "RosterAttendance";
        public const string ROSTERCOPY_REQUIRED = "RosterCopyRequired";
        public const string CANT_DELETE_ASSIGNED_GROUP = "CantDeleteAssignedGroup";
        public const string CANT_DELETE_EMPLOYEE_CURRENT_COURSE = "CantDeleteEmployeeCurrentCourse";

        public struct Password
        {
            public const string REQUIRE_UPPER_CASE = "RequireUpperCase";
            public const string REQUIRE_LOWER_CASE = "RequireLowerCase";
            public const string REQUIRE_DIGIT = "RequireDigit";
            public const string REQUIRE_SPECIAL_CHARACTER = "RequireSpecialCharacter";
            public const string PASSWORD_MISMATCH = "PasswordMismatch";
            public const string PASSWORD_EXPIRED = "PasswordExpired";

        }
    }
}
