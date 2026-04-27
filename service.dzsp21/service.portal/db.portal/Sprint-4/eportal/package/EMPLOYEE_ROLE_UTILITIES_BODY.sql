create or replace PACKAGE BODY   EMPLOYEE_ROLE_UTILITIES AS
/******************************************************************************
   NAME:       EMPLOYEE_ROLE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                1. Created this package body.
******************************************************************************/

/****** Get APPLICATIO SETTING START **********************************************************/
PROCEDURE GET_EMPLOYEE_ROLE(cvEmpRole OUT EMPROLECURSOR,rolename IN VARCHAR,applicationame IN VARCHAR)
IS BEGIN
   OPEN cvEmpRole FOR

       SELECT  '' as EMPROLE_ID, '' as EMPL_ID,ROLE_ID,'' as MODIFIED,'' as MODIFIEDBY,'' as ASSIGN_DT,'' as EXPIRE_DT,r.APP_ID,ROLE_NAME,APP_NAME
           from ROLE r 
            inner join APPLICATION a on r.APP_ID=a.APP_ID 
    where a.APP_NAME=applicationame and r.ROLE_NAME=rolename;




END GET_EMPLOYEE_ROLE;
/****** Get APPLICATIO SETTING END **********************************************************/

PROCEDURE GET_EMPLOYEE_ROLE_BY_ROLEID(roleid IN NUMBER, cvEmpRole OUT EMPROLECURSOR)
IS BEGIN
   OPEN cvEmpRole FOR

SELECT  
        E.EMPROLE_ID
        ,E.EMPL_ID
        ,E.ROLE_ID
        ,E.MODIFIED
        ,E.MODIFIEDBY
        ,E.ASSIGN_DT
        ,E.EXPIRE_DT
        ,R.APP_ID
        ,R.ROLE_NAME
        ,A.APP_NAME
FROM EMPLOYEE_ROLES E 
INNER JOIN EPORTAL.ROLE R ON E.ROLE_ID = R.ROLE_ID
INNER JOIN EPORTAL.APPLICATION A ON A.APP_ID = R.APP_ID
WHERE E.ROLE_ID = roleid;

END GET_EMPLOYEE_ROLE_BY_ROLEID;

PROCEDURE DELETE_EMPLOYEE_ROLE_BY_ROLEID(roleid IN NUMBER)
IS BEGIN
    -- Delete assigned Employees to that Role
    DELETE FROM EPORTAL.EMPLOYEE_ROLES  WHERE ROLE_ID = roleid;

COMMIT;
END DELETE_EMPLOYEE_ROLE_BY_ROLEID;

PROCEDURE INSERT_EMPLOYEE_ROLE(
  employeeid IN VARCHAR2 ,
  roleid IN NUMBER,
  modifeddate IN TIMESTAMP ,
  modificationby VARCHAR2,
  assigndate TIMESTAMP,
  expiredate  TIMESTAMP)
IS
BEGIN

  INSERT INTO employee_roles (
    empl_id,
    role_id,
    modified,
    modifiedby,
    assign_dt,
    expire_dt
) VALUES (
    employeeid,
    roleid,
    modifeddate,
    modificationby,
    assigndate,
    expiredate

);
COMMIT;  
END INSERT_EMPLOYEE_ROLE ; 



END EMPLOYEE_ROLE_UTILITIES;