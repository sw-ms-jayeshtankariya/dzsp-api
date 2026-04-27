create or replace PACKAGE BODY         CRONJOB_UTILITIES AS

/****** JOBSTATUS BY NAME START **********************************************************/
PROCEDURE GET_JOBSTATUS_BY_NAME(job_name IN VARCHAR, cvJOBSTATUS OUT JOBSTATUSCURSOR)
IS BEGIN
   OPEN cvJOBSTATUS FOR

   SELECT ID,JOB_NAME,LAST_EXECUTION_DATE,IS_PROCESSING FROM EPORTAL.JOBSTATUS WHERE JOB_NAME = GET_JOBSTATUS_BY_NAME.job_name;
END GET_JOBSTATUS_BY_NAME;

/****** JOBSTATUS BY NAME END **********************************************************/


/****** INSERT JOBSTATUS START **********************************************************/
PROCEDURE ADD_JOBSTATUS(job_name IN VARCHAR2,last_execution_date IN TIMESTAMP, is_processing IN NUMBER, returnvalue OUT NUMBER)
IS 
BEGIN
   INSERT INTO EPORTAL.JOBSTATUS (JOB_NAME,LAST_EXECUTION_DATE,IS_PROCESSING)
   VALUES (job_name,last_execution_date,is_processing) RETURNING id INTO returnvalue;
   
   COMMIT;
END ADD_JOBSTATUS;

/****** INSERT JOBSTATUS END **********************************************************/


/****** UPDATE JOBSTATUS START **********************************************************/
PROCEDURE UPDATE_JOBSTATUS(id_iu IN NUMBER,jobname IN VARCHAR2,lastexecutiondate IN TIMESTAMP, isprocessing IN NUMBER)
IS BEGIN

    UPDATE EPORTAL.JOBSTATUS N
    SET 
    N.IS_PROCESSING = isprocessing,
    N.LAST_EXECUTION_DATE = lastexecutiondate
    WHERE N.ID = id_iu;  
    COMMIT;
END UPDATE_JOBSTATUS;

/****** UPDATE JOBSTATUS  END **********************************************************/


/****** INSERT JOBHISTORY START **********************************************************/
PROCEDURE ADD_JOBHISTORY(job_name IN VARCHAR2,execution_date IN TIMESTAMP, job_status IN VARCHAR2, error_description IN VARCHAR2)
IS BEGIN

   INSERT INTO EPORTAL.JOBHISTORY (JOB_NAME, EXECUTION_DATE,JOB_STATUS,ERROR_DESCRIPTION)
   VALUES (job_name,execution_date,job_status,error_description); 

   COMMIT;
END ADD_JOBHISTORY;

/****** INSERT JOBSTATUS END **********************************************************/


END CRONJOB_UTILITIES;