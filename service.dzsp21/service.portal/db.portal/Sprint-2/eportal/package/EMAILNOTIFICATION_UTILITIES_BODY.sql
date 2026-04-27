create or replace PACKAGE BODY         EMAILNOTIFICATION_UTILITIES AS

/****** EMAILNOTIFICATION BY ID START **********************************************************/
PROCEDURE GET_EMAILNOTIFICATION_BY_ID(id_iu IN NUMBER, cvNOTIFY OUT NOTIFYURSOR)
IS BEGIN
   OPEN cvNOTIFY FOR

   SELECT ID,EMAILTEMPLATE_ID,TO_EMAILID,CC_EMAILID,SUBJECT,MESSAGE,ISSENT,ERROR,SENDDATETIME,CREATEDDATE FROM EPORTAL.EMAILNOTIFICATION WHERE ID = id_iu;

END GET_EMAILNOTIFICATION_BY_ID;

/****** EMAILNOTIFICATION BY ID  END **********************************************************/

/****** EMAILNOTIFICATION START **********************************************************/
PROCEDURE GET_REMAINING_EMAILNOTIFICATION(cvNOTIFY OUT NOTIFYURSOR)
IS BEGIN
   OPEN cvNOTIFY FOR
   SELECT ID,EMAILTEMPLATE_ID,TO_EMAILID,CC_EMAILID,SUBJECT,MESSAGE,ISSENT,ERROR,SENDDATETIME,CREATEDDATE FROM EPORTAL.EMAILNOTIFICATION WHERE ISSENT = 0;

END GET_REMAINING_EMAILNOTIFICATION;
/****** GET_REMAINING_EMAILNOTIFICATION END** **********************************************************/



/****** UPDATE EMAILNOTIFICATION START **********************************************************/
PROCEDURE UPDATE_EMAILNOTIFICATION(id_iu IN NUMBER,issent_iu IN NUMBER, error_iu IN VARCHAR2,senddatetime_iu IN TIMESTAMP)
IS BEGIN

    UPDATE EPORTAL.EMAILNOTIFICATION N
    SET 
    N.ISSENT = issent_iu,
    N.ERROR = error_iu,
    N.senddatetime = senddatetime_iu
    WHERE N.ID = id_iu;  
    COMMIT;
END UPDATE_EMAILNOTIFICATION;

/****** UPDATE EMAILNOTIFICATION  END **********************************************************/


/****** INSERT EMAILNOTIFICATION  START **********************************************************/
PROCEDURE ADD_EMAILNOTIFICATION(emailtemplate_id_iu IN NUMBER,to_emailid_iu IN VARCHAR2,cc_emailid_iu IN VARCHAR2,
subject_iu IN VARCHAR2,message_iu IN VARCHAR2,issent_iu IN NUMBER,error_iu IN VARCHAR2,senddatetime_iu IN TIMESTAMP,createddate_iu IN TIMESTAMP)
IS BEGIN
   INSERT INTO EPORTAL.EMAILNOTIFICATION (EMAILTEMPLATE_ID,TO_EMAILID,CC_EMAILID,SUBJECT,MESSAGE,ISSENT,ERROR,SENDDATETIME,CREATEDDATE)
   VALUES (emailtemplate_id_iu, to_emailid_iu, cc_emailid_iu, subject_iu, message_iu, issent_iu, error_iu, senddatetime_iu, createddate_iu); 
   COMMIT;
END ADD_EMAILNOTIFICATION;

/****** INSERT EMAILNOTIFICATION  END **********************************************************/



END EMAILNOTIFICATION_UTILITIES;