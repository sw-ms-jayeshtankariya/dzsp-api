create or replace PACKAGE         CRONJOB_UTILITIES AS
/******************************************************************************
   NAME:       CRONJOB_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                   1. Created this package.
******************************************************************************/
/****** REMAINING EMAILNOTIFICATION START **********************************************************/
TYPE JOBSTATUSRECORD IS RECORD
(
	ID   EPORTAL.JOBSTATUS.ID%TYPE,
	JOB_NAME EPORTAL.JOBSTATUS.JOB_NAME%TYPE,
	LAST_EXECUTION_DATE EPORTAL.JOBSTATUS.LAST_EXECUTION_DATE%TYPE,
	IS_PROCESSING EPORTAL.JOBSTATUS.IS_PROCESSING%TYPE
);

TYPE JOBSTATUSCURSOR IS REF CURSOR RETURN JOBSTATUSRECORD;

/***** GET JOBSTATUS BY NAME START ****************************************************/

PROCEDURE GET_JOBSTATUS_BY_NAME(job_name IN VARCHAR, cvJOBSTATUS OUT JOBSTATUSCURSOR);

/****** GET JOBSTATUS BY NAME END ************************************************************/

/***** INSERT JOBSTATUS START ****************************************************/

PROCEDURE ADD_JOBSTATUS(job_name IN VARCHAR2,last_execution_date IN TIMESTAMP, is_processing IN NUMBER, returnvalue OUT NUMBER);

/***** INSERT JOBSTATUS END ****************************************************/

/***** UPDATE JOBSTATUS START ****************************************************/

PROCEDURE UPDATE_JOBSTATUS(id_iu IN NUMBER,jobname IN VARCHAR2,lastexecutiondate IN TIMESTAMP, isprocessing IN NUMBER);

/***** UPDATE JOBSTATUS END ****************************************************/

/***** INSERT JOBHISTORY START ****************************************************/

PROCEDURE ADD_JOBHISTORY(job_name IN VARCHAR2,execution_date IN TIMESTAMP, job_status IN VARCHAR2, error_description IN VARCHAR2);

/***** INSERT JOBHISTORY END ****************************************************/

END CRONJOB_UTILITIES;