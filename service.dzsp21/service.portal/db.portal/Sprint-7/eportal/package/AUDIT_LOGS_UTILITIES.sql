create or replace PACKAGE   AUDIT_LOGS_UTILITIES AS
/******************************************************************************
   NAME:       AUDIT_LOGS_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        08/22/2023                   1. Created this package.
******************************************************************************/
/****** GET_ AUDIT_LOGS START **********************************************************/
TYPE AUDITLOGRECORD IS RECORD
(
auditid  EPORTAL.AUDIT_LOGS.ID%TYPE, 
employeename EPORTAL.AUDIT_LOGS.EMPL_NAME%TYPE,
appid  EPORTAL.AUDIT_LOGS.APP_ID%TYPE, 
moduleid  EPORTAL.AUDIT_LOGS.MODULE_ID%TYPE, 
logaction  EPORTAL.AUDIT_LOGS.ACTION%TYPE, 
logdate EPORTAL.AUDIT_LOGS.LOG_DATE%TYPE,
appname EPORTAL.APPLICATION.APP_NAME%TYPE,
modulename  EPORTAL.MODULES.MODULE_NAME%TYPE
);


TYPE AUDITLOGCURSOR IS REF CURSOR RETURN AUDITLOGRECORD;

PROCEDURE GET_AUDIT_LOGS(cvAuditLog OUT AUDITLOGCURSOR);
/******  GET_ AUDIT_LOGS  END** **********************************************************/

/****** Get INSERT_AUDITLOGS START **********************************************************/

PROCEDURE INSERT_AUDITLOGS(   
  appid IN NUMBER ,
  employeename IN VARCHAR2,
  moduleid IN NUMBER,
  logaction IN VARCHAR2,
  logdate IN TIMESTAMP
  );

/****** Get INSERT_AUDITLOGS END **********************************************************/

/****** GET_ AUDIT_LOGS PAGINATION,SORTING,FILTER START **********************************************************/
PROCEDURE GET_AUDIT_LOGS(cvAuditLog OUT AUDITLOGCURSOR,searchkey IN VARCHAR2,sortcolumn IN VARCHAR2,sortdirection IN VARCHAR2,pageindex IN NUMBER,pagesize IN NUMBER,emplNames IN VARCHAR2, appIds IN VARCHAR2, moduleIds IN VARCHAR2,startdate IN TIMESTAMP,enddate IN TIMESTAMP,totalrecord OUT NUMBER);
/****** GET_ AUDIT_LOGS PAGINATION,SORTING,FILTER START **********************************************************/


/****** GET_AUDITLOG_FILTER START **********************************************************/

TYPE FILTERRECORD IS RECORD
(
Id VARCHAR2(4000),
Value VARCHAR2(4000),
ParentId VARCHAR2(4000) NULL,
Value2 VARCHAR2(4000) NULL,
Type VARCHAR2(4000)
);

TYPE AuditLogFilterCursor IS REF CURSOR  RETURN FILTERRECORD;


PROCEDURE GET_AUDIT_LOG_FILTER(cvAuditLogFilter OUT AuditLogFilterCursor);
/******  GET_AUDITLOG_FILTER END **********************************************************/

END AUDIT_LOGS_UTILITIES;