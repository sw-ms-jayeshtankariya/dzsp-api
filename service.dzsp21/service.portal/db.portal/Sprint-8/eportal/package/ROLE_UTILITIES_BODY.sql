create or replace PACKAGE BODY   ROLE_UTILITIES AS
/******************************************************************************
   NAME:       ROLE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                1. Created this package body.
******************************************************************************/

/****** Get ROLE START **********************************************************/
PROCEDURE GET_ROLE(cvRole OUT ROLECURSOR,rolename IN VARCHAR2,roleid IN NUMBER, appIds IN SYS.ODCINUMBERLIST)
IS 
BEGIN
DECLARE appId_count NUMBER := appIds.COUNT;
BEGIN
     OPEN cvRole FOR
        SELECT
                role_id,
                role_name,
                app_id,
                role_description,
                status,
                is_deleted,
                is_default,
                created_date,
                created_by,
                modified_date,
                modified_by,
                --0 AS IS_DEPARTMENT_BASE
              (CASE WHEN GET_IS_DEPARTMENT_BASE(ROLE_ID) > 0 THEN 1 ELSE 0 END) AS IS_DEPARTMENT_BASE,
              is_admin,
              is_auto_assign
            FROM
            EPORTAL.ROLE 
            WHERE 
            is_deleted in ('n', 'N')
            AND (roleid IS NULL OR role_id = roleid)
            AND (rolename IS NULL OR UPPER(role_name) = UPPER(rolename))
            AND (appId_count = 0  OR app_id in (select * from table(appIds)))
             
            ;
END;   
END GET_ROLE;
/****** Get ROLE SETTING END **********************************************************/

/****** Get INSERT_ROLE START **********************************************************/
PROCEDURE INSERT_ROLE(   
  rolename IN VARCHAR2 ,
  appid IN NUMBER,
  roledesc IN VARCHAR2 ,
  status IN NUMBER,
  creatby IN VARCHAR2,
  modifyby VARCHAR2, roleid OUT NUMBER)
IS
BEGIN

INSERT INTO ROLE (ROLE_NAME,APP_ID,ROLE_DESCRIPTION,STATUS,CREATED_BY,MODIFIED_BY) VALUES (rolename,appid,roledesc,INSERT_ROLE.status,creatby,modifyby)
RETURNING ROLE_ID into roleid ;

COMMIT;  
END INSERT_ROLE ; 

/****** Get INSERT_ROLE END **********************************************************/

PROCEDURE UPDATE_ROLE(  
  roleid IN VARCHAR2,
  rolename IN VARCHAR2 ,
  appid IN NUMBER,
  roledesc IN VARCHAR2 ,
  status IN NUMBER,
  isdelete IN CHAR,
  modifyby VARCHAR2,
  modifydt IN TIMESTAMP)

IS
BEGIN

 UPDATE ROLE SET 
            ROLE_NAME=rolename,
            APP_ID=appid,
            ROLE_DESCRIPTION=roledesc,
            STATUS=UPDATE_ROLE.status,
            IS_DELETED=isdelete,
            MODIFIED_BY=modifyby,
            MODIFIED_DATE=modifydt
            where ROLE_ID=roleid;
            
IF UPPER(isdelete) = 'Y'  THEN       
    -- Delete Module Mapping of that Role
    DELETE FROM EPORTAL.ROLE_MODULE_MAPPING  WHERE ROLE_ID = roleid;
    
END IF;   
            
COMMIT;  
END UPDATE_ROLE ;


PROCEDURE GET_APPLICATION(cvAPP OUT APPCURSOR)
IS 
BEGIN
 OPEN cvAPP FOR

       select app_id,app_name from EPORTAL.APPLICATION;
       

END GET_APPLICATION;


END ROLE_UTILITIES;