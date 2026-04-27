create or replace PACKAGE         GROUPS_APPROVERS_UTILITIES AS
/******************************************************************************
   NAME:       GROUPS_APPROVERS_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/08/2023                   1. Created this package.
******************************************************************************/
/****** GROUPS_APPROVERS START **********************************************************/
TYPE GROUPS_APPROVERSRECORD IS RECORD
(
GRP_KEY   EPORTAL.GROUPS.GRP_KEY%TYPE,
GRP_TYPE   EPORTAL.GROUPS.GRP_TYPE%TYPE,
GRP_NAME   EPORTAL.GROUPS.GRP_NAME%TYPE,
USERS      NUMBER,
STATUS     EPORTAL.GROUPS.STATUS%TYPE,
CREATED_BY   EPORTAL.GROUPS.CREATED_BY%TYPE,
CREATED_DATE   EPORTAL.GROUPS.CREATED_DATE%TYPE,
MODIFIED_BY   EPORTAL.GROUPS.MODIFIED_BY%TYPE,
MODIFIED_DATE   EPORTAL.GROUPS.MODIFIED_DATE%TYPE
);

TYPE GRPCURSOR IS REF CURSOR RETURN GROUPS_APPROVERSRECORD;

/***** GET GROUPS START ****************************************************/


/****** GROUPS_APPROVERS START **********************************************************/
TYPE GROUPS_USERSRECORD IS RECORD
(
EMPL_ID EPORTAL.EMPLOYEES.EMPL_ID%TYPE,
FIRST_NAME EPORTAL.EMPLOYEES.FIRST_NAME%TYPE,
LAST_NAME EPORTAL.EMPLOYEES.LAST_NAME%TYPE,
ANNEX_KEY EPORTAL.EMPLOYEES.ANNEX_KEY%TYPE,
annex VARCHAR2(100),
DEP_KEY EPORTAL.EMPLOYEES.DEP_KEY%TYPE,
department  VARCHAR2(100)
);

TYPE USERCURSOR IS REF CURSOR RETURN GROUPS_USERSRECORD;

/***** GET GROUPS START ****************************************************/

PROCEDURE GET_GROUPS(groupname IN VARCHAR2, cvGROUPS OUT GRPCURSOR);

/****** GET GROUPS END** **********************************************************/

PROCEDURE GET_GROUP_BY_ID(grpkey IN VARCHAR2, cvGROUPS OUT GRPCURSOR, cvUSERS OUT USERCURSOR);

PROCEDURE UPSERT_GROUP(grpkey IN VARCHAR2, groupname IN VARCHAR2, grouptype IN VARCHAR2, status IN NUMBER, createdby IN VARCHAR2, modifiedby IN VARCHAR2, p_return_id OUT VARCHAR2);

PROCEDURE ADD_GROUP_APPROVERS(grpkey IN VARCHAR2,empl_ids SYS.ODCIVARCHAR2LIST);

PROCEDURE DELETE_GROUP_BY_ID(grpkey IN VARCHAR2, modifiedby IN VARCHAR2);

END GROUPS_APPROVERS_UTILITIES;