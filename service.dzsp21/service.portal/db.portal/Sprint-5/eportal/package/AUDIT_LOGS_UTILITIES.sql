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

END AUDIT_LOGS_UTILITIES;