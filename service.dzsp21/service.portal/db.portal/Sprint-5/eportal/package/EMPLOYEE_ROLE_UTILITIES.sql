create or replace PACKAGE   EMPLOYEE_ROLE_UTILITIES AS
/******************************************************************************
   NAME:       EMPLOYEE_ROLE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/26/2023                   1. Created this package.
******************************************************************************/
/****** Get EMPLOYEE_ROLE START **********************************************************/
TYPE EMPROLERECORD IS RECORD
(
emproleid  EPORTAL.EMPLOYEE_ROLES.EMPROLE_ID%TYPE, 
employeeid  EPORTAL.EMPLOYEE_ROLES.EMPL_ID   %TYPE,
roleid  EPORTAL.EMPLOYEE_ROLES.ROLE_ID    %TYPE,
modifeddate  EPORTAL.EMPLOYEE_ROLES.MODIFIED  %TYPE,
modificationby  EPORTAL.EMPLOYEE_ROLES.MODIFIEDBY%TYPE, 
assigndate  EPORTAL.EMPLOYEE_ROLES.ASSIGN_DT %TYPE,
expiredate  EPORTAL.EMPLOYEE_ROLES.EXPIRE_DT %TYPE,
depkeys EPORTAL.EMPLOYEE_ROLES.DEP_KEYS %TYPE,
appid NUMBER,
rolename VARCHAR(50),
applicationame VARCHAR(50),
status EPORTAL.ROLE.STATUS%TYPE
);

TYPE EMPROLECURSOR IS REF CURSOR RETURN EMPROLERECORD;

PROCEDURE GET_EMPLOYEE_ROLE(cvEmpRole OUT EMPROLECURSOR,rolename IN VARCHAR,applicationame IN VARCHAR);
/******  Get EMPLOYEE_ROLE  END** **********************************************************/

PROCEDURE GET_EMPLOYEE_ROLE_BY_ROLEID(roleid IN NUMBER, cvEmpRole OUT EMPROLECURSOR);

PROCEDURE GET_EMPLOYEE_ROLE_BY_EMPLID_ROLEID(roleid IN NUMBER, employeeid IN VARCHAR, cvEmpRole OUT EMPROLECURSOR);

PROCEDURE DELETE_EMPLOYEE_ROLE_BY_ROLEID(roleid IN NUMBER);

PROCEDURE INSERT_EMPLOYEE_ROLE(   
  employeeid IN VARCHAR2 ,
  roleid IN NUMBER,
  modifeddate IN TIMESTAMP ,
  modificationby VARCHAR2,
  assigndate TIMESTAMP,
  expiredate  TIMESTAMP);


PROCEDURE UPSERT_EMPLOYEE_ROLES_MAPPING(roleData IN EMPLOYEE_ROLE_TABLE_TYPE);

END EMPLOYEE_ROLE_UTILITIES;