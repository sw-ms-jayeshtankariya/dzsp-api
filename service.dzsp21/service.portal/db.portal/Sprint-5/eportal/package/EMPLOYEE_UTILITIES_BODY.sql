create or replace PACKAGE BODY  EMPLOYEE_UTILITIES AS

/****** EMPLOYEE START **********************************************************/
PROCEDURE GET_EMPLOYEES(cvEMP OUT EMPCURSOR)
IS BEGIN
   OPEN cvEMP FOR
   SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, ANNEX_KEY, D.DEP_KEY, JOB_POSITION,
    SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT FROM EPORTAL.EMPLOYEES E
    INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
    INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY ;
      
END GET_EMPLOYEES;
/****** GET_EMPLOYEES END** **********************************************************/

/****** EMPLOYEE BY ID START **********************************************************/
PROCEDURE GET_EMPLOYEE_BY_ID(employeeid IN VARCHAR, cvEMP OUT EMPCURSOR)
IS BEGIN
   OPEN cvEMP FOR
    SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, ANNEX_KEY, D.DEP_KEY, JOB_POSITION,
    SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
      A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT FROM EPORTAL.EMPLOYEES E
    INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
    INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY  WHERE e.EMPL_ID = employeeid;

END GET_EMPLOYEE_BY_ID;

/****** EMPLOYEE BY ID  END **********************************************************/


/****** UPDATE EMPLOYEE  START **********************************************************/
PROCEDURE UPDATE_EMPLOYEE(employeeid IN VARCHAR2,phonenumber IN VARCHAR2, email IN VARCHAR2, secondemail  IN VARCHAR2, status IN NUMBER)    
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
             E.FAILED_LOGIN_ATTEMPT=0
                WHERE E.EMPL_ID = employeeid; 
            COMMIT;    
             --dbms_output.Put_line(1);
    ELSE
  
         UPDATE EPORTAL.EMPLOYEES E
            SET E.PHONE_NUMBER = phonenumber,
             E.EMAIL=lower(UPDATE_EMPLOYEE.email),
             E.SECONDARY_EMAIL = lower(secondemail) ,
             E.STATUS =UPDATE_EMPLOYEE.status
                WHERE E.EMPL_ID = employeeid; 
            COMMIT;    
            -- 
      END IF;
      dbms_output.Put_line(1);
END UPDATE_EMPLOYEE;

/****** UPDATE EMPLOYEE  END **********************************************************/


/****** INSERT EMPLOYEE  START **********************************************************/
PROCEDURE INSERT_EMPLOYEE(employeeid IN VARCHAR2, fname IN VARCHAR2, lname IN VARCHAR2, password IN VARCHAR2, email IN VARCHAR2,
                          secondemail IN VARCHAR2,phonenumber IN VARCHAR2, annexkey IN VARCHAR2, depkey IN VARCHAR2, jobposition IN VARCHAR2,
                          spvrname IN VARCHAR2, spvremail IN VARCHAR2, status IN NUMBER, hiredt IN TIMESTAMP, registerdt IN TIMESTAMP, terminatedt IN TIMESTAMP,
                          birthdt IN TIMESTAMP, secemailnotify IN CHAR, failedregattempt IN NUMBER, failedloginattempt IN NUMBER, lastlogon IN TIMESTAMP, failedlogindt IN TIMESTAMP,changepswddt IN TIMESTAMP)
IS BEGIN
   INSERT INTO EPORTAL.EMPLOYEES
   VALUES (
     employeeid, fname, lname, password,lower(email), lower(secondemail), phonenumber, annexkey, depkey, jobposition, spvrname, spvremail, status, hiredt,
     registerdt, terminatedt, birthdt, secemailnotify, failedregattempt, failedloginattempt, lastlogon, failedlogindt
   ); 
   
    INSERT INTO PSWD_HISTORY VALUES(employeeid,password,systimestamp); 
   COMMIT;
END INSERT_EMPLOYEE;


PROCEDURE UPDATE_REGESTRATION(employeeid IN VARCHAR2, email IN VARCHAR2, status IN NUMBER,lname IN VARCHAR2,password IN VARCHAR2)
IS BEGIN
    UPDATE EPORTAL.EMPLOYEES E
    SET 
         E.EMAIL=lower(UPDATE_REGESTRATION.email),
        E.LAST_NAME =lname,
        E.STATUS = UPDATE_REGESTRATION.status,
        E.PASSWORD=UPDATE_REGESTRATION.password
    WHERE E.EMPL_ID = employeeid; 
    
    COMMIT;
END UPDATE_REGESTRATION;

/****** INSERT EMPLOYEE  END **********************************************************/


/****** Verify Enrollment** **********************************************************/
PROCEDURE GET_ENROLLMENT(cvENROLL OUT ENROLLCURSOR,employeeid IN VARCHAR2,birthyear IN VARCHAR2,email IN VARCHAR2,lname IN VARCHAR2,annexkey IN VARCHAR2)
IS BEGIN
   OPEN cvENROLL FOR
           SELECT U.USR_KEY, USR_PASSWORD, USR_FIRST_NAME, USR_LAST_NAME, lower(USR_EMAIL) as USR_EMAIL, USR_TITLE, USR_PRIMARY_PHONE,
            USR_ALTERNATE_PHONE, USR_FAX, USR_STATUS, USR_CREATEDBY, USR_CREATED, USR_MODIFIED, USR_MODIFIEDBY,
             USR_NAME, USR_NEW, USR_NOTES, USR_LOGON, USR_EMP_ID, USR_PWD_EXPIRES,D.ANX_KEY ANNEX_KEY, D.DEP_KEY,  A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
             A.ANX_DESCRIPTION as ANNEXDESC,D.DEP_DESCRIPTION AS Department,'' AS JOB_POSITION,E.SPVSR_NAME AS SPVR_NAME,E.EMAIL_ID AS SPVR_EMAIL,
             E.ORIG_HIRE_DT AS HIRE_DATE,E.BIRTH_DT AS BIRTH_DATE
        FROM ACCOUNTS.USERS U 
        INNER JOIN TRACKING_ACCTS.USERS UU ON U.USR_KEY = UU.TRU_KEY
            INNER JOIN ANNEX_DEPARTMENT D ON UU.DEP_KEY = D.DEP_KEY
                INNER JOIN ANNEX A ON D.ANX_KEY = A.ANX_KEY
                  INNER JOIN EMPL E ON E.USR_KEY=U.USR_KEY
        WHERE USR_EMP_ID = employeeid 
        AND EXTRACT(YEAR FROM BIRTH_DT)=birthyear
        AND D.ANX_KEY = annexkey
        /*AND lower(USR_EMAIL)=lower(email) */
        AND lower(USR_LAST_NAME)=lower(lname) ; 
      
END GET_ENROLLMENT;

PROCEDURE GET_ENROLLMENT(cvENROLL OUT ENROLLCURSOR,employeeid IN VARCHAR2)
IS BEGIN
   OPEN cvENROLL FOR
           SELECT U.USR_KEY, USR_PASSWORD, USR_FIRST_NAME, USR_LAST_NAME, lower(USR_EMAIL) as USR_EMAIL, USR_TITLE, USR_PRIMARY_PHONE,
            USR_ALTERNATE_PHONE, USR_FAX, USR_STATUS, USR_CREATEDBY, USR_CREATED, USR_MODIFIED, USR_MODIFIEDBY,
             USR_NAME, USR_NEW, USR_NOTES, USR_LOGON, USR_EMP_ID, USR_PWD_EXPIRES,D.ANX_KEY ANNEX_KEY, D.DEP_KEY,  A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
             A.ANX_DESCRIPTION as ANNEXDESC,D.DEP_DESCRIPTION AS Department,'' AS JOB_POSITION,E.SPVSR_NAME AS SPVR_NAME,E.EMAIL_ID AS SPVR_EMAIL,
             E.ORIG_HIRE_DT AS HIRE_DATE,E.BIRTH_DT AS BIRTH_DATE
        FROM ACCOUNTS.USERS U 
        INNER JOIN TRACKING_ACCTS.USERS UU ON U.USR_KEY = UU.TRU_KEY
            INNER JOIN ANNEX_DEPARTMENT D ON UU.DEP_KEY = D.DEP_KEY
                INNER JOIN ANNEX A ON D.ANX_KEY = A.ANX_KEY
                  INNER JOIN EMPL E ON E.USR_KEY=U.USR_KEY
        WHERE U.USR_KEY = employeeid; 
      
END GET_ENROLLMENT;


/****** Verify Enrollment END** **********************************************************/


/****** UPDATE PROFILE  START **********************************************************/
PROCEDURE UPDATE_PROFILE(employeeid IN VARCHAR2,phonenumber IN VARCHAR2, email IN VARCHAR2, secondemail  IN VARCHAR2, status IN NUMBER,secemailnotify IN CHAR)
IS BEGIN
    UPDATE EPORTAL.EMPLOYEES E
    SET E.PHONE_NUMBER = phonenumber,
         E.EMAIL=lower(UPDATE_PROFILE.email),
        E.SECONDARY_EMAIL =lower(secondemail),
        E.STATUS = UPDATE_PROFILE.status,
        E.SECONDARY_EMAIL_NOTIFY=secemailnotify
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
          SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, ANNEX_KEY, D.DEP_KEY, JOB_POSITION,
    SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT FROM EPORTAL.EMPLOYEES E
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
       SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, ANNEX_KEY, D.DEP_KEY, JOB_POSITION,
    SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT FROM EPORTAL.EMPLOYEES E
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
            AND (RM.IS_VIEW = 1 OR RM.IS_ADD = 1 OR RM.IS_EDIT = 1 OR RM.IS_DELETE = 1)
            ; 
      
END GET_EMPLOYEE_PERMISSIONS;


/****** GET EMPLOYEEs By ROLE ID ** **********************************************************/
PROCEDURE GET_EMPLOYEES_BY_ROLE_ID(roleId IN NUMBER, cvEMP OUT EMPCURSOR)
IS BEGIN
   OPEN cvEMP FOR
   SELECT E.EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, ANNEX_KEY, D.DEP_KEY, JOB_POSITION,
    SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department,(select MAX(CHANGE_DT) from EPORTAL.PSWD_HISTORY where empl_id=E.EMPL_ID)LASTPSWD_CHANGE_DT 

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

END EMPLOYEE_UTILITIES;