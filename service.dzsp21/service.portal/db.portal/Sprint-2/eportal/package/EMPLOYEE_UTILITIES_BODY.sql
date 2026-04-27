create or replace PACKAGE BODY  EMPLOYEE_UTILITIES AS

/****** EMPLOYEE START **********************************************************/
PROCEDURE GET_EMPLOYEES(cvEMP OUT EMPCURSOR)
IS BEGIN
   OPEN cvEMP FOR
   SELECT EMPL_ID, FIRST_NAME, LAST_NAME, PASSWORD, lower(EMAIL) as EMAIL,lower(SECONDARY_EMAIL) as SECONDARY_EMAIL, PHONE_NUMBER, ANNEX_KEY, D.DEP_KEY, JOB_POSITION,
    SPVR_NAME, SPVR_EMAIL, STATUS, ORIG_HIRE_DT, REGISTRATION_DT, TERMINATION_DT,BIRTH_DT, SECONDARY_EMAIL_NOTIFY, 
    FAILED_REGISTRATION_ATTEMPT, FAILED_LOGIN_ATTEMPT, LAST_LOGON, FAILED_LOGIN_DT, A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEX,
     A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department FROM EPORTAL.EMPLOYEES E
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
      A.ANX_DESCRIPTION as ANNEXDESC,D.ANX_NO || ' - ' || D.DEP_DESCRIPTION AS Department FROM EPORTAL.EMPLOYEES E
    INNER JOIN EPORTAL.ANNEX A ON  A.ANX_KEY=E.ANNEX_KEY
    INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=E.DEP_KEY  WHERE e.EMPL_ID = employeeid;

END GET_EMPLOYEE_BY_ID;

/****** EMPLOYEE BY ID  END **********************************************************/


/****** UPDATE EMPLOYEE  START **********************************************************/
PROCEDURE UPDATE_EMPLOYEE(employeeid IN VARCHAR2,phonenumber IN VARCHAR2, email IN VARCHAR2, secondemail  IN VARCHAR2, status IN NUMBER)    
IS BEGIN    
    UPDATE EPORTAL.EMPLOYEES E
    SET E.PHONE_NUMBER = phonenumber,
         E.EMAIL=lower(UPDATE_EMPLOYEE.email),
        E.SECONDARY_EMAIL = lower(secondemail) ,
        E.STATUS =UPDATE_EMPLOYEE.status
    WHERE E.EMPL_ID = employeeid; 
    COMMIT;    
    dbms_output.Put_line(1);
END UPDATE_EMPLOYEE;

/****** UPDATE EMPLOYEE  END **********************************************************/


/****** INSERT EMPLOYEE  START **********************************************************/
PROCEDURE INSERT_EMPLOYEE(employeeid IN VARCHAR2, fname IN VARCHAR2, lname IN VARCHAR2, password IN VARCHAR2, email IN VARCHAR2,
                          secondemail IN VARCHAR2,phonenumber IN VARCHAR2, annexkey IN VARCHAR2, depkey IN VARCHAR2, jobposition IN VARCHAR2,
                          spvrname IN VARCHAR2, spvremail IN VARCHAR2, status IN NUMBER, hiredt IN DATE, registerdt IN DATE, terminatedt IN DATE,
                          birthdt IN DATE, secemailnotify IN CHAR, failedregattempt IN NUMBER, failedloginattempt IN NUMBER, lastlogon IN DATE, failedlogindt IN DATE)
IS BEGIN
   INSERT INTO EPORTAL.EMPLOYEES
   VALUES (
     employeeid, fname, lname, password,lower(email), lower(secondemail), phonenumber, annexkey, depkey, jobposition, spvrname, spvremail, status, hiredt,
     registerdt, terminatedt, birthdt, secemailnotify, failedregattempt, failedloginattempt, lastlogon, failedlogindt
   ); 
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
        /*AND lower(USR_EMAIL)=lower(email)*/ 
        AND lower(USR_LAST_NAME)=lower(lname) ; 
      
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


END EMPLOYEE_UTILITIES;