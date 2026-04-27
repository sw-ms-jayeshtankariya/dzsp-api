namespace component.common.model.Struct.MyTraining.Database
{
    public struct ValueList
    {
        public class Parameters
        {
            //listname
            //cvValuelist
            public const string LIST_NAME = "listname";
            public const string VALUE_LIST_REF_CURSOR = "cvValuelist";

        }
        public class Columns
        {
            public const string ID = "VLL_KEY";
            public const string LIST_NAME = "VLL_LISTNAME";
            public const string VALUE = "VLL_VALUE";
            public const string ACTIVE = "VLL_ACTIVE";
            public const string DEFAULT = "VLL_DEFAULT";
            public const string DISPLAY = "VLL_DISPLAY";
            public const string TYPE = "VLL_TYPE";
            public const string ALTVALUE = "VLL_ALTVALUE";
        }
        public class Fields
        {
            public const string ID = "Id";
            public const string LIST_NAME = "ListName";
            public const string VALUE = "Value";
            public const string ACTIVE = "Active";
            public const string DEFAULT = "Default";
            public const string DISPLAY = "Display";
            public const string TYPE = "Type";
            public const string ALTVALUE = "AltValue";
        }
        public struct ListNames
        {
            public const string FREQUENCY = "FREQUENCY";
            public const string CLASSIFICATION = "CLASSIFICATION";
            public const string TYPE = "TYPE";
            public const string SCHEDULE_STATUS = "SCHEDSTATUS";
            public const string ROSTER_STATUS = "ROSTER";
            public const string PROVIDER = "PROVIDER";
            public const string COURSE = "COURSE";
            public const string TRAINER = "TRAINER";
            public const string SCHEDULE_DATE = "CSC_DATE";
            public const string SCHEDULE_TIME = "CSC_TIME";

            public const string ANNEX = "ANNEX";
            public const string DEPARTMENT = "DEPARTMENT";
            public const string PLC = "PLC";
            public const string SUPERVISOR = "SUPERVISOR";
            public const string CLASS = "CLASS";
            public const string REQUIREDTRAINING = "REQUIREDTRAINING";
        }
        public struct StoredProcedures
        {
            public const string SP_GET_VALUE_LIST = "tracking.Common_Utilities.get_Valuelist";
        }
    }
}
