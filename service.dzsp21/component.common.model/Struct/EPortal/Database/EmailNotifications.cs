namespace component.common.model.Struct.EPortal.Database
{
    public struct EmailNotifications
    {
        public class Columns
        {
            public const string ID = "ID";
            public const string EMAILTEMPLATE_ID = "EMAILTEMPLATE_ID";
            public const string TO_EMAILID = "TO_EMAILID";
            public const string CC_EMAILID = "CC_EMAILID";
            public const string SUBJECT = "SUBJECT";
            public const string MESSAGE = "MESSAGE";
            public const string ISSENT = "ISSENT";
            public const string ERROR = "ERROR";
            public const string SENDDATETIME = "SENDDATETIME";
            public const string CREATEDDATE = "CREATEDDATE";
        }
        public class CRUDColumns
        {
            public const string ID = "ID_IU";
            public const string EMAILTEMPLATE_ID = "EMAILTEMPLATE_ID_IU";
            public const string TO_EMAILID = "TO_EMAILID_IU";
            public const string CC_EMAILID = "CC_EMAILID_IU";
            public const string SUBJECT = "SUBJECT_IU";
            public const string MESSAGE = "MESSAGE_IU";
            public const string ISSENT = "ISSENT_IU";
            public const string ERROR = "ERROR_IU";
            public const string SENDDATETIME = "SENDDATETIME_IU";
            public const string CREATEDDATE = "CREATEDDATE_IU";
        }
        public struct Parameters
        {
            public const string EMAILNOTIFICATION_TABLE_TYPE = "EPORTAL.EMAILNOTIFICATION_TABLE_type";
            public const string EMAILNOTIFICATION_RECORD = "EPORTAL.EMAILNOTIFICATION_RECORD";
            public const string EMAILNOTIFICATION_BULK_TYPE_PARAMETER = "email_data";
            public const string EMAILNOTIFICATION_REF_CURSOR = "cvNOTIFY";
        }
        public struct StoredProcedures
        {
            public const string USP_GET_NOTIFICATIONLIST = "EPORTAL.EMAILNOTIFICATION_UTILITIES.GET_REMAINING_EMAILNOTIFICATION";
            public const string USP_ADD_NOTIFICATION = "EPORTAL.EMAILNOTIFICATION_UTILITIES.ADD_EMAILNOTIFICATION";
            public const string USP_UPDATE_NOTIFICATION = "EPORTAL.EMAILNOTIFICATION_UTILITIES.UPDATE_EMAILNOTIFICATION";
            public const string USP_GET_NOTIFICATION_BY_ID = "EPORTAL.EMAILNOTIFICATION_UTILITIES.GET_EMAILNOTIFICATION_BY_ID";
            public const string USP_BULK_UPDATE_NOTIFICATION = "EPORTAL.EMAILNOTIFICATION_UTILITIES.BULK_UPDATE_EMAILNOTIFICATION";
            public const string USP_BULK_INSERT_NOTIFICATION = "EPORTAL.EMAILNOTIFICATION_UTILITIES.BULK_INSERT_EMAILNOTIFICATION";
        }
    }
}
