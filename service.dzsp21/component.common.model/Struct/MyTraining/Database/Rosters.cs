namespace component.common.model.Struct.MyTraining.Database
{
    public struct Rosters
    {
        public class Parameters
        {
            public const string ROSTER_ID = "rosKey";
            public const string SCHEDULE_ID = "cscKey";
            public const string EMPLOYEE_ID = "emplID";
            public const string EMPLOYEE_NAME = "rosName";
            public const string EMPLOYEE_EMAIL = "rosEmail";
            public const string EMPLOYEE_PHONE = "rosPhone";
            public const string INSERTED_BY = "insertBy";
            public const string STATUS_ID = "rosStatus";
            public const string NOTIFY_EMAIL = "rosNotifyEmail";
            public const string RESULT_OUT_PARAM = "bool";

            public const string ANNEX_KEY = "anxKey";
            public const string DEP_KEY = "depKey";

            public const string ROSTER_REF_CURSOR = "cvRoster";
            public const string EMPLOYEE_REF_CURSOR = "pempListCursor";
        }
        public class SearchKeys
        {

        }
        public class Status
        {
            public const string SCHEDULE = "Schedule";
            public const string CANCELLED = "Cancelled";
            public const string MISSED = "Missed";
            public const string ATTENDED = "Attended";
        }
        public class Columns
        {
            public const string ROSTER_ID = "ROS_KEY";
            public const string SCHEDULE_ID = "CSC_KEY";
            public const string EMPLOYEE_ID = "EMPL_ID";
            public const string EMPLOYEE_NAME = "LAST_FIRST_NAME";
            public const string EMPLOYEE_EMAIL = "ROS_EMAIL";
            public const string EMPLOYEE_SECOND_EMAIL = "ROS_SECOND_EMAIL";
            public const string EMPLOYEE_PHONE = "PRIMARY_PHONE";
            public const string PLC_ID = "PLC_KEY";
            public const string PLC_CODE = "PLC_CODE";
            public const string PLC_NAME = "PLC_DESCRIPTION";
            public const string ANNEX_ID = "ANX_KEY";
            public const string ANNEX_NO = "ANX_NO";
            public const string ANNEX_NAME = "ANX_DESCRIPTION";
            public const string DEPARTMENT_ID = "DEP_KEY";
            public const string DEPARTMENT_NAME = "DEP_DESCRIPTION";
            public const string STATUS_ID = "ROS_STATUS";
            public const string STATUS = "STATUS_VLL_VALUE";
            public const string ROSTER_DATE = "ROS_CREATED";

            public const string COURSE_EMPLOYEE_ID = "ECR_KEY";
            public const string COURSE_EXPIRY_DATE = "CRS_EXPDATE";

            public const string NOTIFY_EMAIL = "NOTIFY_EMAIL";
        }
        public class Fields
        {
            public const string ROSTER_ID = "RosterId";
            public const string SCHEDULE_ID = "ScheduleId";
            public const string EMPLOYEE_ID = "EmployeeID";
            public const string EMPLOYEE_NAME = "EmployeeName";
            public const string EMPLOYEE_EMAIL = "EmployeeEmail";
            public const string EMPLOYEE_PHONE = "EmployeePhone";
            public const string LAST_MODIFIED_BY = "LastModifiedBy";
            public const string STATUS_ID = "StatusId";
            public const string STATUS = "Status";
            public const string ANNEX_NAME = "AnnexName";
            public const string DEPARTMENT_NAME = "DepartmentName";
            public const string PLC_NAME = "PLCName";
            public const string ROSTER_DATE = "RosterDate";
        }
        public struct StoredProcedures
        {
            public const string SP_INSERT_ROSTER = "tracking.Course_Utilities.insert_crsRoster";//(emplID  IN VARCHAR2, rosStatus IN VARCHAR2, cscKey IN VARCHAR2, rosName IN VARCHAR2, bool OUT VARCHAR2, rosEmail IN VARCHAR2,rosPhone IN VARCHAR2, insertBy IN VARCHAR2);
            public const string SP_UPDATE_ROSTER = "tracking.Course_Utilities.update_crsRoster";//(rosKey IN VARCHAR2, rosStatus IN VARCHAR2,  rosEmail IN VARCHAR2,  rosName IN VARCHAR2,  rosPhone IN VARCHAR2);
            public const string SP_UPDATE_ROSTER_STATUS = "tracking.Course_Utilities.update_crsRosterStatus";//(rosKey IN VARCHAR2, rosStatus IN VARCHAR2,  rosEmail IN VARCHAR2,  rosName IN VARCHAR2,  rosPhone IN VARCHAR2);
            public const string SP_GET_ROSTERS = "tracking.Course_Utilities.GET_ROSTERRECORD"; //(cscKey IN VARCHAR2, cvRoster OUT ROSTERCURSOR)
            public const string SP_GET_ROSTER = "tracking.Course_Utilities.GET_ROSTERRECORD"; //(cvRoster OUT ROSTERCURSOR, RosKey IN VARCHAR2)
            public const string SP_DELETE_ROSTER = "tracking.Course_Utilities.delete_CrsRoster";//(rosKey IN VARCHAR2);
            public const string SP_GET_EMPLOYEE_FOR_ROSTER = "tracking.Employee_Utilities.get_EmployeeListForRoster";
            public const string SP_UPDATE_ROSTER_EMAIL_NOTIFY = "tracking.Course_Utilities.update_crsRosterNotifyEmail";//(rosKey IN VARCHAR2, rosNotifyEmail IN VARCHAR2);
        }
    }
}
