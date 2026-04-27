CREATE OR REPLACE PACKAGE BODY         NOTIFICATION_UTILITIES AS

/****** GET_REMAINING_NOTIFICATION START **********************************************************/
PROCEDURE GET_REMAINING_NOTIFICATION(cvNOTIFY OUT NOTIFYURSOR)
IS BEGIN
   OPEN cvNOTIFY FOR
   SELECT ID,EMAILTEMPLATE_ID,TO_EMAILID,CC_EMAILID,SUBJECT,MESSAGE,ISSENT,ERROR,SENDDATETIME,CREATEDDATE FROM EPORTAL.NOTIFICATION;

END GET_REMAINING_NOTIFICATION;
/****** GET_REMAINING_NOTIFICATION END** **********************************************************/



/******UPDATE_NOTIFICATION  START **********************************************************/
PROCEDURE UPDATE_NOTIFICATION(id IN NUMBER,issent IN NUMBER)
IS BEGIN
    UPDATE EPORTAL.NOTIFICATION
    SET ISSENT = issent

    WHERE ID = id; 
END UPDATE_NOTIFICATION;

/****** UPDATE_NOTIFICATION  END **********************************************************/


/****** ADD_NOTIFICATION  START **********************************************************/
PROCEDURE ADD_NOTIFICATION(id IN NUMBER,emailtemplate_id IN NUMBER,to_emailid IN VARCHAR2,cc_emailid IN VARCHAR2,
subject IN VARCHAR2,message IN VARCHAR2,issent IN NUMBER,error IN VARCHAR2,senddatetime IN TIMESTAMP,createddate IN TIMESTAMP)
IS BEGIN
   INSERT INTO EPORTAL.NOTIFICATION
   VALUES (id, emailtemplate_id, to_emailid, cc_emailid, subject, message, issent, error, senddatetime, createddate); 
END ADD_NOTIFICATION;

/****** ADD_NOTIFICATION  END **********************************************************/



END NOTIFICATION_UTILITIES;