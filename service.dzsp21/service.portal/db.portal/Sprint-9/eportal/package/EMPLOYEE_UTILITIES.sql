create or replace PACKAGE         EMPLOYEE_UTILITIES AS
/******************************************************************************
   NAME:       EMPLOYEE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                   1. Created this package.
******************************************************************************/
/****** GET EMPLOYEE START **********************************************************/
TYPE EMPLOYEERECORD IS RECORD
(
empid EPORTAL.EMPLOYEES.EMPL_ID%TYPE,
fname EPORTAL.EMPLOYEES.FIRST_NAME%TYPE,
lname EPORTAL.EMPLOYEES.LAST_NAME%TYPE,
pwd EPORTAL.EMPLOYEES.PASSWORD%TYPE,
email EPORTAL.EMPLOYEES.EMAIL%TYPE,
secemail EPORTAL.EMPLOYEES.SECONDARY_EMAIL%TYPE,
phoneno EPORTAL.EMPLOYEES.PHONE_NUMBER%TYPE,
phonenotype EPORTAL.EMPLOYEES.PHONE_NUMBER_TYPEID%TYPE,
annxkey EPORTAL.EMPLOYEES.ANNEX_KEY%TYPE,
depkey EPORTAL.EMPLOYEES.DEP_KEY%TYPE,
jobposition EPORTAL.EMPLOYEES.JOB_POSITION%TYPE,
spvername EPORTAL.EMPLOYEES.SPVR_NAME%TYPE,
spvremail EPORTAL.EMPLOYEES.SPVR_EMAIL%TYPE,
empstatus EPORTAL.EMPLOYEES.STATUS%TYPE,
hiredt EPORTAL.EMPLOYEES.ORIG_HIRE_DT%TYPE,
registerdt EPORTAL.EMPLOYEES.REGISTRATION_DT%TYPE,
terminationdt  EPORTAL.EMPLOYEES.TERMINATION_DT%TYPE,
birthdt EPORTAL.EMPLOYEES.BIRTH_DT%TYPE,
secemialnotify EPORTAL.EMPLOYEES.SECONDARY_EMAIL_NOTIFY%TYPE,
failedregistrationattempt EPORTAL.EMPLOYEES.FAILED_REGISTRATION_ATTEMPT%TYPE,
failedlogin EPORTAL.EMPLOYEES.FAILED_LOGIN_ATTEMPT%TYPE,
lastlogon EPORTAL.EMPLOYEES.LAST_LOGON%TYPE,
faieldlogin EPORTAL.EMPLOYEES.FAILED_LOGIN_DT%TYPE,
annex VARCHAR2(100),
department  VARCHAR2(100),
annexdesc  VARCHAR2(200),
lastpswdchangedt EPORTAL.PSWD_HISTORY.CHANGE_DT%TYPE,
thumbprint  EPORTAL.EMPLOYEES.THUMB_PRINT%TYPE,
expirationdate EPORTAL.EMPLOYEES.EXPIRATION_DATE%TYPE,
issuerName EPORTAL.EMPLOYEES.ISSUER_NAME%TYPE
);

TYPE EMPCURSOR IS REF CURSOR RETURN EMPLOYEERECORD;

PROCEDURE GET_EMPLOYEES(cvEMP OUT EMPCURSOR);
/****** GET EMPLOYEE  END** **********************************************************/


/***** GET EMPLOYEE BY ID START ****************************************************/


PROCEDURE GET_EMPLOYEE_BY_ID(employeeid IN VARCHAR, cvEMP OUT EMPCURSOR);
	
/****** GET EMPLOYEE BY ID   END** **********************************************************/


/***** UPDATE EMPLOYEE START****************************************************/
PROCEDURE UPDATE_EMPLOYEE(employeeid IN VARCHAR2, phonenumber IN VARCHAR2, email IN VARCHAR2, secondemail IN VARCHAR2, status IN NUMBER, phonenumbertype IN VARCHAR2);

/***** UPDATE EMPLOYEE END ****************************************************/


/***** INSERT EMPLOYEE START****************************************************/

PROCEDURE INSERT_EMPLOYEE(employeeid IN VARCHAR2, fname IN VARCHAR2, lname IN VARCHAR2, password IN VARCHAR2, email IN VARCHAR2,
                          secondemail IN VARCHAR2, phonenumber IN VARCHAR2, annexkey IN VARCHAR2, depkey IN VARCHAR2, jobposition IN VARCHAR2,
                          spvrkey IN VARCHAR2, spvrname IN VARCHAR2, spvremail IN VARCHAR2, status IN NUMBER, hiredt IN TIMESTAMP, registerdt IN TIMESTAMP, terminatedt IN TIMESTAMP,
                          birthdt IN TIMESTAMP, secemailnotify IN CHAR, failedregattempt IN NUMBER, failedloginattempt IN NUMBER, lastlogon IN TIMESTAMP, failedlogindt IN TIMESTAMP,changepswddt IN TIMESTAMP,
                            phonenumbertype IN VARCHAR2,thumbprint IN VARCHAR2,expirationdate IN TIMESTAMP,issuername IN VARCHAR2);
                          
                          
/****** UPDATE_PROFILE ** **********************************************************/
PROCEDURE UPDATE_REGESTRATION(employeeid IN VARCHAR2, email IN VARCHAR2, status IN NUMBER,lname IN VARCHAR2,password IN VARCHAR2,phonenumber IN VARCHAR2, phonenumbertype IN VARCHAR2,thumbprint IN VARCHAR2,expirationdate IN TIMESTAMP,issuername IN VARCHAR2);
/****** UPDATE_PROFILE** **********************************************************/                          

/***** INSERT EMPLOYEE END ****************************************************/

/****** Verify Enrollment START **********************************************************/
TYPE ENROLLMENTRECORD IS RECORD
(
    USR_KEY	            ACCOUNTS.USERS.USR_KEY%TYPE,
    USR_PASSWORD	    ACCOUNTS.USERS.USR_PASSWORD%TYPE,
    USR_FIRST_NAME	    ACCOUNTS.USERS.USR_FIRST_NAME%TYPE,
    USR_LAST_NAME	    ACCOUNTS.USERS.USR_LAST_NAME%TYPE,
    USR_EMAIL	        ACCOUNTS.USERS.USR_EMAIL%TYPE,
    USR_TITLE	        ACCOUNTS.USERS.USR_TITLE%TYPE,
    USR_PRIMARY_PHONE	ACCOUNTS.USERS.USR_PRIMARY_PHONE%TYPE,
    USR_ALTERNATE_PHONE	ACCOUNTS.USERS.USR_ALTERNATE_PHONE%TYPE,
    USR_FAX	            ACCOUNTS.USERS.USR_FAX%TYPE,
    USR_STATUS	        ACCOUNTS.USERS.USR_STATUS%TYPE,
    USR_CREATEDBY	    ACCOUNTS.USERS.USR_CREATEDBY%TYPE,
    USR_CREATED         ACCOUNTS.USERS.USR_CREATED%TYPE,
    USR_MODIFIED	    ACCOUNTS.USERS.USR_MODIFIED%TYPE,
    USR_MODIFIEDBY      ACCOUNTS.USERS.USR_MODIFIEDBY%TYPE,
    USR_NAME            ACCOUNTS.USERS.USR_NAME%TYPE,
    USR_NEW             ACCOUNTS.USERS.USR_NEW%TYPE,
    USR_NOTES	        ACCOUNTS.USERS.USR_NOTES%TYPE,
    USR_LOGON	        ACCOUNTS.USERS.USR_LOGON%TYPE,
    USR_EMP_ID          ACCOUNTS.USERS.USR_EMP_ID%TYPE,
    USR_PWD_EXPIRES	ACCOUNTS.USERS.USR_PWD_EXPIRES%TYPE,
    ANNEX_KEY VARCHAR2(50),
    DEP_KEY  VARCHAR2(50),
    annex  VARCHAR2(50),
    annxdesc  VARCHAR2(50),
    deptdesc   VARCHAR2(50),
    jobposition   VARCHAR2(50),
    supname   VARCHAR2(50),
    supemail   VARCHAR2(60),
    hiredate TIMESTAMP,
    birthdate TIMESTAMP,
    supkey VARCHAR2(60)
);


TYPE ENROLLCURSOR IS REF CURSOR RETURN ENROLLMENTRECORD;

PROCEDURE GET_ENROLLMENT(cvENROLL OUT ENROLLCURSOR,employeeid IN VARCHAR2);
/****** Verify Enrollment** **********************************************************/

/****** UPDATE_PROFILE ** **********************************************************/
PROCEDURE UPDATE_PROFILE(employeeid IN VARCHAR2, phonenumber IN VARCHAR2, email IN VARCHAR2, secondemail  IN VARCHAR2, status IN NUMBER,secemailnotify IN CHAR,phonenumbertype IN VARCHAR2);
/****** UPDATE_PROFILE** **********************************************************/

/****** get prereg by id ** **********************************************************/
TYPE PREREGISTRATIONRECORD IS RECORD
(
  empid EPORTAL.PRE_REGISTRATION.EMPL_ID%TYPE,
  faieldregistrationdate EPORTAL.PRE_REGISTRATION.FAILED_REGISTRATION_ATTEMPT_DT%TYPE,
  failedregistrationattempt EPORTAL.PRE_REGISTRATION.FAILED_REGISTRATION_ATTEMPT%TYPE
);


TYPE PREREGCURSOR IS REF CURSOR RETURN PREREGISTRATIONRECORD;

PROCEDURE GET_PREREGISTRATION(cvPREREG OUT PREREGCURSOR,employeeid IN VARCHAR2);

/****** get prereg by id ** **********************************************************/

/****** insert/update prereg ** **********************************************************/

PROCEDURE UPSERT_PREREGISTRATION(cvPREREG OUT PREREGCURSOR,employeeid IN VARCHAR2,failedattemptdt IN TIMESTAMP);
/****** insert/update prereg ** **********************************************************/

/****** delete prereg ** **********************************************************/

PROCEDURE DELETE_PREREGISTRATION(employeeid IN VARCHAR2);
/****** delete prereg ** **********************************************************/

PROCEDURE UNLOCK_ACCOUNT(unlocktime IN NUMBER, status IN NUMBER,resetday IN NUMBER);

/****** DISABLE USER ACCOUNT ** **********************************************************/
PROCEDURE UPDATE_DISABLE_ACCOUNT(noofdays IN NUMBER, status IN NUMBER);
/****** DISABLE USER ACCOUNT ** **********************************************************/

/****** REMAINING DISABLE USER ACCOUNT ** **********************************************************/
PROCEDURE GET_REMAINING_DAYS_TO_DISABLE_ACCOUNT(cvREMAININDAYS OUT EMPCURSOR,activedays IN NUMBER,inactivedays IN NUMBER,status IN NUMBER);
/****** REMAINING DISABLE USER ACCOUNT ** **********************************************************/


/****** UPDATE LOGIN ACTIVITY ************************************************************/
PROCEDURE UPDATE_LOGIN_ACTIVITY(cvEMP OUT EMPCURSOR,employeeid IN VARCHAR2,failedloginattempt IN NUMBER, lastlogon IN TIMESTAMP, failedlogindt IN TIMESTAMP,status IN NUMBER);
/******  UPDATE LOGIN ACTIVITY ** **********************************************************/


/****** UPDATE_EMPLOYEE_PASSWORD ** **********************************************************/
PROCEDURE UPDATE_EMPLOYEE_PASSWORD(employeeid IN VARCHAR2, password IN VARCHAR2,maxpswdhistotymaintain IN NUMBER,outresult OUT NUMBER);
/******UPDATE_EMPLOYEE_PASSWORD** **********************************************************/


TYPE ROLE_MODULE_PERMISSION_RECORD IS RECORD
(
  EMPL_ID EPORTAL.EMPLOYEE_ROLES.EMPL_ID%TYPE,
  APP_ID EPORTAL.APPLICATION.APP_ID%TYPE,
  APP_NAME EPORTAL.APPLICATION.APP_NAME%TYPE,
  ROLE_ID EPORTAL.EMPLOYEE_ROLES.ROLE_ID%TYPE,
  ROLE_NAME EPORTAL.ROLE.ROLE_NAME%TYPE,
  MODULE_ID EPORTAL.ROLE_MODULE_MAPPING.MODULE_ID%TYPE,
  MODULE_NAME EPORTAL.MODULES.MODULE_NAME%TYPE,
  IS_VIEW EPORTAL.ROLE_MODULE_MAPPING.IS_VIEW%TYPE,
  IS_ADD EPORTAL.ROLE_MODULE_MAPPING.IS_ADD%TYPE,
  IS_EDIT EPORTAL.ROLE_MODULE_MAPPING.IS_EDIT%TYPE,
  IS_DELETE EPORTAL.ROLE_MODULE_MAPPING.IS_DELETE%TYPE,
  IS_DEFAULT  EPORTAL.ROLE.IS_DEFAULT%TYPE,
  IS_DEPARTMENT_BASE  EPORTAL.MODULES.IS_DEPARTMENT_BASE%TYPE,
  DEP_KEYS EPORTAL.EMPLOYEE_ROLES.DEP_KEYS%TYPE
);


TYPE PERMISSIONCURSOR IS REF CURSOR RETURN ROLE_MODULE_PERMISSION_RECORD;


/****** GET EMPLOYEE APPLICATION, ROLE & MODULE MAPPINGS ** **********************************************************/
PROCEDURE GET_EMPLOYEE_PERMISSIONS(employeeid IN VARCHAR2, cvPERMISSIONCURSOR OUT PERMISSIONCURSOR);
/****** GET EMPLOYEE APPLICATION, ROLE & MODULE MAPPINGS ** **********************************************************/

/****** GET EMPLOYEEs By ROLE ID ** **********************************************************/
PROCEDURE GET_EMPLOYEES_BY_ROLE_ID(roleId IN NUMBER, cvEMP OUT EMPCURSOR);
/****** GET EMPLOYEEs By ROLE ID ** **********************************************************/


TYPE PSWDHISTORY_RECORD IS RECORD
(
  EMPL_ID EPORTAL. PSWD_HISTORY.EMPL_ID%TYPE,
  pwd EPORTAL.PSWD_HISTORY.PASSWORD%TYPE,
  changedt EPORTAL.PSWD_HISTORY.CHANGE_DT%TYPE
);
TYPE PSWDHISTORYCURSOR IS REF CURSOR RETURN PSWDHISTORY_RECORD;


PROCEDURE TERMINATE_EMPLOYEES(cvEMP OUT SYS.ODCIVARCHAR2LIST);

/****** GET EMPLOYEE  Pagination filter and search  start** **********************************************************/
TYPE EMPLRECORD IS REF CURSOR;
PROCEDURE GET_EMPLOYEES(cvEMP OUT EMPLRECORD,searchkey IN VARCHAR2,sortcolumn IN VARCHAR2,
sortdirection IN VARCHAR2,pageindex IN NUMBER,pagesize IN NUMBER,
fname IN VARCHAR2, lname IN VARCHAR2, email IN VARCHAR2, annexkey IN VARCHAR2,
depkey IN VARCHAR2, jobposition IN VARCHAR2, spvrname IN VARCHAR2,
status IN VARCHAR2,startdate IN TIMESTAMP,enddate IN TIMESTAMP,totalrecord OUT NUMBER);
/****** GET EMPLOYEE  Pagination filter and search    END** **********************************************************/

/****** GET_EMPLOYEE_FILTER START **********************************************************/




TYPE EmployeeFilterCursor IS REF CURSOR ;


PROCEDURE GET_EMPLOYEE_FILTER(cvEmployeeFilter OUT EmployeeFilterCursor);
/****** GET_EMPLOYEE_FILTER START **********************************************************/

/***** UPDATE PKI DETAIL START****************************************************/
PROCEDURE UPDATE_PKI_DETAIL(employeeid IN VARCHAR2,thumbprint IN VARCHAR2,expirationdate in TIMESTAMP,issuername IN VARCHAR2);

/***** UPDATE PKI DETAIL  END ****************************************************/

/***** GET EMPLOYEE BY thumbprint START ****************************************************/


PROCEDURE GET_USER_BY_THUMB_PRINT(thumbprint IN VARCHAR, cvEMP OUT EMPCURSOR);
	
/****** GET EMPLOYEE BY thumbprint   END** **********************************************************/


END EMPLOYEE_UTILITIES;