create or replace PACKAGE         EMAILNOTIFICATION_UTILITIES AS
/******************************************************************************
   NAME:       ANNEX_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                   1. Created this package.
******************************************************************************/
/****** REMAINING EMAILNOTIFICATION START **********************************************************/
TYPE EMAILNOTIFICATIONRECORD IS RECORD
(

ID   EPORTAL.EMAILNOTIFICATION.ID%TYPE,
EMAILTEMPLATE_ID   EPORTAL.EMAILNOTIFICATION.EMAILTEMPLATE_ID%TYPE,
TO_EMAILID   EPORTAL.EMAILNOTIFICATION.TO_EMAILID%TYPE,
CC_EMAILID   EPORTAL.EMAILNOTIFICATION.CC_EMAILID%TYPE,
SUBJECT   EPORTAL.EMAILNOTIFICATION.SUBJECT%TYPE,
MESSAGE   EPORTAL.EMAILNOTIFICATION.MESSAGE%TYPE,
ISSENT   EPORTAL.EMAILNOTIFICATION.ISSENT%TYPE,
ERROR   EPORTAL.EMAILNOTIFICATION.ERROR%TYPE,
SENDDATETIME   EPORTAL.EMAILNOTIFICATION.SENDDATETIME%TYPE,
CREATEDDATE   EPORTAL.EMAILNOTIFICATION.CREATEDDATE%TYPE
);

TYPE NOTIFYURSOR IS REF CURSOR RETURN EMAILNOTIFICATIONRECORD;

/***** GET EMAILNOTIFICATION BY ID START ****************************************************/

PROCEDURE GET_EMAILNOTIFICATION_BY_ID(id_iu IN NUMBER, cvNOTIFY OUT NOTIFYURSOR);

/****** GET EMAILNOTIFICATION BY ID   END** **********************************************************/

PROCEDURE GET_REMAINING_EMAILNOTIFICATION(cvNOTIFY OUT NOTIFYURSOR);
/******  REMAINING EMAILNOTIFICATION  END** **********************************************************/


/***** UPDATE EMAILNOTIFICATION START ****************************************************/


PROCEDURE UPDATE_EMAILNOTIFICATION(id_iu IN NUMBER,issent_iu IN NUMBER, error_iu IN VARCHAR2,senddatetime_iu IN TIMESTAMP);

PROCEDURE BULK_UPDATE_EMAILNOTIFICATION(email_data IN EMAILNOTIFICATION_TABLE_type);

/***** UPDATE EMAILNOTIFICATION END ****************************************************/

/***** INSERT EMAILNOTIFICATION START ****************************************************/

PROCEDURE BULK_INSERT_EMAILNOTIFICATION(email_data IN EMAILNOTIFICATION_TABLE_type);

PROCEDURE ADD_EMAILNOTIFICATION(emailtemplate_id_iu IN NUMBER,to_emailid_iu IN VARCHAR2,cc_emailid_iu IN VARCHAR2,
subject_iu IN VARCHAR2,message_iu IN VARCHAR2,issent_iu IN NUMBER,error_iu IN VARCHAR2,senddatetime_iu IN TIMESTAMP,createddate_iu IN TIMESTAMP);

/***** INSERT EMAILNOTIFICATION END ****************************************************/

END EMAILNOTIFICATION_UTILITIES;