create or replace PACKAGE BODY          PLC_UTILITIES AS
/******************************************************************************
   NAME:       OTHER_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        11/25/2008    TEZ CUENCO         1. Created this package body.
******************************************************************************/

--PLC RECORDS
PROCEDURE GET_PLCRECORDS(dept in varchar2,cvPLC OUT PLCCURSOR)
IS BEGIN
   OPEN cvPLC FOR
           SELECT A.PLC_KEY,
               A.PLC_CODE,
               A.PLC_CODE || ' - ' || A.PLC_DESCRIPTION PLC_DESCRIPTION,
               A.JOB_DESCRIPTION,
               A.ANX_KEY,
               A.ANX_NO,
               A.ANX_DESCRIPTION,
               A.DEP_KEY,
               A.DEP_DESCRIPTION
        FROM TRACKING.V_PLC A
        WHERE  A.DEP_KEY = dept and nvl(a.PLC_ARCHIVE,'N') <> 'Y'
        ORDER BY A.ANX_NO, A.DEP_DESCRIPTION, A.PLC_DESCRIPTION;
END GET_PLCRECORDS;

PROCEDURE GET_PLCRECORDS(cvPLC OUT PLCCURSOR)
IS BEGIN
   OPEN cvPLC FOR
           SELECT A.PLC_KEY,
               A.PLC_CODE,
               A.PLC_DESCRIPTION,
               A.JOB_DESCRIPTION,
               A.ANX_KEY,
               A.ANX_NO,
               A.ANX_DESCRIPTION,
               A.DEP_KEY,
               A.DEP_DESCRIPTION
        FROM TRACKING.V_PLC A
        ORDER BY A.ANX_NO, A.DEP_DESCRIPTION, A.PLC_DESCRIPTION;
END GET_PLCRECORDS;

--PLC Required per Cert/License-------------------------------------------

PROCEDURE GET_PCLRECORDS(plckey in varchar2, cvPCL OUT PCLCURSOR)
IS BEGIN
   OPEN cvPCL FOR
           SELECT A.PCL_KEY,
               A.CLC_KEY,
               A.CLC_CODE,
               A.CLC_DESCRIPTION,
               A.CLC_CATEGORY
        FROM  TRACKING.V_PLC_CERT A
        WHERE  A.PLC_KEY = plckey;
END GET_PCLRECORDS;

PROCEDURE get_PLCCertLic(clcKey IN VARCHAR2, cvPLCCertLic OUT PLCCertLicCursor)
IS BEGIN
   OPEN cvPLCCertLic FOR
        SELECT PCL_KEY,
               PLC_KEY,
               CLC_KEY,
               PLC_CODE,
               PLC_DESCRIPTION,
               DEP_KEY,
               CLC_CODE,
               CLC_DESCRIPTION
        FROM TRACKING.V_PLC_CERT
        WHERE CLC_KEY = clcKey;
END get_PLCCertLic;

PROCEDURE insert_PLCsToCertLic(plcKey IN VARCHAR2, clcKey IN VARCHAR2)
IS BEGIN
   INSERT INTO TRACKING.PLC_CERT_LICENSES
   (PLC_KEY, CLC_KEY)
   VALUES
   (plcKey, clcKey);
END insert_PLCsToCertLic; 

PROCEDURE delete_PLCsFromCertLic(pclKey IN VARCHAR2)
IS BEGIN
   DELETE FROM TRACKING.PLC_CERT_LICENSES
   WHERE PCL_KEY = pclKey;  
END delete_PLCsFromCertLic; 

PROCEDURE get_UnassignedPLCCertLic(clcKey IN VARCHAR2, cvPLC OUT PLCCURSOR)
IS BEGIN
   OPEN cvPLC FOR
           SELECT A.PLC_KEY,
               A.PLC_CODE,
               A.PLC_DESCRIPTION,
               A.JOB_DESCRIPTION,
               A.ANX_KEY,
               A.ANX_NO,
               A.ANX_DESCRIPTION,
               A.DEP_KEY,
               A.DEP_DESCRIPTION
        FROM TRACKING.V_PLC A
        WHERE A.PLC_KEY NOT IN (SELECT PLC_KEY FROM TRACKING.V_PLC_CERT WHERE CLC_KEY = clcKey)
        ORDER BY A.ANX_NO, A.DEP_DESCRIPTION, A.PLC_DESCRIPTION;
END get_UnassignedPLCCertLic;

--------------------------------------------------------------------------

PROCEDURE get_UnassignedPLCCourses(crsKey IN VARCHAR2, cvPLC OUT PLCCURSOR)
IS BEGIN
   OPEN cvPLC FOR
           SELECT A.PLC_KEY,
               A.PLC_CODE,
               A.PLC_DESCRIPTION,
               A.JOB_DESCRIPTION,
               A.ANX_KEY,
               A.ANX_NO,
               A.ANX_DESCRIPTION,
               A.DEP_KEY,
               A.DEP_DESCRIPTION
        FROM TRACKING.V_PLC A
        WHERE A.PLC_KEY NOT IN (SELECT PLC_KEY FROM TRACKING.V_PLC_COURSES WHERE CRS_KEY = crsKey)
        ORDER BY A.ANX_NO, A.DEP_DESCRIPTION, A.PLC_DESCRIPTION;
END get_UnassignedPLCCourses;

PROCEDURE GET_PCRRECORDS(plckey in varchar2, cvPCR OUT PCRCURSOR)
IS BEGIN
   OPEN cvPCR FOR
           SELECT A.PCR_KEY,
               A.CRS_KEY,
               A.CRS_CODE,
               A.CRS_DESCRIPTION,
               A.CRS_TYPE,
               A.CRS_FREQUENCY
        FROM  TRACKING.V_REQ_COURSES_BYPLC A
        WHERE  A.PLC_KEY = plckey;
END GET_PCRRECORDS;

----FOR TRAINING COURSES - COURSE DETAIL TAB--------------------
PROCEDURE get_PLCCourses(crsKey IN VARCHAR2, cvPLCCourses OUT PLCCoursesCursor)
IS BEGIN
   OPEN cvPLCCourses FOR
        SELECT PCR_KEY,
               PLC_KEY,
               CRS_KEY,
               PLC_CODE,
               PLC_DESCRIPTION,
               V.DEP_KEY,
               CRS_CODE,
               CRS_DESCRIPTION,
               D.ANX_KEY
        FROM TRACKING.V_PLC_COURSES V
         INNER JOIN EPORTAL.ANNEX_DEPARTMENT D ON  D.DEP_KEY=V.DEP_KEY
        WHERE CRS_KEY = crsKey;
END get_PLCCourses;

PROCEDURE insert_PLCsToCourse(plcKey IN VARCHAR2, crsKey IN VARCHAR2)
IS BEGIN
   INSERT INTO TRACKING.PLC_COURSES
   (PLC_KEY, CRS_KEY)
   VALUES
   (plcKey, crsKey);
END insert_PLCsToCourse; 

PROCEDURE delete_PLCsFromCourse(pcrKey IN VARCHAR2)
IS BEGIN
   DELETE FROM TRACKING.PLC_COURSES
   WHERE PCR_KEY = pcrKey;  
END delete_PLCsFromCourse;  

PROCEDURE delete_PLCsFromCourse(plcKey IN VARCHAR2, crsKey IN VARCHAR2)
IS BEGIN
   DELETE FROM TRACKING.PLC_COURSES
   WHERE  CRS_KEY=crsKey 
   AND (
   PLC_KEY = NULL 
   OR PLC_KEY='' 
   OR PLC_KEY IN(select * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(plcKey))) 
   );  
END delete_PLCsFromCourse;  

------------------------------------------------------------------
        
PROCEDURE GETJOB_DESC_RECORDS(plckey in varchar2,cvJOB OUT JOBCURSOR)
IS BEGIN
   OPEN cvJOB FOR
       SELECT A.PLC_KEY,
               A.JOB_DESCRIPTION
        FROM TRACKING.V_PLC A
        WHERE  A.PLC_KEY = plckey;
END GETJOB_DESC_RECORDS;

PROCEDURE UPDATE_JOBDESC(plckey in varchar2, jobdesc_upd IN clob)
IS BEGIN
   IF SUBSTR(plckey, 0, 3) = 'PLC' THEN
        UPDATE TRACKING.PLC 
        SET JOB_DESCRIPTION = jobdesc_upd
        WHERE PLC_KEY = plckey;
        COMMIT;
    ELSE 
        UPDATE TRACKING.SUBCTR_PLC S
        SET S.SPL_JOB_DESCRIPTION = jobdesc_upd
        WHERE SPL_KEY = plckey;
        COMMIT;
    END IF;
             
END UPDATE_JOBDESC;

PROCEDURE GET_JOBDESCFILES(PPLCKEY IN VARCHAR2, PJOBDESCFILES OUT PJOBDESCCURSOR)
IS
plcct number;
BEGIN

select count(*) into plcct from tracking.job_descriptions J where J.plc_key = PPLCKEY;

if plcct > 0 then
OPEN PJOBDESCFILES FOR
        SELECT JOB_KEY,
        JOB_NAME,
        JOB_TYPE,
        trim(to_char((JOB_size/1000000),'99990D99')) || ' MB' JOB_SIZE,
        JOB_DESCRIPTION,
        JOB_CREATED,
        JOB_CREATEDBY,
        JOB_MODIFIED,
        JOB_MODIFIEDBY,
        JOB_PATH,
        ICO_KEY,
        PLC_KEY from TRACKING.JOB_DESCRIPTIONS J
         where J.PLC_key = PPLCKEY
         order by  job_created desc;         
ELSE
    OPEN PJOBDESCFILES FOR
        SELECT '' JOB_KEY,
        ''JOB_NAME,
        ''JOB_TYPE,
        ''JOB_SIZE,
        ''JOB_DESCRIPTION,
        null JOB_CREATED,
       '' JOB_CREATEDBY,
        null JOB_MODIFIED,
        null JOB_MODIFIEDBY,
        ''JOB_PATH,
        ''ICO_KEY,
        pPLCkey PLC_KEY from dual;
         end if;

END GET_JOBDESCFILES;

    PROCEDURE INSERT_JOBDESCRIPTION(PPLCKEY IN VARCHAR2,pJOBName IN VARCHAR2, pJOBSize IN NUMBER, pJOBType IN VARCHAR2, pJOBPath IN VARCHAR2, pdesc in varchar2, pnewJOBPath OUT VARCHAR2)
    IS
    BEGIN

     IF (pJOBName IS NOT NULL) THEN      
         INSERT INTO TRACKING.JOB_DESCRIPTIONS
         (JOB_NAME, JOB_TYPE, JOB_SIZE, PLC_KEY, JOB_PATH, JOB_DESCRIPTION)
         VALUES(pJOBName, pJOBType, pJOBSize, pPLCKey, pJOBPath, pDesc)
         RETURNING JOB_PATH INTO pnewJOBPath;
     END IF;
 
     COMMIT;
     
     END INSERT_JOBDESCRIPTION;
        
END PLC_UTILITIES;