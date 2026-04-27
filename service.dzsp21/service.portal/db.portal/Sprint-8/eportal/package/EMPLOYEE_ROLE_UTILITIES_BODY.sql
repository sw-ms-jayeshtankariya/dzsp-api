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
PROCEDURE GET_EMPLOYEE_ROLE(cvEmpRole OUT EMPROLECURSOR)
IS BEGIN
   OPEN cvEmpRole FOR

       SELECT  '' as EMPROLE_ID, '' as EMPL_ID,ROLE_ID,'' as MODIFIED,'' as MODIFIEDBY,'' as ASSIGN_DT,'' as EXPIRE_DT,r.APP_ID,ROLE_NAME,APP_NAME, '' AS DEP_KEYS,
       1 AS STATUS
           from ROLE r 
            inner join APPLICATION a on r.APP_ID=a.APP_ID 
    where
    --a.APP_NAME IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(applicationame))) 
    --and r.ROLE_NAME IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(rolename)))
     r.IS_AUTO_ASSIGN=1;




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
        ,E.DEP_KEYS
        ,R.STATUS
FROM EMPLOYEE_ROLES E 
INNER JOIN EPORTAL.ROLE R ON E.ROLE_ID = R.ROLE_ID
INNER JOIN EPORTAL.APPLICATION A ON A.APP_ID = R.APP_ID
WHERE E.ROLE_ID = roleid;

END GET_EMPLOYEE_ROLE_BY_ROLEID;

PROCEDURE GET_EMPLOYEE_ROLE_BY_EMPLID_ROLEID(roleid IN NUMBER, employeeid IN VARCHAR, cvEmpRole OUT EMPROLECURSOR)
IS BEGIN
   OPEN cvEmpRole FOR

SELECT  
        E.EMPROLE_ID
        ,E.EMPL_ID
        ,E.ROLE_ID
        ,E.MODIFIED
        ,E.MODIFIEDBY
        ,TRUNC(E.ASSIGN_DT) AS ASSIGN_DT
        ,TRUNC(E.EXPIRE_DT) AS EXPIRE_DT
        ,R.APP_ID
        ,R.ROLE_NAME
        ,A.APP_NAME
        ,E.DEP_KEYS
        ,R.STATUS
FROM EMPLOYEE_ROLES E 
INNER JOIN EPORTAL.ROLE R ON E.ROLE_ID = R.ROLE_ID
INNER JOIN EPORTAL.APPLICATION A ON A.APP_ID = R.APP_ID
WHERE
(roleid IS NULL OR E.ROLE_ID = roleid)
AND
(employeeid IS NULL OR E.EMPL_ID = employeeid)
AND (E.EXPIRE_DT IS NULL OR TRUNC(E.EXPIRE_DT) >= TRUNC(CURRENT_DATE)) 
--AND (TRUNC(E.ASSIGN_DT) <= TRUNC(CURRENT_DATE)) 
;

END GET_EMPLOYEE_ROLE_BY_EMPLID_ROLEID;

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



PROCEDURE UPSERT_EMPLOYEE_ROLES_MAPPING(roleData IN EMPLOYEE_ROLE_TABLE_TYPE)
IS BEGIN
DECLARE select_count NUMBER;
BEGIN

FOR i IN 1 .. roleData.COUNT
LOOP
    SELECT COUNT(E.EMPROLE_ID) into select_count from EPORTAL.EMPLOYEE_ROLES E where E.ROLE_ID = roleData(i).roleid AND E.EMPL_ID = roleData(i).employeeid;
     IF select_count > 0 THEN
        UPDATE EPORTAL.EMPLOYEE_ROLES SET 
         EXPIRE_DT = roleData(i).expiredate
        ,ASSIGN_DT = roleData(i).assigndate
        ,MODIFIEDBY = roleData(i).modifiedby
        ,MODIFIED = CURRENT_TIMESTAMP
        ,DEP_KEYS = roleData(i).depkeys
        WHERE ROLE_ID = roleData(i).roleid AND EMPL_ID = roleData(i).employeeid;
     ELSE
         INSERT INTO EPORTAL.EMPLOYEE_ROLES 
         (EMPROLE_ID, EMPL_ID, ROLE_ID, MODIFIED, MODIFIEDBY, ASSIGN_DT, EXPIRE_DT, DEP_KEYS)
         VALUES (
          roleData(i).emproleid
         ,roleData(i).employeeid
         ,roleData(i).roleid
         ,roleData(i).modifieddate
         ,roleData(i).modifiedby
         ,roleData(i).assigndate
         ,roleData(i).expiredate
         ,roleData(i).depkeys
         );
     END IF;
END LOOP;
-- Commit the transaction
    COMMIT;
END;

END UPSERT_EMPLOYEE_ROLES_MAPPING;

PROCEDURE GET_ADMIN_USERS_BY_APPIDS(cvAdminUsers OUT ADMINEMPROLECURSOR, appIds IN SYS.ODCINUMBERLIST)
IS 
BEGIN
DECLARE appId_count NUMBER := appIds.COUNT;
BEGIN
     OPEN cvAdminUsers FOR
        SELECT  
         E.EMPL_ID
        ,E.FIRST_NAME
        ,E.LAST_NAME
        ,E.EMAIL
        ,E.SECONDARY_EMAIL
        ,E.SECONDARY_EMAIL_NOTIFY
        ,ER.ROLE_ID
        ,R.ROLE_NAME
        --,ER.ASSIGN_DT
        --,ER.EXPIRE_DT
        ,R.APP_ID
        ,A.APP_NAME
     --   ,R.STATUS
FROM EMPLOYEES E
INNER JOIN EMPLOYEE_ROLES ER ON ER.EMPL_ID = E.EMPL_ID
INNER JOIN EPORTAL.ROLE R ON ER.ROLE_ID = R.ROLE_ID
INNER JOIN EPORTAL.APPLICATION A ON A.APP_ID = R.APP_ID
WHERE E.STATUS = 1
AND (appId_count = 0  OR R.APP_ID in (select * from table(appIds)))
--AND ( R.APP_ID in (1))
AND ((TRUNC(ER.ASSIGN_DT) <= TRUNC(CURRENT_DATE)) AND (ER.EXPIRE_DT IS NULL OR TRUNC(ER.EXPIRE_DT) >= TRUNC(CURRENT_DATE)) )
AND R.ROLE_NAME IN ('ADMIN')
;
END;   

END GET_ADMIN_USERS_BY_APPIDS;


END EMPLOYEE_ROLE_UTILITIES;