create or replace PACKAGE         ANNEX_UTILITIES AS
/******************************************************************************
   NAME:       ANNEX_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                   1. Created this package.
******************************************************************************/
/****** ANNEX START **********************************************************/
TYPE ANNEXRECORD IS RECORD
(
anxKey EPORTAL.ANNEX.ANX_KEY%TYPE,
anxNo EPORTAL.ANNEX.ANX_NO%TYPE,
anxDesc EPORTAL.ANNEX.ANX_DESCRIPTION%TYPE,
annexs VARCHAR2(20)
);

TYPE ANXCURSOR IS REF CURSOR RETURN ANNEXRECORD;

PROCEDURE GET_ANNEXES(cvANX OUT ANXCURSOR);
/****** ANNEX END** **********************************************************/


/***** ANNEX - DEPT START ****************************************************/
TYPE AnxDepRecord IS RECORD
(
anxKey              EPORTAL.ANNEX_DEPARTMENT.ANX_KEY%TYPE,
anxNo              EPORTAL.ANNEX_DEPARTMENT.ANX_NO%TYPE,
anxDesc             VARCHAR2(350)  ,
depKey              EPORTAL.ANNEX_DEPARTMENT.DEP_KEY%TYPE,
depDesc              EPORTAL.ANNEX_DEPARTMENT.DEP_DESCRIPTION%TYPE,
anxDep              VARCHAR2(350)          
);

TYPE AnxDepCursor IS REF CURSOR RETURN AnxDepRecord;

PROCEDURE GET_ANXDEPT(cvAnxDep OUT AnxDepCursor);



END ANNEX_UTILITIES;