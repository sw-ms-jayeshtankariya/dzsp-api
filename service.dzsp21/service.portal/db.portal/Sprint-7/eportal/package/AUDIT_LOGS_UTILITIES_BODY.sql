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
/****** GET_ AUDIT_LOGS START **********************************************************/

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

/****** GET_AUDIT_LOGS PAGINATION,SORTING,FILTER START **********************************************************/
PROCEDURE GET_AUDIT_LOGS(cvAuditLog OUT AUDITLOGCURSOR,searchkey IN VARCHAR2,sortcolumn IN VARCHAR2,sortdirection IN VARCHAR2,pageindex IN NUMBER,pagesize IN NUMBER,emplNames IN VARCHAR2, appIds IN VARCHAR2, moduleIds IN VARCHAR2,startdate IN TIMESTAMP,enddate IN TIMESTAMP,totalrecord OUT NUMBER)
IS 
totalpagesize NUMBER;
BEGIN

     SELECT COUNT(*) INTO totalrecord
        FROM EPORTAL.AUDIT_LOGS            
        WHERE (emplNames IS NULL OR lower(TRIM(EMPL_NAME)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(emplNames))))
            AND (appIds IS NULL OR APP_ID IN (SELECT * FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(appIds))))
           AND (moduleIds IS NULL OR MODULE_ID IN (SELECT * FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(moduleIds))))
            AND (startdate IS NULL OR TRUNC(LOG_DATE)>=TRUNC(startdate))
            AND (enddate IS NULL OR TRUNC(LOG_DATE)<=TRUNC(enddate));
            
            IF pagesize=0 THEN
                totalpagesize:=totalrecord;
            ELSE
                 totalpagesize:=pagesize;
            END IF;    

     OPEN cvAuditLog FOR
      SELECT id,EMPL_NAME,APP_ID,MODULE_ID,ACTION,LOG_DATE,APP_NAME,MODULE_NAME 
      FROM(SELECT AL.id,EMPL_NAME,AL.APP_ID,AL.MODULE_ID,ACTION,LOG_DATE,A.APP_NAME,M.MODULE_NAME                       
                                        FROM AUDIT_LOGS AL
                            inner join APPLICATION A ON A.APP_ID=AL.APP_ID
                            inner join MODULES M ON M.ID=AL.MODULE_ID  
                            WHERE (emplNames IS NULL OR lower(TRIM(EMPL_NAME)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(emplNames))))
            AND (appIds IS NULL OR AL.APP_ID IN (SELECT * FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(appIds))))
            AND (moduleIds IS NULL OR MODULE_ID IN (SELECT * FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(moduleIds))))
            AND (startdate IS NULL OR TRUNC(LOG_DATE)>=TRUNC(startdate))
            AND (enddate IS NULL OR TRUNC(LOG_DATE)<=TRUNC(enddate)))
           ORDER BY  CASE 
        WHEN sortdirection = 'asc' THEN
            DECODE(sortcolumn, 
                   'EmployeeName', EMPL_NAME,
                   'AppName', APP_NAME,
                   'ModuleName', MODULE_NAME,
                   'logDate', TO_CHAR(LOG_DATE,'YYYY-MM-DD HH24:MI:SS'),
                   LOG_DATE) 
        ELSE NULL
    END ASC,
    CASE 
        WHEN sortdirection = 'desc' THEN
            DECODE(sortcolumn, 
                   'EmployeeName', EMPL_NAME,
                   'AppName', APP_NAME,
                   'ModuleName', MODULE_NAME,
                      'logDate', TO_CHAR(LOG_DATE,'YYYY-MM-DD HH24:MI:SS'),
                   LOG_DATE) 
        ELSE NULL
    END DESC
            OFFSET (pageindex * totalpagesize) ROWS FETCH NEXT totalpagesize ROWS ONLY;
            
            --WHERE rn >= (((pageindex) * pagesize) + 1) AND rn <= (((pageindex) * pagesize) + 1) + pagesize;   

END GET_AUDIT_LOGS;
/****** GET_AUDIT_LOGS PAGINATION,SORTING,FILTER START **********************************************************/

/****** GET_AUDIT_LOGS FILTER**********************************************************/
PROCEDURE GET_AUDIT_LOG_FILTER(cvAuditLogFilter OUT AuditLogFilterCursor)
IS 
BEGIN
   OPEN cvAuditLogFilter FOR
          select distinct ID AS Id, TRIM(EMPL_NAME) AS Value,'Employee' As Type,0 As ParentId,'' As Value2 FROM EPORTAL.AUDIT_LOGS 
          where EMPL_NAME IS NOT NULL AND EMPL_NAME!='-'
          
           UNION     
          select distinct AL.APP_ID AS Id, TRIM(A.APP_NAME) AS Value,'Application' As Type,0 As ParentId,'' As Value2 FROM EPORTAL.AUDIT_LOGS AL
             inner join APPLICATION A ON A.APP_ID=AL.APP_ID  where A.APP_NAME IS NOT NULL       
   UNION 
          select distinct MODULE_ID AS Id,TRIM(M.MODULE_NAME)AS Value,'Module' As Type,AL.APP_ID AS ParentId,A.APP_NAME AS Value2 FROM EPORTAL.AUDIT_LOGS AL
             inner join APPLICATION A ON A.APP_ID=AL.APP_ID  
              inner join MODULES M ON M.ID=AL.MODULE_ID  
             where M.MODULE_NAME IS NOT NULL  order by Value;             
END GET_AUDIT_LOG_FILTER;
/****** GET_AUDIT_LOGS FILTER**********************************************************/


END AUDIT_LOGS_UTILITIES;