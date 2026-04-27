
namespace component.common.model.Struct.MyTraining.Database
{
    public struct Schedules
    {
        public class Parameters
        {
            public const string SCHEDULE_ID = "cscKey";
            public const string SCHEDULE_COURSE_ID = "crsKey";
            public const string SCHEDULE_DATE = "cscDate";
            public const string SCHEDULE_TIME = "cscTime";
            public const string SCHEDULE_LOCATION = "cscLocation";
            public const string SCHEDULE_TRAINERS = "cscTrainers";
            public const string SCHEDULE_CAPACITY = "cscCapacity";
            public const string SCHEDULE_STATUS_ID = "cscStatus";
            public const string SCHEDULE_NOTES = "cscNotes";
            public const string SCHEDULE_PROVIDERID = "pprvkey";

            public const string SCHEDULE_REF_CURSOR = "cvList";
            public const string SCHEDULE_FILTERS_REF_CURSOR = "cvScheduleFilter";

        }
        public class Filters
        {
            public const string PROVIDER_IDS = "providerIds";
            public const string COURSE_IDS = "courseIds";
            public const string STATUS_IDS = "statusIds";
            public const string MIN_CAPACITY = "minCapacity";
            public const string MAX_CAPACITY = "maxCapacity";
            public const string MIN_AVAILABLE_SEATS = "minAvailableSeats";
            public const string MAX_AVAILABLE_SEATS = "maxAvailableSeats";
            public const string START_DATE = "startDate";
            public const string END_DATE = "endDate";
            public const string SCHEDULED_DATES = "scheduledDates";
            public const string COURSE_CODES = "courseCodes";
            public const string COURSE_NAMES = "courseNames";
            public const string NOTES = "notes";
            public const string LOCATION = "location";
            public const string TRAINERS = "trainers";
            public const string PROVIDERS = "providers";
        }
        public class Status
        {
            public const string SCHEDULE = "Schedule";
            public const string COMPLETE = "Complete";
            public const string CANCELLED = "Cancelled";
        }
        public class Columns
        {
            public const string SCHEDULE_ID = "CSC_KEY";
            public const string COURSE_ID = "CRS_KEY";
            public const string COURSE_CODE = "CRS_CODE";
            public const string COURSE_NAME = "CRS_DESCRIPTION";
            public const string COURSE_TYPE = "CRS_TYPE";
            public const string SCHEDULE_DATE = "CSC_DATE";
            public const string SCHEDULE_TIME = "CSC_TIME";
            public const string SCHEDULE_LOCATION = "CSC_LOCATION";
            public const string SCHEDULE_STATUS = "STATUS_VLL_VALUE";
            public const string SCHEDULE_STATUS_ID = "CSC_STATUS";
            public const string SCHEDULE_AVAILABLE_SEATS = "CSC_SEATS_AVAIL";
            public const string SCHEDULE_CAPACITY = "CSC_CAPACITY";
            public const string SCHEDULE_TRAINERS = "CSC_TRAINERS";
            public const string SCHEDULE_PROVIDER_ID = "PRV_KEY";
            public const string SCHEDULE_PROVIDER_CODE = "PRV_CODE";
            public const string SCHEDULE_PROVIDER_NAME = "PRV_DESCRIPTION";
            public const string SCHEDULE_NOTES = "CSC_NOTES";
            public const string FILE_ID = "FIL_KEY";
            public const string COURSE_ATTACHMENTS = "CRS_ATTACHMENTS";
        }
        public class Fields
        {
            public const string SCHEDULE_ID = "ScheduleId";
            public const string COURSE_ID = "CourseId";
            public const string COURSE_NAME = "CourseName";
            public const string COURSE_CODE = "CourseCode";
            public const string COURSE_DETAILS = "CourseDetails";
            public const string SCHEDULE_NOTES = "Notes";
            public const string SCHEDULE_LOCATION = "Location";
            public const string SCHEDULED_DATE = "ScheduledDate";
            public const string SCHEDULED_TIME = "ScheduledTime";
            public const string AVAILABLE_SEATS = "AvailableSeats";
            public const string SCHEDULED_CAPACITY = "Capacity";
            public const string SCHEDULED_PROVIDER_ID = "ProviderId";
            public const string SCHEDULED_PROVIDER_CODE = "ProviderCode";
            public const string SCHEDULED_PROVIDER_NAME = "ProviderName";
            public const string SCHEDULED_PROVIDER_FULL_NAME = "ProviderFullName";
            public const string SCHEDULE_TRAINER = "Trainer";
            public const string SCHEDULE_STATUS_ID = "StatusId";
            public const string SCHEDULE_STATUS = "Status";
            public const string SCHEDULE_ROSTER_COPY = "RosterCopy";
            public const string ROSTER = "Roster";
        }
        public struct StoredProcedures
        {
            public const string SP_INSERT_SCHEDULE = "tracking.Course_Utilities.insert_crsSchedule";//(crsKey IN VARCHAR2, cscDate IN DATE, cscTime IN VARCHAR2, cscLocation IN VARCHAR2, cscTrainers IN VARCHAR2, cscCapacity IN NUMBER, cscStatus IN VARCHAR2, cscNotes IN VARCHAR2, PPRVKEY IN VARCHAR2)
            public const string SP_UPDATE_SCHEDULE = "tracking.Course_Utilities.update_crsSchedule";//(cscKey IN VARCHAR2, cscDate IN DATE, cscTime IN VARCHAR2, cscLocation IN VARCHAR2, cscTrainers IN VARCHAR2, cscCapacity IN NUMBER, cscStatus IN VARCHAR2, cscNotes IN VARCHAR2, pprvkey in varchar2)
            public const string SP_GET_SCHEDULES = "tracking.Course_Utilities.get_CrsSchedule";//(crsKey IN VARCHAR2, cvList OUT ListCursor)
            public const string SP_GET_SCHEDULE_BY_ID = "tracking.Course_Utilities.get_CrsSchedule";//(crsKey IN VARCHAR2, cscKey IN VARCHAR2, cvList OUT ListCursor)
            public const string SP_DELETE_SCHEDULE = "tracking.Course_Utilities.delete_CrsSchedule";//(cscKey IN VARCHAR2);
            public const string SP_INSERT_ROSTER_COPY = "tracking.Course_Utilities.UPLOAD_ROSTER_FILE";//( pCSCKEY IN VARCHAR2,pfilName IN VARCHAR2, pfilSize IN NUMBER, pfilType IN VARCHAR2, pfilPath IN VARCHAR2, pnewFilPath OUT VARCHAR2)
            public const string SP_GET_ROSTER_COPY = "tracking.Common_Utilities.GET_FILES"; //(pCSCKEY IN VARCHAR, pfilesCursor OUT FILESCURSOR)
            public const string SP_DELETE_ROSTER_COPY = "tracking.Common_Utilities.delete_file";//(pFilKey IN VARCHAR2, pCategory IN VARCHAR2)
            public const string SP_GET_SCHEDULES_FILTERS = "tracking.Course_Utilities.get_CrsSchedule_Filters";//(crsKey IN VARCHAR2, cvList OUT ListCursor)
        }
    }
}
