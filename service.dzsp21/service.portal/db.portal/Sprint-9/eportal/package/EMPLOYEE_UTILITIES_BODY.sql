create or replace PACKAGE BODY  EMPLOYEE_UTILITIES AS

/****** EMPLOYEE START **********************************************************/
PROCEDURE GET_EMPLOYEES(cvEMP OUT EMPCURSOR)
IS BEGIN
   OPEN cvEMP FOR
   SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, PHONE_NUMBER_TYPEID as PHONE_NUMBER_TYPE, ANNEX_KEY, D.DEP_KEY, P.PLC_DESCRIPTION AS JOB_POSITION,
    (SELECT ES.SUP_LAST_NAME || ' ' || SUP_FIRST_NAME FROM TRACKING.EMPL_SUPERVISOR ES WHERE ES.EMPLOYEE = EMPL_ID and rownum = 1) AS SPVR_NAME, '' AS SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT,THUMB_PRINT,EXPIRATION_DATE,ISSUER_NAME      
    FROM EPORTAL.EMPLOYEES E
        INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
        INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY
        LEFT JOIN EPORTAL.PLC P ON P.PLC_KEY = E.JOB_POSITION;
END GET_EMPLOYEES;
/****** GET_EMPLOYEES END** **********************************************************/

/****** EMPLOYEE BY ID START **********************************************************/
PROCEDURE GET_EMPLOYEE_BY_ID(employeeid IN VARCHAR, cvEMP OUT EMPCURSOR)
IS BEGIN
   OPEN cvEMP FOR
    SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, PHONE_NUMBER_TYPEID as PHONE_NUMBER_TYPE, ANNEX_KEY, D.DEP_KEY, P.PLC_DESCRIPTION AS JOB_POSITION,
    (SELECT ES.SUP_LAST_NAME || ' ' || SUP_FIRST_NAME FROM TRACKING.EMPL_SUPERVISOR ES WHERE ES.EMPLOYEE = EMPL_ID and rownum = 1) AS SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
      A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT,THUMB_PRINT,EXPIRATION_DATE,ISSUER_NAME
      FROM EPORTAL.EMPLOYEES E
        INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
        INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY
        LEFT JOIN EPORTAL.PLC P ON P.PLC_KEY = E.JOB_POSITION
    WHERE e.EMPL_ID = employeeid;

END GET_EMPLOYEE_BY_ID;

/****** EMPLOYEE BY ID  END **********************************************************/


/****** UPDATE EMPLOYEE  START **********************************************************/
PROCEDURE UPDATE_EMPLOYEE(employeeid IN VARCHAR2,phonenumber IN VARCHAR2, email IN VARCHAR2, secondemail  IN VARCHAR2, status IN NUMBER,phonenumbertype IN VARCHAR2)    
IS

oldstatus NUMBER;

BEGIN


    select status into oldstatus from EPORTAL.EMPLOYEES where EMPL_ID = employeeid ;

    IF oldstatus <> 1 AND UPDATE_EMPLOYEE.status=1 THEN
         UPDATE EPORTAL.EMPLOYEES E
            SET E.PHONE_NUMBER = phonenumber,
             E.EMAIL=lower(UPDATE_EMPLOYEE.email),
             E.SECONDARY_EMAIL = lower(secondemail) ,
             E.STATUS =UPDATE_EMPLOYEE.status,
             E.FAILED_LOGIN_DT=NULL,
             E.FAILED_LOGIN_ATTEMPT=0,
             E.TERMINATION_DT = NULL,
             E.PHONE_NUMBER_TYPEID = phonenumbertype
            WHERE E.EMPL_ID = employeeid; 
            COMMIT;    
             --dbms_output.Put_line(1);
    ELSE

         UPDATE EPORTAL.EMPLOYEES E
            SET E.PHONE_NUMBER = phonenumber,
             E.EMAIL=lower(UPDATE_EMPLOYEE.email),
             E.SECONDARY_EMAIL = lower(secondemail) ,
             E.STATUS =UPDATE_EMPLOYEE.status,
             E.TERMINATION_DT = (CASE WHEN UPDATE_EMPLOYEE.status = 4 THEN CURRENT_TIMESTAMP ELSE E.TERMINATION_DT END),
             E.PHONE_NUMBER_TYPEID = phonenumbertype
            WHERE E.EMPL_ID = employeeid; 
            COMMIT;    
            -- 
      END IF;
      dbms_output.Put_line(1);
END UPDATE_EMPLOYEE;

/****** UPDATE EMPLOYEE  END **********************************************************/


/****** INSERT EMPLOYEE  START **********************************************************/
PROCEDURE INSERT_EMPLOYEE(employeeid IN VARCHAR2, fname IN VARCHAR2, lname IN VARCHAR2, password IN VARCHAR2, email IN VARCHAR2,
                          secondemail IN VARCHAR2, phonenumber IN VARCHAR2, annexkey IN VARCHAR2, depkey IN VARCHAR2, jobposition IN VARCHAR2,
                          spvrkey IN VARCHAR2, spvrname IN VARCHAR2, spvremail IN VARCHAR2, status IN NUMBER, hiredt IN TIMESTAMP, registerdt IN TIMESTAMP, terminatedt IN TIMESTAMP,
                          birthdt IN TIMESTAMP, secemailnotify IN CHAR, failedregattempt IN NUMBER, failedloginattempt IN NUMBER, lastlogon IN TIMESTAMP, failedlogindt IN TIMESTAMP,changepswddt IN TIMESTAMP,
                            phonenumbertype IN VARCHAR2,thumbprint IN VARCHAR2,expirationdate IN TIMESTAMP,issuername IN VARCHAR2)
IS BEGIN
   INSERT INTO EPORTAL.EMPLOYEES
   VALUES (
     employeeid, fname, lname, password,lower(email), lower(secondemail), phonenumber, annexkey, depkey, jobposition, spvrname, spvremail, status, hiredt,
     registerdt, terminatedt, birthdt, secemailnotify, failedregattempt, failedloginattempt, lastlogon, failedlogindt, spvrkey,phonenumbertype,thumbprint,expirationdate,issuerName); 

    INSERT INTO PSWD_HISTORY VALUES(employeeid,password,systimestamp); 
   COMMIT;
END INSERT_EMPLOYEE;


PROCEDURE UPDATE_REGESTRATION(employeeid IN VARCHAR2, email IN VARCHAR2, status IN NUMBER,lname IN VARCHAR2,password IN VARCHAR2,phonenumber IN VARCHAR2, phonenumbertype IN VARCHAR2,thumbprint IN VARCHAR2,expirationdate IN TIMESTAMP,issuername IN VARCHAR2)
IS BEGIN
    UPDATE EPORTAL.EMPLOYEES E
    SET 
         E.EMAIL=lower(UPDATE_REGESTRATION.email),
        E.LAST_NAME =lname,
        E.STATUS = UPDATE_REGESTRATION.status,
        E.PASSWORD=UPDATE_REGESTRATION.password,
        E.PHONE_NUMBER = UPDATE_REGESTRATION.phonenumber,
        E.PHONE_NUMBER_TYPEID = UPDATE_REGESTRATION.phonenumbertype,
        E.THUMB_PRINT=thumbprint,
        E.EXPIRATION_DATE=expirationdate,
        E.ISSUER_NAME=issuername
    WHERE E.EMPL_ID = employeeid; 

    COMMIT;
END UPDATE_REGESTRATION;

/****** INSERT EMPLOYEE  END **********************************************************/


/****** Verify Enrollment** **********************************************************/


PROCEDURE GET_ENROLLMENT(cvENROLL OUT ENROLLCURSOR,employeeid IN VARCHAR2)
IS 
BEGIN   
   OPEN cvENROLL FOR
           SELECT E.EMPL_ID AS USR_KEY, '' AS USR_PASSWORD, E.FIRST_NAME AS USR_FIRST_NAME, E.LAST_NAME USR_LAST_NAME, lower(E.EMAIL_ID) as USR_EMAIL, '' AS USR_TITLE, '' AS USR_PRIMARY_PHONE,
        '' AS USR_ALTERNATE_PHONE, '' AS USR_FAX, E.EMPL_STATUS AS USR_STATUS,'' AS USR_CREATEDBY, NULL AS USR_CREATED, NULL AS USR_MODIFIED,'' AS USR_MODIFIEDBY,
        '' AS USR_NAME, '' AS USR_NEW,'' AS USR_NOTES, NULL AS USR_LOGON,E.EMPL_ID AS USR_EMP_ID,NULL AS USR_PWD_EXPIRES, E.ANX_KEY AS ANNEX_KEY, E.DEP_KEY, E.ANNEX AS ANNEX,
        '' as ANNEXDESC,'' AS Department, E.LABORCODE AS JOB_POSITION, 
        '' AS SPVR_NAME,
        E.SUP_EMAIL_ID AS SPVR_EMAIL, E.ORIG_HIRE_DT AS HIRE_DATE,
        (CASE WHEN E.YOB IS NOT NULL THEN ('01-01-' || E.YOB) ELSE E.YOB END) AS BIRTH_DATE,        
        (SELECT ES.SUPERVISOR FROM TRACKING.EMPL_SUPERVISOR ES WHERE ES.EMPLOYEE = E.EMPL_ID and rownum = 1) AS SPVR_KEY
   FROM Tracking.V_All_EMPL_DATA E WHERE E.EMPL_STATUS = 'ACT' AND E.EMPL_ID = employeeid; 

END GET_ENROLLMENT;


/****** Verify Enrollment END** **********************************************************/


/****** UPDATE PROFILE  START **********************************************************/
PROCEDURE UPDATE_PROFILE(employeeid IN VARCHAR2,phonenumber IN VARCHAR2, email IN VARCHAR2, secondemail  IN VARCHAR2, status IN NUMBER,secemailnotify IN CHAR,phonenumbertype IN VARCHAR2)
IS BEGIN
    UPDATE EPORTAL.EMPLOYEES E
    SET E.PHONE_NUMBER = phonenumber,
         E.EMAIL=lower(UPDATE_PROFILE.email),
        E.SECONDARY_EMAIL =lower(secondemail),
        E.STATUS = UPDATE_PROFILE.status,
        E.SECONDARY_EMAIL_NOTIFY=secemailnotify,
        E.PHONE_NUMBER_TYPEID = phonenumbertype
    WHERE E.EMPL_ID = employeeid; 

    COMMIT;
END UPDATE_PROFILE;

/******  UPDATE PROFILE   END **********************************************************/


/****** get prereg by id ** **********************************************************/

PROCEDURE GET_PREREGISTRATION(cvPREREG OUT PREREGCURSOR,employeeid IN VARCHAR2)
IS BEGIN
   OPEN cvPREREG FOR
           SELECT  empl_id,failed_registration_attempt_dt,failed_registration_attempt from
                EPORTAL.PRE_REGISTRATION  WHERE empl_id = employeeid; 

END GET_PREREGISTRATION;

/****** get prereg by id ** **********************************************************/

/****** insert/update prereg ** **********************************************************/

 PROCEDURE UPSERT_PREREGISTRATION(cvPREREG OUT PREREGCURSOR,employeeid IN VARCHAR2,failedattemptdt IN TIMESTAMP)
IS
    usercount NUMBER;

BEGIN
    -- Check if the employeeid already exists in the PRE_REGISTRATION table
    SELECT COUNT(*) INTO usercount FROM EPORTAL.PRE_REGISTRATION WHERE EMPL_ID = employeeid;

    IF usercount = 0 THEN
        -- If the employeeid doesn't exist, insert a new row with initial values
        INSERT INTO EPORTAL.PRE_REGISTRATION (EMPL_ID, FAILED_REGISTRATION_ATTEMPT, FAILED_REGISTRATION_ATTEMPT_DT)
        VALUES (employeeid, 1, failedattemptdt);
        COMMIT;
    ELSE
        -- If the employeeid already exists, update the FAILED_REGISTRATION_ATTEMPT and FAILED_REGISTRATION_ATTEMPT_DT accordingly
                UPDATE EPORTAL.PRE_REGISTRATION SET FAILED_REGISTRATION_ATTEMPT = FAILED_REGISTRATION_ATTEMPT + 1,
                   FAILED_REGISTRATION_ATTEMPT_DT = failedattemptdt
            WHERE EMPL_ID = employeeid;


        COMMIT;
    END IF;

       OPEN cvPREREG FOR
           SELECT  empl_id,failed_registration_attempt_dt,failed_registration_attempt from
                EPORTAL.PRE_REGISTRATION  WHERE empl_id = employeeid; 
    -- Return the resultset using the OUT parameter cvPREREG

END UPSERT_PREREGISTRATION;


/****** insert/update prereg ** **********************************************************/

/****** delete prereg ** **********************************************************/
PROCEDURE DELETE_PREREGISTRATION(employeeid IN VARCHAR2)
IS BEGIN

          DELETE FROM EPORTAL.PRE_REGISTRATION  WHERE empl_id = employeeid; 
          COMMIT;
END DELETE_PREREGISTRATION;
/****** delete prereg ** **********************************************************/


/******DISABLE USER ACCOUNT **********************************************************/
PROCEDURE UPDATE_DISABLE_ACCOUNT(noofdays IN NUMBER, status IN NUMBER)
IS BEGIN
    UPDATE EPORTAL.EMPLOYEES E
    SET E.STATUS = UPDATE_DISABLE_ACCOUNT.status
     WHERE EXTRACT(DAY FROM SYSDATE - LAST_LOGON) >= noofdays AND (status=1 OR status=3) ; 

    COMMIT;
END UPDATE_DISABLE_ACCOUNT;

/******  DISABLE USER ACCOUNT **********************************************************/


/****** REMAINING DISABLE USER ACCOUNT**********************************************************/
PROCEDURE GET_REMAINING_DAYS_TO_DISABLE_ACCOUNT(cvREMAININDAYS OUT EMPCURSOR,activedays IN NUMBER,inactivedays IN NUMBER,status IN NUMBER)
IS BEGIN

    INSERT INTO AUDIT_LOGS (app_id,empl_name,module_id,action,log_date) 
    SELECT 1,'System', 1, 'The user account of ' || E.FIRST_NAME || ' ' || E.LAST_NAME || ' was inactivated due to no login activity for the past 180 days.', CURRENT_TIMESTAMP 
    FROM EPORTAL.EMPLOYEES E WHERE EXTRACT(DAY FROM SYSDATE - NVL(LAST_LOGON,REGISTRATION_DT)) >= inactivedays AND (status=1 OR status=3) ; 

    UPDATE EPORTAL.EMPLOYEES E
    SET E.STATUS = GET_REMAINING_DAYS_TO_DISABLE_ACCOUNT.status
    WHERE EXTRACT(DAY FROM SYSDATE - NVL(LAST_LOGON,REGISTRATION_DT)) >= inactivedays AND (status=1 OR status=3) ; 

    COMMIT;

     OPEN cvREMAININDAYS FOR
          SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, PHONE_NUMBER_TYPEID as PHONE_NUMBER_TYPE, ANNEX_KEY, D.DEP_KEY, JOB_POSITION,
    SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT,THUMB_PRINT,EXPIRATION_DATE,ISSUER_NAME 
     FROM EPORTAL.EMPLOYEES E
    INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
    INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY
   WHERE EXTRACT(DAY FROM SYSDATE - NVL(LAST_LOGON,REGISTRATION_DT)) = activedays AND (status=1 OR status=3); 


END GET_REMAINING_DAYS_TO_DISABLE_ACCOUNT;
/****** REMAINING DISABLE USER ACCOUNT** **********************************************************/

/******DISABLE USER ACCOUNT **********************************************************/
PROCEDURE UPDATE_LOGIN_ACTIVITY(cvEMP OUT EMPCURSOR,employeeid IN VARCHAR2,failedloginattempt IN NUMBER, lastlogon IN TIMESTAMP, failedlogindt IN TIMESTAMP,status IN NUMBER)
IS BEGIN
    UPDATE EPORTAL.EMPLOYEES E
    SET E.FAILED_LOGIN_ATTEMPT=failedloginattempt,
     E.LAST_LOGON=lastlogon,
     E.FAILED_LOGIN_DT=failedlogindt,
     E.STATUS =UPDATE_LOGIN_ACTIVITY.status
    WHERE EMPL_ID = employeeid;

    COMMIT;

      OPEN cvEMP FOR
       SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, PHONE_NUMBER_TYPEID as PHONE_NUMBER_TYPE, ANNEX_KEY, D.DEP_KEY, JOB_POSITION,
    SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT,THUMB_PRINT,EXPIRATION_DATE,ISSUER_NAME 
     FROM EPORTAL.EMPLOYEES E
    INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
    INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY where EMPL_ID = employeeid;

END UPDATE_LOGIN_ACTIVITY;

/******  DISABLE USER ACCOUNT **********************************************************/


/******DISABLE USER ACCOUNT **********************************************************/
PROCEDURE UNLOCK_ACCOUNT(unlocktime IN NUMBER, status IN NUMBER,resetday IN NUMBER)
IS BEGIN

     INSERT INTO AUDIT_LOGS (app_id,empl_name,module_id,action,log_date) 
    SELECT 1,'System', 1,'The locked user account of ' || E.FIRST_NAME || ' ' || E.LAST_NAME  || ' automatically became active after 30 minutes', CURRENT_TIMESTAMP 
    FROM EPORTAL.EMPLOYEES E 
     where  ((extract( day from (systimestamp - FAILED_LOGIN_DT) ) * (24 * 60)) 
    + (extract( hour from (systimestamp - FAILED_LOGIN_DT) ) * 60)
    + extract( minute from (systimestamp - FAILED_LOGIN_DT))  >= unlocktime AND  status=3) 
    or 
    ((extract( day from (systimestamp - FAILED_LOGIN_DT) ) * (24 * 60)) 
    + (extract( hour from (systimestamp - FAILED_LOGIN_DT) ) * 60)
    + extract( minute from (systimestamp - FAILED_LOGIN_DT) )> resetday ) ; 

    UPDATE EPORTAL.EMPLOYEES E
    SET E.STATUS = UNLOCK_ACCOUNT.status,
       E.FAILED_LOGIN_DT=NULL,
       E.FAILED_LOGIN_ATTEMPT=0
    where  ((extract( day from (systimestamp - FAILED_LOGIN_DT) ) * (24 * 60)) 
    + (extract( hour from (systimestamp - FAILED_LOGIN_DT) ) * 60)
    + extract( minute from (systimestamp - FAILED_LOGIN_DT))  >= unlocktime AND  status=3) 
    or 
    ((extract( day from (systimestamp - FAILED_LOGIN_DT) ) * (24 * 60)) 
    + (extract( hour from (systimestamp - FAILED_LOGIN_DT) ) * 60)
    + extract( minute from (systimestamp - FAILED_LOGIN_DT) )> resetday ) ; 

    COMMIT;
END UNLOCK_ACCOUNT;

/******UPDATE_EMPLOYEE_PASSWORD  ACCOUNT **********************************************************/
PROCEDURE UPDATE_EMPLOYEE_PASSWORD(employeeid IN VARCHAR2, password IN VARCHAR2,maxpswdhistotymaintain IN NUMBER,outresult OUT NUMBER)
IS
passhistorycount number;
passmatchcount number;
BEGIN

    select count(*) INTO passhistorycount from PSWD_HISTORY where EMPL_ID=employeeid;
    select count(*) INTO passmatchcount from PSWD_HISTORY where EMPL_ID=employeeid and PASSWORD=UPDATE_EMPLOYEE_PASSWORD.password;
    IF passmatchcount >  0 THEN
         outresult := passmatchcount;
    ELSE
        IF passhistorycount >= maxpswdhistotymaintain THEN
             DELETE FROM PSWD_HISTORY WHERE (EMPL_ID, CHANGE_DT) IN (
                 SELECT EMPL_ID, MIN(CHANGE_DT) AS oldest_date  FROM PSWD_HISTORY
                 WHERE EMPL_ID = employeeid
                GROUP BY EMPL_ID
             );
            COMMIT;
         END IF;

        INSERT INTO PSWD_HISTORY VALUES(employeeid,password,systimestamp); 

        UPDATE EPORTAL.EMPLOYEES E
         SET E.PASSWORD = UPDATE_EMPLOYEE_PASSWORD.password
         where EMPL_ID = employeeid; 

         COMMIT; 
         outresult := 0;
    END IF;
END UPDATE_EMPLOYEE_PASSWORD;
/******UPDATE_EMPLOYEE_PASSWORD  ACCOUNT **********************************************************/


PROCEDURE GET_EMPLOYEE_PERMISSIONS(employeeid IN VARCHAR2, cvPERMISSIONCURSOR OUT PERMISSIONCURSOR)
IS BEGIN
   OPEN cvPERMISSIONCURSOR FOR
           SELECT 
            E.EMPL_ID
            ,A.APP_ID
            ,A.APP_NAME
            ,E.ROLE_ID
            ,R.ROLE_NAME 
            ,RM.MODULE_ID
            ,M.MODULE_NAME
            ,RM.IS_VIEW
            ,RM.IS_ADD
            ,RM.IS_EDIT
            ,RM.IS_DELETE
            ,R.IS_DEFAULT
            ,CASE WHEN (M.IS_DEPARTMENT_BASE = 1 AND (RM.IS_VIEW = 1 OR RM.IS_ADD = 1 OR RM.IS_EDIT = 1 OR RM.IS_DELETE = 1)) THEN 1 ELSE 0 END AS IS_DEPARTMENT_BASE
            ,E.DEP_KEYS
            FROM EPORTAL.EMPLOYEE_ROLES E
            INNER JOIN EPORTAL.ROLE_MODULE_MAPPING RM ON RM.ROLE_ID = E.ROLE_ID
            INNER JOIN EPORTAL.ROLE R ON RM.ROLE_ID = R.ROLE_ID
            INNER JOIN EPORTAL.MODULES M ON M.ID = RM.MODULE_ID
            INNER JOIN EPORTAL.APPLICATION A ON A.APP_ID = M.APP_ID
            WHERE E.EMPL_ID = employeeid
            AND (E.EXPIRE_DT IS NULL OR TRUNC(E.EXPIRE_DT) >= TRUNC(CURRENT_DATE)) 
            AND (TRUNC(E.ASSIGN_DT) <= TRUNC(CURRENT_DATE))
            --AND (RM.IS_VIEW = 1 OR RM.IS_ADD = 1 OR RM.IS_EDIT = 1 OR RM.IS_DELETE = 1)
            ; 

END GET_EMPLOYEE_PERMISSIONS;


/****** GET EMPLOYEEs By ROLE ID ** **********************************************************/
PROCEDURE GET_EMPLOYEES_BY_ROLE_ID(roleId IN NUMBER, cvEMP OUT EMPCURSOR)
IS BEGIN
   OPEN cvEMP FOR
   SELECT E.EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, PHONE_NUMBER_TYPEID as PHONE_NUMBER_TYPE, ANNEX_KEY, D.DEP_KEY, JOB_POSITION,
    SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT ,THUMB_PRINT,EXPIRATION_DATE,ISSUER_NAME

    FROM EPORTAL.EMPLOYEES E
    INNER JOIN EPORTAL.EMPLOYEE_ROLES ER ON  ER.EMPL_ID = E.EMPL_ID
    INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY = E.ANNEX_KEY
    INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON D.DEP_KEY=E.DEP_KEY 
    WHERE ER.ROLE_ID = roleId 
    AND (ER.EXPIRE_DT IS NULL OR TRUNC(ER.EXPIRE_DT) >= TRUNC(CURRENT_DATE)) 
    --AND (TRUNC(ER.ASSIGN_DT) <= TRUNC(CURRENT_DATE))
    ;

END GET_EMPLOYEES_BY_ROLE_ID;
/****** GET EMPLOYEEs By ROLE ID ** **********************************************************/

PROCEDURE TERMINATE_EMPLOYEES(cvEMP OUT SYS.ODCIVARCHAR2LIST)
IS BEGIN

SELECT ( E.EMPL_ID) BULK COLLECT INTO cvEMP 
FROM Tracking.V_All_EMPL_DATA E
LEFT JOIN EPORTAL.EMPLOYEES EMPL ON E.EMPL_ID = EMPL.EMPL_ID
WHERE 
--E.EMPL_ID in ('22547','22423');
EMPL.STATUS <> 4 AND E.EMPL_STATUS = 'IN';


UPDATE EPORTAL.EMPLOYEES SET STATUS = 4, TERMINATION_DT = CURRENT_TIMESTAMP  WHERE EMPL_ID IN (select * from table(cvEMP));
UPDATE EMPLOYEE_ROLES SET EXPIRE_DT = CURRENT_TIMESTAMP WHERE  EMPL_ID IN (select * from table(cvEMP));


 INSERT INTO AUDIT_LOGS (app_id,empl_name,module_id,action,log_date) 
 SELECT 1,'System', 1, 'The user account of ' || E.FIRST_NAME || ' ' || E.LAST_NAME || ' was terminated and all the roles and necessary access has been revoked.', CURRENT_TIMESTAMP 
 FROM EPORTAL.EMPLOYEES E WHERE EMPL_ID IN (select * from table(cvEMP)); 


COMMIT;

END TERMINATE_EMPLOYEES;

/****** EMPLOYEE START pagination filter search**********************************************************/
PROCEDURE GET_EMPLOYEES(cvEMP OUT EMPLRECORD,searchkey IN VARCHAR2,sortcolumn IN VARCHAR2,
sortdirection IN VARCHAR2,pageindex IN NUMBER,pagesize IN NUMBER,
fname IN VARCHAR2, lname IN VARCHAR2, email IN VARCHAR2, annexkey IN VARCHAR2,
depkey IN VARCHAR2, jobposition IN VARCHAR2, spvrname IN VARCHAR2,
status IN VARCHAR2,startdate IN TIMESTAMP,enddate IN TIMESTAMP,totalrecord OUT NUMBER)
IS
totalpagesize NUMBER;
BEGIN

  SELECT COUNT(*) INTO totalrecord FROM --EPORTAL.EMPLOYEES
  (
  
    SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, PHONE_NUMBER_TYPEID as PHONE_NUMBER_TYPE, ANNEX_KEY, D.DEP_KEY, P.PLC_DESCRIPTION AS JOB_POSITION,
    (SELECT ES.SUP_LAST_NAME || ' ' || SUP_FIRST_NAME FROM TRACKING.EMPL_SUPERVISOR ES WHERE ES.EMPLOYEE = EMPL_ID and rownum = 1) AS SPVR_NAME, '' AS SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT,P.PLC_KEY PLC_KEY,THUMB_PRINT,EXPIRATION_DATE,ISSUER_NAME     
    FROM EPORTAL.EMPLOYEES E
        INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
        INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY
        LEFT JOIN EPORTAL.PLC P ON P.PLC_KEY = E.JOB_POSITION
  )
      WHERE (searchKey IS NULL OR searchKey = '' OR (LOWER(EMPL_ID) LIKE lower('%' || searchKey || '%')) 
                    OR (LOWER(FIRST_NAME) LIKE LOWER('%' || searchKey || '%'))
                    OR (LOWER(LAST_NAME) LIKE LOWER('%' || searchKey || '%'))
                    OR (LOWER(EMAIL) LIKE LOWER('%' || searchKey || '%')))
            AND (fname IS NULL OR  lower(FIRST_NAME) IN (SELECT  lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(fname))))
            AND (lname IS NULL OR  lower(LAST_NAME) IN (SELECT  lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(lname))))
            AND (GET_EMPLOYEES.email IS NULL OR lower(EMAIL) IN (SELECT lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(GET_EMPLOYEES.email))))
            AND (annexkey IS NULL OR lower(ANNEX_KEY) IN (SELECT lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(annexkey))))
            AND (depkey IS NULL OR lower(DEP_KEY) IN (SELECT lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(depkey))))
            AND (jobposition IS NULL OR lower(TRIM(PLC_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(jobposition))))
            AND (spvrname IS NULL OR lower(TRIM(SPVR_NAME)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(spvrname))))
            AND (GET_EMPLOYEES.status IS NULL OR lower(STATUS) IN (SELECT lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(GET_EMPLOYEES.Status))))
           AND (startdate IS NULL OR TRUNC(REGISTRATION_DT)>=TRUNC(startdate))
            AND (enddate IS NULL OR TRUNC(REGISTRATION_DT)<=TRUNC(enddate));
            
            IF pagesize=0 THEN
                totalpagesize:=totalrecord;
            ELSE
                 totalpagesize:=pagesize;
            END IF;   

   OPEN cvEMP FOR
   SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD,EMAIL, SECONDARY_EMAIL, PHONE_NUMBER , PHONE_NUMBER_TYPEID as PHONE_NUMBER_TYPE, ANNEX_KEY,DEP_KEY, JOB_POSITION,
     SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, ANNEX,
     ANNEXDESC, Department,LASTPSWD_CHANGE_DT,PLC_KEY,THUMB_PRINT,EXPIRATION_DATE,ISSUER_NAME 
     FROM
   (SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, PHONE_NUMBER_TYPEID, ANNEX_KEY, D.DEP_KEY, P.PLC_DESCRIPTION AS JOB_POSITION,
    (SELECT ES.SUP_LAST_NAME || ' ' || SUP_FIRST_NAME FROM TRACKING.EMPL_SUPERVISOR ES WHERE ES.EMPLOYEE = EMPL_ID and rownum = 1) AS SPVR_NAME, '' AS SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT ,P.PLC_KEY PLC_KEY,THUMB_PRINT,EXPIRATION_DATE,ISSUER_NAME          
    FROM EPORTAL.EMPLOYEES E
        INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
        INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY
        LEFT JOIN EPORTAL.PLC P ON P.PLC_KEY = E.JOB_POSITION)
        WHERE (searchKey IS NULL OR searchKey = '' OR (LOWER(EMPL_ID) LIKE lower('%' || searchKey || '%')) 
                    OR (LOWER(FIRST_NAME) LIKE LOWER('%' || searchKey || '%'))
                    OR (LOWER(LAST_NAME) LIKE LOWER('%' || searchKey || '%'))
                    OR (LOWER(EMAIL) LIKE LOWER('%' || searchKey || '%')))
           AND (fname IS NULL OR  lower(FIRST_NAME) IN (SELECT  lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(fname))))
            AND (lname IS NULL OR  lower(LAST_NAME) IN (SELECT  lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(lname))))
            AND (GET_EMPLOYEES.email IS NULL OR lower(EMAIL) IN (SELECT lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(GET_EMPLOYEES.email))))
            AND (annexkey IS NULL OR lower(ANNEX_KEY) IN (SELECT lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(annexkey))))
            AND (depkey IS NULL OR lower(DEP_KEY) IN (SELECT lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(depkey))))
            AND (jobposition IS NULL OR lower(TRIM(PLC_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(jobposition))))
            AND (spvrname IS NULL OR lower(TRIM(SPVR_NAME)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(spvrname))))
            AND (GET_EMPLOYEES.status IS NULL OR lower(STATUS) IN (SELECT lower(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(GET_EMPLOYEES.Status))))
           AND (startdate IS NULL OR TRUNC(REGISTRATION_DT)>=TRUNC(startdate))
            AND (enddate IS NULL OR TRUNC(REGISTRATION_DT)<=TRUNC(enddate))
              ORDER BY  CASE 
        WHEN sortdirection = 'asc' THEN
            DECODE(sortcolumn, 
                   'firstName', LOWER(FIRST_NAME),
                   'lastName', LOWER(LAST_NAME),
                   'annex', ANNEX,
                   'department', Department,
                    'jobPosition', JOB_POSITION,
                     'employeeId', EMPL_ID,
                   EMPL_ID) 
        ELSE NULL
    END ASC,
    CASE 
        WHEN sortdirection = 'desc' THEN
              DECODE(sortcolumn, 
                   'firstName', LOWER(FIRST_NAME),
                  'lastName', LOWER(LAST_NAME),
                   'annex', ANNEX,
                   'department', Department,
                    'jobPosition',JOB_POSITION,
                     'employeeId', EMPL_ID) 
        ELSE NULL
    END DESC
            OFFSET (pageindex * totalpagesize) ROWS FETCH NEXT totalpagesize ROWS ONLY;

END GET_EMPLOYEES;
/****** GET_EMPLOYEES END  pagination filter search** **********************************************************/

/****** EMPLOYEE filter**********************************************************/
PROCEDURE GET_EMPLOYEE_FILTER(cvEmployeeFilter OUT EmployeeFilterCursor)
IS 
BEGIN
   OPEN cvEmployeeFilter FOR
          select distinct FIRST_NAME AS Id, TRIM(FIRST_NAME) AS Value,'FirstName' As Type FROM EPORTAL.EMPLOYEES
          where FIRST_NAME IS NOT NULL 
          
           UNION     
         select distinct LAST_NAME AS Id, TRIM(LAST_NAME) AS Value,'LastName' As Type FROM EPORTAL.EMPLOYEES
          where LAST_NAME IS NOT NULL  
          
           UNION     
         select distinct EMAIL AS Id, TRIM(EMAIL) AS Value,'PrimaryEmail' As Type FROM EPORTAL.EMPLOYEES 
          where EMAIL IS NOT NULL   
          
            UNION     
         select distinct P.PLC_KEY AS Id, TRIM(P.PLC_DESCRIPTION) AS Value,'JobPosition' As Type FROM EPORTAL.EMPLOYEES E
          LEFT JOIN EPORTAL.PLC P ON P.PLC_KEY = E.JOB_POSITION
          where P.PLC_DESCRIPTION IS NOT NULL  
          
                UNION     
         select distinct E.EMPL_ID AS Id,(SELECT ES.SUP_LAST_NAME || ' ' || SUP_FIRST_NAME FROM TRACKING.EMPL_SUPERVISOR ES
         WHERE ES.EMPLOYEE = EMPL_ID and rownum = 1) AS Value,'SupervisorName' As Type FROM EPORTAL.EMPLOYEES E
         
             UNION     
         select distinct ANNEX_KEY AS Id, TRIM(A.ANX_NO || ' - ' || A.ANX_DESCRIPTION) AS Value,'Annex' As Type FROM EPORTAL.EMPLOYEES E
          INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
       
          
               UNION     
         select distinct E.DEP_KEY AS Id, TRIM(D.ANX_NO || ' - ' || D.DEP_DESCRIPTION) AS Value,'Department' As Type FROM EPORTAL.EMPLOYEES E
           INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY  ;
--        
END GET_EMPLOYEE_FILTER;
/****** EMPLOYEE filter**********************************************************/

/******UPDATE PKI DETAIL   START **********************************************************/
PROCEDURE UPDATE_PKI_DETAIL(employeeid IN VARCHAR2,thumbprint IN VARCHAR2,expirationdate in TIMESTAMP,issuername IN VARCHAR2)    
IS
BEGIN

         UPDATE EPORTAL.EMPLOYEES E
            SET 
             E.THUMB_PRINT=thumbprint,
             E.EXPIRATION_DATE=expirationdate,
             E.ISSUER_NAME=issuerName
            WHERE E.EMPL_ID = employeeid; 
            COMMIT;    

END UPDATE_PKI_DETAIL;

/****** UPDATE PKI DETAIL   END **********************************************************/

/****** EMPLOYEE BY thumb print START **********************************************************/
PROCEDURE GET_USER_BY_THUMB_PRINT(thumbprint IN VARCHAR, cvEMP OUT EMPCURSOR)
IS BEGIN
   OPEN cvEMP FOR
    SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, PHONE_NUMBER_TYPEID as PHONE_NUMBER_TYPE, ANNEX_KEY, D.DEP_KEY, P.PLC_DESCRIPTION AS JOB_POSITION,
    (SELECT ES.SUP_LAST_NAME || ' ' || SUP_FIRST_NAME FROM TRACKING.EMPL_SUPERVISOR ES WHERE ES.EMPLOYEE = EMPL_ID and rownum = 1) AS SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
      A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT,THUMB_PRINT,EXPIRATION_DATE,ISSUER_NAME
      FROM EPORTAL.EMPLOYEES E
        INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
        INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY
        LEFT JOIN EPORTAL.PLC P ON P.PLC_KEY = E.JOB_POSITION
    WHERE lower(e.THUMB_PRINT) = lower(thumbprint);

END GET_USER_BY_THUMB_PRINT;

/****** EMPLOYEE BY thumb print  END **********************************************************/



END EMPLOYEE_UTILITIES;