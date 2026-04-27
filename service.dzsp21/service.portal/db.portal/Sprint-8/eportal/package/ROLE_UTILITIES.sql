create or replace PACKAGE   ROLE_UTILITIES AS
/******************************************************************************
   NAME:       EMPLOYEE_ROLE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/26/2023                   1. Created this package.
******************************************************************************/
/****** Get ROLE START **********************************************************/
TYPE ROLERECORD IS RECORD
(
roleid  EPORTAL.ROLE.ROLE_ID%TYPE, 
rolename  EPORTAL.ROLE.ROLE_NAME%TYPE, 
appid  EPORTAL.ROLE.APP_ID%TYPE, 
roledesc  EPORTAL.ROLE.ROLE_DESCRIPTION%TYPE, 
status  EPORTAL.ROLE.STATUS%TYPE, 
isdelete  EPORTAL.ROLE.IS_DELETED%TYPE, 
isdefault  EPORTAL.ROLE.IS_DEFAULT%TYPE, 
createdt  EPORTAL.ROLE.CREATED_DATE%TYPE, 
creatby  EPORTAL.ROLE.CREATED_BY%TYPE, 
modifydt EPORTAL.ROLE.MODIFIED_DATE%TYPE,
modifyby EPORTAL.ROLE.MODIFIED_BY%TYPE,
isdepartmentbase EPORTAL.MODULES.IS_DEPARTMENT_BASE%TYPE,
isadmin EPORTAL.ROLE.IS_ADMIN%TYPE,
isautoassign EPORTAL.ROLE.IS_AUTO_ASSIGN%TYPE
);


TYPE ROLECURSOR IS REF CURSOR RETURN ROLERECORD;

PROCEDURE GET_ROLE(cvRole OUT ROLECURSOR,rolename IN VARCHAR2,roleid IN NUMBER, appIds IN SYS.ODCINUMBERLIST);
/******  Get ROLE  END** **********************************************************/


/****** Get INSERT_ROLE START **********************************************************/

PROCEDURE INSERT_ROLE(   
  rolename IN VARCHAR2 ,
  appid IN NUMBER,
  roledesc IN VARCHAR2 ,
   status IN NUMBER,
  creatby IN VARCHAR2,
  modifyby VARCHAR2, 
  roleid OUT NUMBER);

/****** Get INSERT_ROLE END **********************************************************/

/****** Get UPDATE_ROLE START **********************************************************/

PROCEDURE UPDATE_ROLE(  
  roleid IN VARCHAR2,
  rolename IN VARCHAR2 ,
  appid IN NUMBER,
  roledesc IN VARCHAR2 ,
  status IN NUMBER,
  isdelete IN CHAR,
  modifyby VARCHAR2,
   modifydt IN TIMESTAMP);

/****** Get UPDATE_ROLE END **********************************************************/


/****** Get GET_APPLICATION START **********************************************************/

TYPE APPRECORD IS RECORD
(
appid  EPORTAL.APPLICATION.APP_ID%TYPE, 
appname  EPORTAL.APPLICATION.APP_NAME%TYPE
);

TYPE APPCURSOR IS REF CURSOR RETURN APPRECORD;
PROCEDURE GET_APPLICATION(cvAPP OUT APPCURSOR);
/****** Get GET_APPLICATION END **********************************************************/

END ROLE_UTILITIES;