CREATE OR REPLACE PACKAGE NOTIFICATION_UTILITIES AS
/******************************************************************************
   NAME:       NOTIFICATION_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                   1. Created this package.
******************************************************************************/
/****** REMAINING NOTIFICATION START **********************************************************/
TYPE NOTIFICATIONRECORD IS RECORD
(

ID   EPORTAL.NOTIFICATION.ID%TYPE,
EMAILTEMPLATE_ID   EPORTAL.NOTIFICATION.EMAILTEMPLATE_ID%TYPE,
TO_EMAILID   EPORTAL.NOTIFICATION.TO_EMAILID%TYPE,
CC_EMAILID   EPORTAL.NOTIFICATION.CC_EMAILID%TYPE,
SUBJECT   EPORTAL.NOTIFICATION.SUBJECT%TYPE,
MESSAGE   EPORTAL.NOTIFICATION.MESSAGE%TYPE,
ISSENT   EPORTAL.NOTIFICATION.ISSENT%TYPE,
ERROR   EPORTAL.NOTIFICATION.ERROR%TYPE,
SENDDATETIME   EPORTAL.NOTIFICATION.SENDDATETIME%TYPE,
CREATEDDATE   EPORTAL.NOTIFICATION.CREATEDDATE%TYPE
);

TYPE NOTIFYURSOR IS REF CURSOR RETURN NOTIFICATIONRECORD;

PROCEDURE GET_REMAINING_NOTIFICATION(cvNOTIFY OUT NOTIFYURSOR);
/******  REMAINING NOTIFICATION  END** **********************************************************/


/***** UPDATE NOTIFICATION START ****************************************************/


PROCEDURE UPDATE_NOTIFICATION(id IN NUMBER,issent IN NUMBER);

/***** UPDATE NOTIFICATION END ****************************************************/

/***** INSERT NOTIFICATION START ****************************************************/


PROCEDURE ADD_NOTIFICATION(id IN NUMBER,emailtemplate_id IN NUMBER,to_emailid IN VARCHAR2,cc_emailid IN VARCHAR2,
subject IN VARCHAR2,message IN VARCHAR2,issent IN NUMBER,error IN VARCHAR2,senddatetime IN TIMESTAMP,createddate IN TIMESTAMP);

/***** INSERT NOTIFICATION END ****************************************************/



END NOTIFICATION_UTILITIES;