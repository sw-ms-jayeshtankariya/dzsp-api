using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using static component.repository.OracleRepository;
using EmailNotifications_Parameters = component.common.model.Struct.EPortal.Database.EmailNotifications.Parameters;

namespace component.repository
{
    [OracleCustomTypeMapping(EmailNotifications_Parameters.EMAILNOTIFICATION_TABLE_TYPE)]
    public class EmailNotification_Table_type : CustomCollectionTypeBase<EmailNotification_Table_type, EmailNotification_Record_Obj>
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
    }

    [OracleCustomTypeMapping(EmailNotifications_Parameters.EMAILNOTIFICATION_RECORD)]
    public class EmailNotification_Record_Obj : CustomTypeBase<EmailNotification_Record_Obj>
    {
        //Note: variable name will be same as used in Oracle Object Type name and OracleMapping attrName will be same as variable name but in Capital
        [OracleObjectMapping("ID")]
        public int id;
        [OracleObjectMapping("ISSENT")]
        public int issent;
        [OracleObjectMapping("ERRORVAL")]
        public string errorval;
        [OracleObjectMapping("SENDDATETIME")]
        public DateTime? senddatetime;
        [OracleObjectMapping("SUBJECT")]
        public string subject;
        [OracleObjectMapping("MESSAGE")]
        public string message;
        [OracleObjectMapping("TOEMAILID")]
        public string toemailid;
        [OracleObjectMapping("CCEMAILID")]
        public string ccemailid;
        [OracleObjectMapping("CREATEDDATE")]
        public DateTime? createddate;
        [OracleObjectMapping("EMAILTEMPLATEID")]
        public int emailtemplateid;

        public override void FromCustomObject(OracleConnection connection, object pointerUdt)
        {
            OracleUdt.SetValue(connection, pointerUdt, "ID", id);
            OracleUdt.SetValue(connection, pointerUdt, "ISSENT", issent);
            OracleUdt.SetValue(connection, pointerUdt, "ERRORVAL", errorval);
            OracleUdt.SetValue(connection, pointerUdt, "SENDDATETIME", senddatetime);
            OracleUdt.SetValue(connection, pointerUdt, "SUBJECT", subject);
            OracleUdt.SetValue(connection, pointerUdt, "MESSAGE", message);
            OracleUdt.SetValue(connection, pointerUdt, "TOEMAILID", toemailid);
            OracleUdt.SetValue(connection, pointerUdt, "CCEMAILID", ccemailid);
            OracleUdt.SetValue(connection, pointerUdt, "CREATEDDATE", createddate);
            OracleUdt.SetValue(connection, pointerUdt, "EMAILTEMPLATEID", emailtemplateid);
        }
        public override void ToCustomObject(OracleConnection connection, object pointerUdt)
        {
            id = (int)OracleUdt.GetValue(connection, pointerUdt, "ID");
            issent = (int)OracleUdt.GetValue(connection, pointerUdt, "ISSENT");
            errorval = (string)OracleUdt.GetValue(connection, pointerUdt, "ERRORVAL");
            senddatetime = (DateTime)OracleUdt.GetValue(connection, pointerUdt, "SENDDATETIME");

            subject = (string)OracleUdt.GetValue(connection, pointerUdt, "SUBJECT");
            message = (string)OracleUdt.GetValue(connection, pointerUdt, "MESSAGE");
            toemailid = (string)OracleUdt.GetValue(connection, pointerUdt, "TOEMAILID");
            ccemailid = (string)OracleUdt.GetValue(connection, pointerUdt, "CCEMAILID");
            createddate = (DateTime)OracleUdt.GetValue(connection, pointerUdt, "CREATEDDATE");
            emailtemplateid = (int)OracleUdt.GetValue(connection, pointerUdt, "EMAILTEMPLATEID");
        }
    }
}
