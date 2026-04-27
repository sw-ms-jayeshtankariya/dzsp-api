create or replace PACKAGE BODY   AUDIT_LOGS_UTILITIES AS
/******************************************************************************
   NAME:       AUDIT_LOGS_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        08/22/2023                   1. Created this package.
******************************************************************************/
/****** GET_ AUDIT_LOGS START **********************************************************/
PROCEDURE GET_AUDIT_LOGS(cvAuditLog OUT AUDITLOGCURSOR)
IS 
BEGIN
     OPEN cvAuditLog FOR
       SELECT AL.id,EMPL_NAME,AL.APP_ID,AL.MODULE_ID,ACTION,LOG_DATE,A.APP_NAME,M.MODULE_NAME FROM AUDIT_LOGS AL
        inner join APPLICATION A ON A.APP_ID=AL.APP_ID
        inner join MODULES M ON M.ID=AL.MODULE_ID;

END GET_AUDIT_LOGS;
/****** Get ROLE SETTING END **********************************************************/

/****** Get INSERT_ROLE START **********************************************************/

PROCEDURE INSERT_AUDITLOGS(   
  appid IN NUMBER ,
  employeename IN VARCHAR2,
  moduleid IN NUMBER,
  logaction IN VARCHAR2,
  logdate IN TIMESTAMP
  )
IS
BEGIN

INSERT INTO AUDIT_LOGS (app_id,empl_name,module_id,action,log_date) VALUES (appid,employeename,moduleid,logaction,SYSTIMESTAMP);
COMMIT;  
END INSERT_AUDITLOGS ; 


END AUDIT_LOGS_UTILITIES;