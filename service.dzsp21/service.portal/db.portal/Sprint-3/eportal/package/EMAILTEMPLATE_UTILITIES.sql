create or replace PACKAGE         EMAILTEMPLATE_UTILITIES AS
/******************************************************************************
   NAME:       EMAILTEMPLATE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                   1. Created this package.
******************************************************************************/
/****** REMAINING EMAILTEMPLATE START **********************************************************/
TYPE EMAILTEMPLATERECORD IS RECORD
(

ID   EPORTAL.EMAILTEMPLATE.ID%TYPE,
TEMPLATENAME   EPORTAL.EMAILTEMPLATE.TEMPLATENAME%TYPE,
SUBJECT   EPORTAL.EMAILTEMPLATE.SUBJECT%TYPE,
MESSAGE   EPORTAL.EMAILTEMPLATE.MESSAGE%TYPE,
APPLICATIONTYPE   EPORTAL.EMAILTEMPLATE.APPLICATIONTYPE%TYPE,
REPLACETAGS   EPORTAL.EMAILTEMPLATE.REPLACETAGS%TYPE
);

TYPE TEMPLATECURSOR IS REF CURSOR RETURN EMAILTEMPLATERECORD;

/***** GET EMAILTEMPLATE BY ID START ****************************************************/

PROCEDURE GET_EMAILTEMPLATE_BY_NAME(templateName IN VARCHAR, cvTemplate OUT TEMPLATECURSOR);

/****** GET EMAILTEMPLATE BY ID   END** **********************************************************/

END EMAILTEMPLATE_UTILITIES;

