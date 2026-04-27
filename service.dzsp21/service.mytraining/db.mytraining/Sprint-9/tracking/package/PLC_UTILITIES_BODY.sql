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
               ANX_KEY
        FROM TRACKING.V_PLC_COURSES V         
        WHERE CRS_KEY = crsKey;
END get_PLCCourses;

PROCEDURE insert_PLCsToCourse(plcKey IN VARCHAR2, crsKey IN VARCHAR2)
IS pCount INTEGER;
BEGIN
   SELECT COUNT(*) INTO pCount FROM TRACKING.PLC_COURSES WHERE PLC_KEY = plcKey AND CRS_KEY = crsKey;
   IF pCount = 0 THEN
    INSERT INTO TRACKING.PLC_COURSES (PLC_KEY, CRS_KEY)
        VALUES (plcKey, crsKey);
   COMMIT;
   END IF;
END insert_PLCsToCourse; 

PROCEDURE delete_PLCsFromCourse(pcrKey IN VARCHAR2)
IS BEGIN
   DELETE FROM TRACKING.PLC_COURSES
        WHERE PCR_KEY = pcrKey;  
   COMMIT;
END delete_PLCsFromCourse;  

PROCEDURE delete_PLCsFromCourse(plcKey IN VARCHAR2, crsKey IN VARCHAR2)
IS BEGIN
   DELETE FROM TRACKING.PLC_COURSES
   WHERE  CRS_KEY=crsKey 
   AND (plcKey = NULL OR plcKey ='' OR PLC_KEY IN(select * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(plcKey))));  
   COMMIT;
END delete_PLCsFromCourse;  

PROCEDURE get_UnassignedPLCCourses(cvPLCCourses OUT PLCCoursesCursor, plcKey IN VARCHAR2)
IS BEGIN
   OPEN cvPLCCourses FOR
    SELECT '' AS PCR_KEY, '' AS PLC_KEY, '' AS PLC_CODE, '' AS PLC_DESCRIPTION, CRS_KEY, CRS_CODE, CRS_DESCRIPTION, VLL_KEY_FREQ AS CRS_FREQUENCY_KEY, CRS_FREQUENCY, VLL_KEY_CLASSIFICATION AS CRS_CLASSIFICATION_KEY, CRS_CLASSIFICATION
        FROM TRACKING.V_COURSES C
        WHERE NVL(C.CRS_ARCHIVE, 'N') = 'N' AND C.CRS_KEY NOT IN (SELECT CRS_KEY FROM TRACKING.PLC_COURSES WHERE PLC_KEY = plcKey)
        ORDER BY CRS_CODE, CRS_DESCRIPTION;
END get_UnassignedPLCCourses;

PROCEDURE get_PLCCourse_Filters(cvPLCCourseFilters OUT PLCCourseFiltersCursor, plcKey IN VARCHAR2)
IS BEGIN
    OPEN cvPLCCourseFilters FOR
        SELECT Id, Value, Value2, Type 
        FROM (SELECT DISTINCT CRS_KEY AS Id, CRS_CODE AS Value, CRS_DESCRIPTION AS Value2, 'COURSE' AS Type FROM TRACKING.V_PLC_COURSES WHERE PLC_KEY = plcKey
                UNION
              SELECT VLL_KEY AS Id, VLL_TYPE AS Value, '' AS Value2, VLL_LISTNAME AS Type FROM TRACKING.VALUELIST WHERE VLL_LISTNAME = 'CLASSIFICATION'
                UNION
              SELECT VLL_KEY AS Id, VLL_TYPE AS Value, '' AS Value2, VLL_LISTNAME AS Type FROM TRACKING.VALUELIST WHERE VLL_LISTNAME = 'FREQUENCY')
        ORDER BY Type;
END get_PLCCourse_Filters;

PROCEDURE get_PLCCourses(cvPLCCourses OUT PLCCoursesCursor, pcrKey IN VARCHAR2, plcKey IN VARCHAR2, crsKey IN VARCHAR2)
IS BEGIN
      
    OPEN cvPLCCourses FOR
        SELECT PCR_KEY, PLC_KEY, PLC_CODE, PLC_DESCRIPTION, CRS_KEY, CRS_CODE, CRS_DESCRIPTION, CRS_FREQUENCY AS CRS_FREQUENCY_KEY, FREQ_VALUE AS CRS_FREQUENCY, CRS_CLASSIFICATION AS CRS_CLASSIFICATION_KEY, CLASS_VALUE AS CRS_CLASSIFICATION
         FROM TRACKING.V_PLC_COURSES 
         WHERE (pcrKey IS NULL OR PCR_KEY = pcrKey) AND (plcKey IS NULL OR PLC_KEY = plcKey) AND (crsKey IS NULL OR CRS_KEY = crsKey);
         
END get_PLCCourses;

PROCEDURE get_PLCCourses(cvPLCCourses OUT PLCCoursesCursor, plcKey IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER,
    courseCodes IN VARCHAR2, courseNames IN VARCHAR2, classificationIds IN VARCHAR2, frequencyIds IN VARCHAR2, totalRecord OUT NUMBER)
IS 
totalPageSize NUMBER;
BEGIN
      
     SELECT COUNT(*) INTO totalRecord FROM TRACKING.V_PLC_COURSES        
     WHERE PLC_KEY = plcKey 
        AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE lower('%' || searchKey || '%')) OR (LOWER(CRS_DESCRIPTION) LIKE LOWER('%' || searchKey || '%')) 
        OR (LOWER(FREQ_VALUE) LIKE lower('%' || searchKey || '%')) OR (LOWER(CLASS_VALUE) LIKE lower('%' || searchKey || '%')))
            --AND (courseCodes IS NULL OR LOWER(CRS_CODE) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseCodes))))
            --AND (courseNames IS NULL OR LOWER(CRS_DESCRIPTION) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseNames))))
            --AND (frequencyIds IS NULL OR CRS_FREQUENCY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(frequencyIds))))
            --AND (classificationIds IS NULL OR CRS_CLASSIFICATION IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classificationIds))))
            ;
            
    IF pagesize=0 THEN
        totalPageSize:= totalRecord;
    ELSE
        totalPageSize:= pageSize;
    END IF;   
            
    OPEN cvPLCCourses FOR
        SELECT PCR_KEY, PLC_KEY, PLC_CODE, PLC_DESCRIPTION, CRS_KEY, CRS_CODE, CRS_DESCRIPTION, CRS_FREQUENCY AS CRS_FREQUENCY_KEY, FREQ_VALUE AS CRS_FREQUENCY, CRS_CLASSIFICATION AS CRS_CLASSIFICATION_KEY, CLASS_VALUE AS CRS_CLASSIFICATION
         FROM TRACKING.V_PLC_COURSES 
         WHERE PLC_KEY = plcKey AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE lower('%' || searchKey || '%')) OR (LOWER(CRS_DESCRIPTION) LIKE LOWER('%' || searchKey || '%')) 
            OR (LOWER(FREQ_VALUE) LIKE lower('%' || searchKey || '%')) OR (LOWER(CLASS_VALUE) LIKE lower('%' || searchKey || '%')))
            --AND (courseCodes IS NULL OR LOWER(CRS_CODE) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseCodes))))
            --AND (courseNames IS NULL OR LOWER(CRS_DESCRIPTION) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseNames))))
            --AND (frequencyIds IS NULL OR CRS_FREQUENCY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(frequencyIds))))
            --AND (classificationIds IS NULL OR CRS_CLASSIFICATION IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classificationIds))))   
          ORDER BY CASE WHEN sortDirection = 'asc' THEN
                     CASE WHEN sortColumn = 'coursename' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' ')) 
                          WHEN sortColumn = 'classification' THEN LOWER(NVL(TRIM(CLASS_VALUE), ' '))
                          WHEN sortColumn = 'frequency' THEN  LOWER(NVL(TRIM(FREQ_VALUE), ' '))
                          WHEN sortColumn = 'coursecode' THEN  LOWER(NVL(TRIM(CRS_CODE), ' ')) ELSE LOWER(NVL(TRIM(CRS_CODE), ' ')) END
               END ASC,
               CASE WHEN sortDirection = 'desc' THEN
                     CASE WHEN sortColumn = 'coursename' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' ')) 
                          WHEN sortColumn = 'classification' THEN LOWER(NVL(TRIM(CLASS_VALUE), ' '))
                          WHEN sortColumn = 'frequency' THEN  LOWER(NVL(TRIM(FREQ_VALUE), ' '))
                          WHEN sortColumn = 'coursecode' THEN  LOWER(NVL(TRIM(CRS_CODE), ' ')) END
               END DESC
         OFFSET (pageindex * totalPageSize) ROWS FETCH NEXT totalPageSize ROWS ONLY;   
    
END get_PLCCourses;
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
    ELSE 
        UPDATE TRACKING.SUBCTR_PLC S
        SET S.SPL_JOB_DESCRIPTION = jobdesc_upd
        WHERE SPL_KEY = plckey;     
    END IF;
    COMMIT;         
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

PROCEDURE get_PLCJobDescFiles(cvPLCJobDescFiles OUT PJOBDESCCURSOR, plcKey IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER, totalRecord OUT NUMBER)
IS
totalPageSize number;
BEGIN

    SELECT COUNT(*) INTO totalRecord from TRACKING.JOB_DESCRIPTIONS J
         WHERE J.PLC_key = plcKey AND (searchKey IS NULL OR searchKey = '' OR (LOWER(JOB_NAME) LIKE lower('%' || searchKey || '%')));
            
    IF pagesize = 0 THEN
        totalPageSize:= totalRecord;
    ELSE
        totalPageSize:= pageSize;
    END IF;   
    
OPEN cvPLCJobDescFiles FOR
        SELECT JOB_KEY, JOB_NAME, JOB_TYPE, JOB_SIZE, JOB_TITLE, JOB_DESCRIPTION, JOB_MODIFIED, NVL(E.USR_FULLNAME, JOB_MODIFIEDBY) AS JOB_MODIFIEDBY, JOB_PATH, ICO_KEY, J.PLC_KEY
        FROM TRACKING.JOB_DESCRIPTIONS J
            LEFT JOIN TRACKING.V_ALL_EMPL_DATA E ON J.JOB_MODIFIEDBY = E.EMPL_ID
        WHERE J.PLC_KEY = plcKey AND (searchKey IS NULL OR searchKey = '' OR (LOWER(JOB_NAME) LIKE lower('%' || searchKey || '%')))
        ORDER BY CASE WHEN sortDirection = 'asc' THEN
                     CASE WHEN sortColumn = 'filename' THEN LOWER(TRIM(JOB_NAME))
                          WHEN sortColumn = 'filetitle' THEN LOWER(NVL(TRIM(JOB_TITLE), ' '))
                          WHEN sortColumn = 'uploadedby' THEN LOWER(TRIM(NVL(E.USR_FULLNAME, JOB_MODIFIEDBY)))
                     END
               END ASC,
               CASE WHEN sortDirection = 'asc' THEN
                     CASE WHEN sortColumn = 'uploadeddate' THEN JOB_MODIFIED
                     END
               END ASC,
               CASE WHEN sortDirection = 'desc' THEN
                     CASE WHEN sortColumn = 'filename' THEN LOWER(TRIM(JOB_NAME))
                          WHEN sortColumn = 'filetitle' THEN LOWER(NVL(TRIM(JOB_TITLE), ' '))
                          WHEN sortColumn = 'uploadedby' THEN LOWER(TRIM(NVL(E.USR_FULLNAME, JOB_MODIFIEDBY)))                           
                     END
               END DESC,
               CASE WHEN sortDirection = 'desc' THEN
                     CASE WHEN sortColumn = 'uploadeddate' THEN JOB_MODIFIED ELSE JOB_MODIFIED
                     END
               END DESC
         OFFSET (pageindex * totalPageSize) ROWS FETCH NEXT totalPageSize ROWS ONLY;         

END get_PLCJobDescFiles;

PROCEDURE get_PLCJobDescFiles(cvPLCJobDescFiles OUT PJOBDESCCURSOR, jobKey IN VARCHAR2)
IS
BEGIN
    OPEN cvPLCJobDescFiles FOR
        SELECT JOB_KEY, JOB_NAME, JOB_TYPE, JOB_SIZE, JOB_TITLE, JOB_DESCRIPTION, JOB_MODIFIED, NVL(E.USR_FULLNAME, JOB_MODIFIEDBY) AS JOB_MODIFIEDBY, JOB_PATH, ICO_KEY, J.PLC_KEY
        FROM TRACKING.JOB_DESCRIPTIONS J
            LEFT JOIN TRACKING.V_ALL_EMPL_DATA E ON J.JOB_MODIFIEDBY = E.EMPL_ID
        WHERE J.Job_KEY = jobKey;        
END get_PLCJobDescFiles;

PROCEDURE INSERT_JOBDESCRIPTION(plcKey IN VARCHAR2, jobName IN VARCHAR2, jobSize IN NUMBER, jobType IN VARCHAR2, jobPath IN VARCHAR2, jobTitle IN VARCHAR2, jobDesc in VARCHAR2, jobUploadedBy IN VARCHAR2, newJobPath OUT VARCHAR2)
IS
BEGIN

 IF (jobName IS NOT NULL) THEN      
     INSERT INTO TRACKING.JOB_DESCRIPTIONS (JOB_NAME, JOB_TYPE, JOB_SIZE, PLC_KEY, JOB_PATH, JOB_DESCRIPTION, JOB_CREATEDBY, JOB_MODIFIEDBY, JOB_TITLE)
        VALUES(jobName, jobType, jobSize, plcKey, jobPath, jobDesc, jobUploadedBy, jobUploadedBy, jobTitle)
     RETURNING JOB_PATH INTO newJobPath;
     COMMIT;
 END IF;

 COMMIT;
 
 END INSERT_JOBDESCRIPTION;
        
END PLC_UTILITIES;