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

PROCEDURE BULK_UPDATE_EMAILNOTIFICATION(email_data IN EMAILNOTIFICATION_TABLE_type)
IS BEGIN

    -- Perform the bulk update
    FORALL i IN email_data.first..email_data.last
   UPDATE EPORTAL.EMAILNOTIFICATION N
    SET 
    N.ISSENT = email_data(i).issent,
    N.ERROR = email_data(i).errorval,
    N.senddatetime = email_data(i).senddatetime
    WHERE N.ID = email_data(i).id;  
   

    -- Commit the transaction
    COMMIT;
END BULK_UPDATE_EMAILNOTIFICATION;

PROCEDURE BULK_INSERT_EMAILNOTIFICATION(email_data IN EMAILNOTIFICATION_TABLE_type)
IS BEGIN

    -- Perform the bulk insert
     FORALL i IN email_data.first..email_data.last
     INSERT INTO EPORTAL.EMAILNOTIFICATION (EMAILTEMPLATE_ID,TO_EMAILID,CC_EMAILID,SUBJECT,MESSAGE,ISSENT,ERROR,SENDDATETIME,CREATEDDATE)
     VALUES (email_data(i).emailtemplateid, email_data(i).toemailid, email_data(i).ccemailid,email_data(i).subject,email_data(i).message, 
     email_data(i).issent,email_data(i).errorval,email_data(i).senddatetime,email_data(i).createddate);

    -- Commit the transaction
    COMMIT;
END BULK_INSERT_EMAILNOTIFICATION;

/***** GET SCHEDULE COURSE  EMAILNOTIFICATION START ****************************************************/
PROCEDURE GET_TRAINING_SCHEDULE_NOTIFICATION(cvCrsSchedule OUT CRSSCHEDULECURSOR,startdate IN TIMESTAMP,enddate IN TIMESTAMP)
IS 
vllkey VARCHAR2(50);
BEGIN

select vll_key into vllkey from  TRACKING.valuelist where vll_type ='SCHEDULE' AND VLL_LISTNAME = 'SCHEDSTATUS';
   OPEN cvCrsSchedule FOR    
   SELECT distinct nvl(p.prv_contact_key,'') as EmployeeId,
            p.prv_contact AS ContactName,
            CASE WHEN e.empl_id IS NULL THEN p.prv_email ELSE nvl(e.email, '') END AS PrimaryEmail,
            nvl(e.secondary_email, '') AS  SecondaryEmail,
            (c.crs_code ||' - '||c.crs_description) as CourseName,
            CASE WHEN e.empl_id IS NULL THEN 'N' ELSE nvl(e.secondary_email_notify, 'N') END AS SecondaryEmailNotify 
    FROM TRACKING.crs_schedule cs
        INNER JOIN TRACKING.providers p on cs.prv_key=p.prv_key
        INNER JOIN TRACKING.courses c on cs.crs_key=c.crs_key
        LEFT JOIN EPORTAL.Employees e on e.empl_id = p.prv_contact_key
    WHERE cs.csc_status = vllkey AND cs.csc_date > startdate AND  cs.csc_date < enddate; 


END GET_TRAINING_SCHEDULE_NOTIFICATION;
/***** GET SCHEDULE COURSE  EMAILNOTIFICATION END ****************************************************/

END EMAILNOTIFICATION_UTILITIES;