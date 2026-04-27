create or replace PACKAGE BODY                            Course_Utilities AS
/******************************************************************************
   NAME:       COURSE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        12/2/2008             1. Created this package body.
******************************************************************************/

/*** COURSES LIST START ******************************************************/
PROCEDURE get_Courses_Filters(cvCoursesFilter OUT CoursesFilterCursor)
    IS BEGIN
    OPEN cvCoursesFilter FOR
        SELECT Id, Value, Type 
        FROM (SELECT DISTINCT PRV_KEY AS Id, PRV_DESCRIPTION AS Value, 'PROVIDER' AS Type FROM TRACKING.PROVIDERS WHERE PRV_DESCRIPTION IS NOT NULL
                UNION
              SELECT VLL_KEY AS Id, VLL_TYPE AS Value, VLL_LISTNAME AS Type FROM TRACKING.VALUELIST WHERE VLL_LISTNAME = 'CLASSIFICATION'
                UNION
              SELECT VLL_KEY AS Id, VLL_TYPE AS Value, VLL_LISTNAME AS Type FROM TRACKING.VALUELIST WHERE VLL_LISTNAME = 'FREQUENCY')
        ORDER BY Type;
END get_Courses_Filters;

PROCEDURE get_Courses(cvCourses OUT CoursesCursor, isGetAllBasicCourseDetails IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER, providerIds IN VARCHAR2, frequencyIds IN VARCHAR2, classificationIds IN VARCHAR2, status IN VARCHAR2, totalRecord OUT NUMBER)
IS 
totalPageSize NUMBER;
BEGIN

    IF nvl(isGetAllBasicCourseDetails, 'N') = 'N' THEN
     SELECT COUNT(*) INTO totalRecord FROM TRACKING.V_COURSES            
     WHERE (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE lower('%' || searchKey || '%')) OR (LOWER(CRS_DESCRIPTION) LIKE LOWER('%' || searchKey || '%')))
            AND (providerIds IS NULL OR PRV_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providerIds))))
            AND (frequencyIds IS NULL OR VLL_KEY_FREQ IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(frequencyIds))))
            AND (classificationIds IS NULL OR VLL_KEY_CLASSIFICATION IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classificationIds))))
            AND (status IS NULL OR CRS_ARCHIVE IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(status))));

    IF pagesize=0 THEN
        totalPageSize:= totalRecord;
    ELSE
        totalPageSize:= pageSize;
    END IF;   

    OPEN cvCourses FOR
        SELECT CRS_KEY, CRS_CODE, CRS_DESCRIPTION, CRS_CODE || ' - ' || CRS_DESCRIPTION AS COURSE, CRS_DETAILS, ANX_KEY, ANX_NO, DEP_KEY, DEP_DESCRIPTION, ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                PRV_KEY, PRV_DESCRIPTION, VLL_KEY_FREQ, VLL_KEY_CLASSIFICATION, VLL_VALUE_FREQ, CRS_FREQUENCY, CRS_ARCHIVE, CRS_ATTACHMENTS, CRS_CLASSIFICATION, PRV_TYPE, FIL_KEY, PRV_CONTACT, PRV_PHONE, PRV_EMAIL,
                 PRV_LOCATION, PRV_ADDR1, PRV_ADDR2, PRV_CITY, PRV_STATE, PRV_ZIP, CRS_ALTERNATES, ACK_MATERIAL_ID
         FROM TRACKING.V_COURSES 
         WHERE (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE LOWER('%' || searchKey || '%')) OR (LOWER(CRS_DESCRIPTION) LIKE LOWER('%' || searchKey || '%')))
            AND (providerIds IS NULL OR PRV_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providerIds))))
            AND (frequencyIds IS NULL OR VLL_KEY_FREQ IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(frequencyIds))))
            AND (classificationIds IS NULL OR VLL_KEY_CLASSIFICATION IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classificationIds))))
            AND (status IS NULL OR CRS_ARCHIVE IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(status))))       
          ORDER BY CASE WHEN sortDirection = 'asc' THEN
                     CASE WHEN sortColumn = 'name' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' ')) WHEN sortColumn = 'provider' THEN LOWER(NVL(TRIM(PRV_DESCRIPTION), ' ')) WHEN sortColumn = 'code' THEN LOWER(NVL(TRIM(CRS_CODE), ' ')) ELSE LOWER(NVL(TRIM(CRS_CODE), ' ')) END
               END ASC,
               CASE WHEN sortDirection = 'desc' THEN
                     CASE WHEN sortColumn = 'name' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' ')) WHEN sortColumn = 'provider' THEN LOWER(NVL(TRIM(PRV_DESCRIPTION), ' ')) WHEN sortColumn = 'code' THEN  LOWER(NVL(TRIM(CRS_CODE), ' ')) END
               END DESC
         OFFSET (pageindex * totalPageSize) ROWS FETCH NEXT totalPageSize ROWS ONLY;   
    END IF;
    IF isGetAllBasicCourseDetails = 'Y' THEN
        totalRecord:= 0;
        OPEN cvCourses FOR
        SELECT CRS_KEY, CRS_CODE, CRS_DESCRIPTION, CRS_CODE || ' - ' || CRS_DESCRIPTION AS COURSE, '' AS CRS_DETAILS,  '' AS ANX_KEY,  '' AS ANX_NO,  '' AS DEP_KEY,  '' AS DEP_DESCRIPTION,  '' AS ANNEX,
                 A.PRV_KEY AS PRV_KEY,  P.PRV_DESCRIPTION AS PRV_DESCRIPTION, A.CRS_FREQUENCY AS VLL_KEY_FREQ,  '' AS VLL_KEY_CLASSIFICATION, VL_FREQ.VLL_VALUE AS VLL_VALUE_FREQ, VL_FREQ.VLL_TYPE AS CRS_FREQUENCY,  '' AS CRS_ARCHIVE,  CRS_ATTACHMENTS,  '' AS CRS_CLASSIFICATION,  '' AS PRV_TYPE,  '' AS FIL_KEY,  '' AS PRV_CONTACT,  '' AS PRV_PHONE,  '' AS PRV_EMAIL,
                  '' AS PRV_LOCATION,  '' AS PRV_ADDR1,  '' AS PRV_ADDR2,  '' AS PRV_CITY,  '' AS PRV_STATE,  '' AS PRV_ZIP,  '' AS CRS_ALTERNATES,  '' AS ACK_MATERIAL_ID
         FROM COURSES A
            LEFT JOIN PROVIDERS P ON A.PRV_KEY = P.PRV_KEY
            LEFT JOIN TRACKING.VALUELIST VL_FREQ ON VL_FREQ.VLL_KEY=A.CRS_FREQUENCY
         WHERE (status IS NULL OR CRS_ARCHIVE IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(status))));
    END IF;
END get_Courses;

PROCEDURE get_Courses(cvCourses OUT CoursesCursor)
    IS BEGIN
    OPEN cvCourses FOR
                 SELECT CRS_KEY,
                 CRS_CODE,
                CRS_DESCRIPTION,
                CRS_CODE || ' - ' || CRS_DESCRIPTION AS COURSE,
                CRS_DETAILS,
                ANX_KEY,
                ANX_NO,
                DEP_KEY,
                DEP_DESCRIPTION,
                ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                PRV_KEY,
                PRV_DESCRIPTION,
                VLL_KEY_FREQ,
                VLL_KEY_CLASSIFICATION,
                VLL_VALUE_FREQ,
                CRS_FREQUENCY,
                CRS_ARCHIVE,
                CRS_ATTACHMENTS,
                CRS_CLASSIFICATION,
                PRV_TYPE,
                FIL_KEY,
                PRV_CONTACT,
                PRV_PHONE,
                 PRV_EMAIL,
                 PRV_LOCATION,
                 PRV_ADDR1,
                 PRV_ADDR2,
                 PRV_CITY,
                 PRV_STATE,
                 PRV_ZIP,
             CRS_ALTERNATES,
             ACK_MATERIAL_ID
         FROM TRACKING.V_COURSES a
        -- WHERE crs_archive='N'
         ORDER BY ANX_NO, DEP_DESCRIPTION,CRS_CODE;
END get_Courses;

/*** COURSES LIST END *******************************************************/


PROCEDURE get_Courses_by_id(cvCourses OUT CoursesCursor,crsKey IN VARCHAR2)
    IS BEGIN
    OPEN cvCourses FOR
                 SELECT CRS_KEY,
                 CRS_CODE,
                CRS_DESCRIPTION,
                CRS_CODE || ' - ' || CRS_DESCRIPTION AS COURSE,
                CRS_DETAILS,
                ANX_KEY,
                ANX_NO,
                DEP_KEY,
                DEP_DESCRIPTION,
                ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                PRV_KEY,
                PRV_DESCRIPTION,
                VLL_KEY_FREQ,
                VLL_KEY_CLASSIFICATION,
                VLL_VALUE_FREQ,
                CRS_FREQUENCY,
                CRS_ARCHIVE,
                CRS_ATTACHMENTS,
                CRS_CLASSIFICATION,
                PRV_TYPE,
                FIL_KEY,
                PRV_CONTACT,
                PRV_PHONE,
                 PRV_EMAIL,
                 PRV_LOCATION,
                 PRV_ADDR1,
                 PRV_ADDR2,
                 PRV_CITY,
                 PRV_STATE,
                 PRV_ZIP,
             CRS_ALTERNATES,
             ACK_MATERIAL_ID
         FROM TRACKING.V_COURSES a
         WHERE CRS_KEY=crsKey;


     -- PLC_UTILITIES.get_PLCCourses(crsKey,cvPLCCourses);

END get_Courses_by_id;


PROCEDURE get_Courses_by_id(crsKey IN VARCHAR2, cvCourses OUT CoursesCursor, cvPLCCourses OUT Tracking.PLC_UTILITIES.PLCCoursesCursor, CVRELATEDCRS OUT Tracking.COURSE_UTILITIES.RELATEDCRSCURSOR, cvCoursesProviders OUT Tracking.COURSE_UTILITIES.courseproviderCursor)
    IS BEGIN
    OPEN cvCourses FOR
                 SELECT CRS_KEY,
                 CRS_CODE,
                CRS_DESCRIPTION,
                CRS_CODE || ' - ' || CRS_DESCRIPTION AS COURSE,
                CRS_DETAILS,
                ANX_KEY,
                ANX_NO,
                DEP_KEY,
                DEP_DESCRIPTION,
                ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                PRV_KEY,
                PRV_DESCRIPTION,
                VLL_KEY_FREQ,
                VLL_KEY_CLASSIFICATION,
                VLL_VALUE_FREQ,
                CRS_FREQUENCY,
                CRS_ARCHIVE,
                CRS_ATTACHMENTS,
                CRS_CLASSIFICATION,
                PRV_TYPE,
                FIL_KEY,
                PRV_CONTACT,
                PRV_PHONE,
                 PRV_EMAIL,
                 PRV_LOCATION,
                 PRV_ADDR1,
                 PRV_ADDR2,
                 PRV_CITY,
                 PRV_STATE,
                 PRV_ZIP,
             CRS_ALTERNATES,
             ACK_MATERIAL_ID
         FROM TRACKING.V_COURSES a
         WHERE CRS_KEY=crsKey;

     Tracking.PLC_UTILITIES.get_PLCCourses(crsKey,cvPLCCourses);
     Tracking.Course_Utilities.GET_RELATED_COURSES(crsKey, CVRELATEDCRS);
     Tracking.Course_Utilities.get_CourseProviders(crsKey, cvCoursesProviders);

END get_Courses_by_id;



PROCEDURE get_Courses(cvCourses OUT CoursesCursor, empKey in VARCHAR2)
    IS
 emp varchar2(10);
grp varchar2(50);
 BEGIN


select grp_key into grp from TRACKING_ACCTS.USER_GROUP where usr_key =empKey;

  OPEN cvCourses FOR
                  SELECT CRS_KEY,
                 CRS_CODE,
                CRS_DESCRIPTION,
                CRS_CODE || ' - ' || CRS_DESCRIPTION AS COURSE,
                CRS_DETAILS,
                ANX_KEY,
                ANX_NO,
                DEP_KEY,
                DEP_DESCRIPTION,
                ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                PRV_KEY,
                PRV_DESCRIPTION,
                VLL_KEY_FREQ,
                VLL_KEY_CLASSIFICATION,
                VLL_VALUE_FREQ,
                CRS_FREQUENCY,
                 CRS_CLASSIFICATION,
                CRS_ARCHIVE,
                CRS_ATTACHMENTS,
                PRV_TYPE,
                FIL_KEY,
                PRV_CONTACT,
                PRV_PHONE,
                 PRV_EMAIL,
                 PRV_LOCATION,
                 PRV_ADDR1,
                 PRV_ADDR2,
                 PRV_CITY,
                 PRV_STATE,
                 PRV_ZIP,
             CRS_ALTERNATES,
             ACK_MATERIAL_ID
         FROM TRACKING.V_COURSES a
         WHERE crs_archive='N' and dep_key in (select distinct dep_key from TRACKING_ACCTS.GROUPS_DEPT where grp_key = grp)
         ORDER BY ANX_NO, DEP_DESCRIPTION,CRS_CODE;
END get_Courses;
/*** COURSES LIST END *******************************************************/


/*** COURSE DETAILS START ***************************************************/
PROCEDURE update_CourseDetails(    crsKey IN VARCHAR2,
                                  crsDesc IN VARCHAR2, 
                                  crsDetails IN VARCHAR2,
                                crsFrequency IN VARCHAR2,                                
                                crsArchive IN VARCHAR2,
                                depKey IN VARCHAR2,
                                prvKey IN VARCHAR2,
                                crsAttachments IN VARCHAR2,
                                crsModifiedBy IN VARCHAR2,
                                crsType IN VARCHAR2
                                 ,crsCode in varchar2
                                ,crsClassification IN VARCHAR2
                                 ,ackmatid IN VARCHAR2)
    IS BEGIN
       UPDATE TRACKING.COURSES
       SET CRS_DESCRIPTION = crsDesc,
              CRS_DETAILS = crsDetails,
           CRS_FREQUENCY = crsFrequency,
           CRS_ARCHIVE = crsArchive,
           DEP_KEY = depKey,
           PRV_KEY = prvKey,
           CRS_ATTACHMENTS = crsAttachments,
           CRS_MODIFIEDBY = crsModifiedBy,
           CRS_CLASSIFICATION=crsClassification,
           --CRS_CODE=crsCode,
           ACK_MATERIAL_ID=ackmatid,
           CRS_TYPE = (select vll_key from TRACKING.valuelist where upper(vll_listname) = 'TYPE' and upper(vll_value) = upper(crsType)) --added by JTP 032910
        WHERE CRS_KEY = crsKey;

        UPDATE COURSES_PROVIDERS SET CRP_ISPRIMARYPROVIDER = 'N' WHERE CRS_KEY = crsKey;
        UPDATE COURSES_PROVIDERS SET CRP_ISPRIMARYPROVIDER = 'Y' WHERE CRS_KEY = crsKey AND PRV_KEY = prvkey;

       COMMIT;
END update_CourseDetails;    

/*
PROCEDURE insert_Course (cvCrsKey OUT CrsKeyCursor,
                           crsDesc IN VARCHAR2, 
                           crsDetails IN VARCHAR2,
                         crsFrequency IN VARCHAR2,                                
                         crsArchive IN VARCHAR2,
                         depKey IN VARCHAR2,
                         prvKey IN VARCHAR2,
                         crsAttachments IN VARCHAR2,
                         crsCreatedBy IN VARCHAR2,
                         crsType IN VARCHAR2 
                         ,crsPrefix in varchar2 )
IS 
   crsKey VARCHAR2(50);
   crsNextVal NUMBER;
   crsCode VARCHAR(75);
   CAT_NEXTVAL NUMBER; 
   CRS_PREFIX VARCHAR2(10);
BEGIN
   SELECT COURSES_SEQ.NEXTVAL INTO crsNextVal FROM DUAL;

   crsKey := 'CRS' || crsNextVal; 

   SELECT CATEGORY_SEQ.NEXTVAL INTO CAT_NEXTVAL FROM DUAL;

   crs_prefix := CRSPREFIX;

   INSERT INTO TRACKING.COURSES(
   CRS_KEY,
   CRS_DESCRIPTION, 
   CRS_DETAILS,
   CRS_FREQUENCY,
   CRS_ARCHIVE,
   DEP_KEY,
   PRV_KEY,
   CRS_ATTACHMENTS,
   CRS_CREATEDBY,
   CRS_MODIFIEDBY,
   CRS_CODE,
   CRS_TYPE 
   )
   VALUES
   (
   crsKey,
   crsDesc, 
   crsDetails,
   crsFrequency,                                
   crsArchive,
   depKey,
   prvKey,
   crsAttachments,
   crsCreatedBy,
   crsCreatedBy,
   CRS_PREFIX||LPAD(CAT_NEXTVAL,4,'0'), 
   (SELECT VLL_KEY FROM TRACKING.VALUELIST WHERE upper(vll_listname) = 'TYPE' and upper(vll_value) = upper(crsType)) 
   );

OPEN cvCrsKey FOR
           SELECT crsKey FROM DUAL;

END insert_Course;    
*/

PROCEDURE insert_Course (cvCrsKey OUT CrsKeyCursor,
                           crsDesc IN VARCHAR2, 
                           crsDetails IN VARCHAR2,
                         crsFrequency IN VARCHAR2,                                
                         crsArchive IN VARCHAR2,
                         depKey IN VARCHAR2,
                         prvKey IN VARCHAR2,
                         crsAttachments IN VARCHAR2,
                         crsCreatedBy IN VARCHAR2,
                         crsType IN VARCHAR2 
                         ,crsCode in varchar2
                         ,crsClassification IN VARCHAR2
                          ,ackmatid IN VARCHAR2)
IS 
crsKey VARCHAR2(50);
crsNextVal NUMBER;
BEGIN

    SELECT COURSES_SEQ.NEXTVAL INTO crsNextVal FROM DUAL;

   crsKey := 'CRS' || crsNextVal; 
   INSERT INTO TRACKING.COURSES(
   CRS_KEY,
   CRS_DESCRIPTION, 
   CRS_DETAILS,
   CRS_FREQUENCY,
   CRS_ARCHIVE,
   DEP_KEY,
   PRV_KEY,
   CRS_ATTACHMENTS,
   CRS_CREATEDBY,
   CRS_MODIFIEDBY,
   CRS_CODE,
   CRS_TYPE,
   CRS_CLASSIFICATION,
   ACK_MATERIAL_ID
   )
   VALUES
   (
   crsKey,
   crsDesc, 
   crsDetails,
   crsFrequency,                                
   crsArchive,
   depKey,
   prvKey,
   crsAttachments,
   crsCreatedBy,
   crsCreatedBy,
   crsCode, 
   (SELECT VLL_KEY FROM TRACKING.VALUELIST WHERE upper(vll_listname) = 'TYPE' and upper(vll_value) = upper(crsType)),
   crsClassification,
   ackmatid
   );
   COMMIT;

    OPEN cvCrsKey FOR
           SELECT crsKey FROM DUAL;      

END insert_Course;        


PROCEDURE delete_Course(crsKey IN VARCHAR2)
    IS BEGIN

       INSERT INTO TRACKING.REC_COURSES(
       CRS_DESCRIPTION,
       CRS_DETAILS,
       CRS_FREQUENCY,
       CRS_ARCHIVE,
       DEP_KEY,
       PRV_KEY,
       CRS_ATTACHMENTS
       )
       (SELECT CRS_DESCRIPTION,
       CRS_DETAILS,
       CRS_FREQUENCY,
       CRS_ARCHIVE,
       DEP_KEY,
       PRV_KEY,
       CRS_ATTACHMENTS
       FROM TRACKING.COURSES
       WHERE CRS_KEY = crsKey);

       DELETE FROM TRACKING.COURSES
       WHERE CRS_KEY = crsKey;

       COMMIT;
END delete_Course;       

/*** COURSE DETAILS END *****************************************************/

/*** COURSES LIST SCHEDULE START ********************************************/
PROCEDURE get_CrsSchedule_Filters(cvScheduleFilter OUT ScheduleFilterCursor)
IS BEGIN
 OPEN cvScheduleFilter FOR
        SELECT Id, Value, Value2, Type 
        FROM (SELECT DISTINCT PRV_KEY AS Id, PRV_CODE AS Value, PRV_DESCRIPTION AS Value2, 'PROVIDER' AS Type FROM TRACKING.V_SCHEDULES
            UNION
                SELECT DISTINCT CRS_KEY AS Id, CRS_CODE AS Value, CRS_DESCRIPTION AS Value2, 'COURSE' AS Type FROM TRACKING.V_SCHEDULES
            UNION
                SELECT DISTINCT CSC_TRAINERS AS Id, CSC_TRAINERS AS Value, '' AS Value2, 'TRAINER' AS Type FROM TRACKING.V_SCHEDULES
            UNION
                SELECT DISTINCT TO_CHAR(CSC_DATE, 'MM/DD/YYYY') AS Id, TO_CHAR(CSC_DATE, 'MM/DD/YYYY') AS Value, '' AS Value2, 'CSC_DATE' AS Type FROM TRACKING.V_SCHEDULES
            UNION
                SELECT DISTINCT RPAD(CSC_TIME, 4,'0') AS Id, RPAD(CSC_TIME, 4,'0') AS Value, '' AS Value2, 'CSC_TIME' AS Type FROM TRACKING.V_SCHEDULES
            UNION
                SELECT VLL_KEY AS Id, VLL_TYPE AS Value, '' AS Value2, VLL_LISTNAME AS Type FROM TRACKING.VALUELIST WHERE VLL_LISTNAME = 'SCHEDSTATUS')
        ORDER BY Type;
END get_CrsSchedule_Filters;  

PROCEDURE get_CrsSchedule(cvList OUT ListCursor, crsKey IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER,
    providerIds IN VARCHAR2, courseIds IN VARCHAR2, statusIds IN VARCHAR2, minCapacity IN NUMBER, maxCapacity IN NUMBER, minAvailableSeats IN NUMBER, maxAvailableSeats IN NUMBER,
    startDate IN DATE, endDate IN DATE, scheduledDates IN VARCHAR2, courseCodes IN VARCHAR2, courseNames IN VARCHAR2, notes IN VARCHAR2, location IN VARCHAR2, trainers IN VARCHAR2, providers IN VARCHAR2,
    totalRecord OUT NUMBER)
IS totalPageSize NUMBER;
BEGIN
    SELECT COUNT(*) INTO totalRecord FROM TRACKING.V_SCHEDULES            
     WHERE  (crsKey IS NULL OR crsKey = '' OR CRS_KEY = crsKey)
            AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE || ' - ' || CRS_DESCRIPTION) LIKE lower('%' || searchKey || '%')) OR (LOWER(PRV_CODE || ' - ' || PRV_DESCRIPTION) LIKE LOWER('%' || searchKey || '%')))
            AND (providerIds IS NULL OR PRV_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providerIds))))
            AND (courseIds IS NULL OR CRS_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseIds))))
            AND (statusIds IS NULL OR CSC_STATUS IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(statusIds))))
            AND (minCapacity = 0 OR CSC_CAPACITY >= minCapacity) AND (maxCapacity = 0 OR CSC_CAPACITY <= maxCapacity)
            AND (minAvailableSeats = 0 OR CSC_SEATS_AVAIL >= minAvailableSeats) AND (maxAvailableSeats = 0 OR CSC_SEATS_AVAIL <= maxAvailableSeats)
            AND (startDate IS NULL OR TRUNC(CSC_DATE)>= TRUNC(startDate)) AND (endDate IS NULL OR TRUNC(CSC_DATE) <= TRUNC(endDate))

            AND (courseCodes IS NULL OR courseCodes = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseCodes))))
            AND (courseNames IS NULL OR courseNames = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseNames))))
            AND (notes IS NULL OR notes = '' OR (LOWER(CSC_NOTES) LIKE lower('%' || notes || '%')))
            AND (location IS NULL OR location = '' OR (LOWER(CSC_LOCATION) LIKE lower('%' || location || '%')))
            AND (trainers IS NULL OR trainers = '' OR LOWER(TRIM(CSC_TRAINERS)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(trainers))))
            AND (providers IS NULL OR providers = '' OR LOWER(TRIM(PRV_CODE) || ' - ' || TRIM(PRV_DESCRIPTION)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providers))))
            AND (scheduledDates IS NULL OR scheduledDates = '' OR TO_CHAR(CSC_DATE,'MM/DD/YYYY') IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(scheduledDates))))
            ;

    IF pagesize=0 THEN
        totalPageSize:= totalRecord;
    ELSE
        totalPageSize:= pageSize;
    END IF;     

    OPEN cvList FOR
        SELECT CSC_KEY, ANX_KEY, ANX_NO, ANX_DESCRIPTION, DEP_KEY, DEP_DESCRIPTION, ANX_NO || ' - ' || DEP_DESCRIPTION AS ANNEX, CRS_KEY, CRS_CODE, CRS_DESCRIPTION, CRS_TYPE, CSC_DATE, RPAD(CSC_TIME, 4,'0') AS CSC_TIME,
           CSC_LOCATION, CSC_STATUS, STATUS_VLL_VALUE, CSC_SEATS_AVAIL, CSC_CAPACITY, CSC_TRAINERS, PRV_DESCRIPTION, PRV_CODE, PRV_KEY, CSC_NOTES, FIL_KEY, CRS_ATTACHMENTS
        FROM TRACKING.V_SCHEDULES
       WHERE  (crsKey IS NULL OR crsKey = '' OR CRS_KEY = crsKey)
            AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE || ' - ' || CRS_DESCRIPTION) LIKE lower('%' || searchKey || '%')) OR (LOWER(PRV_CODE || ' - ' || PRV_DESCRIPTION) LIKE LOWER('%' || searchKey || '%')))
            AND (providerIds IS NULL OR PRV_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providerIds))))
            AND (courseIds IS NULL OR CRS_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseIds))))
            AND (statusIds IS NULL OR CSC_STATUS IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(statusIds))))
            AND (minCapacity = 0 OR CSC_CAPACITY >= minCapacity) AND (maxCapacity = 0 OR CSC_CAPACITY <= maxCapacity)
            AND (minAvailableSeats = 0 OR CSC_SEATS_AVAIL >= minAvailableSeats) AND (maxAvailableSeats = 0 OR CSC_SEATS_AVAIL <= maxAvailableSeats)
            AND (startDate IS NULL OR TRUNC(CSC_DATE)>= TRUNC(startDate)) AND (endDate IS NULL OR TRUNC(CSC_DATE) <= TRUNC(endDate))

            AND (courseCodes IS NULL OR courseCodes = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseCodes))))
            AND (courseNames IS NULL OR courseNames = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseNames))))
            AND (notes IS NULL OR notes = '' OR (LOWER(CSC_NOTES) LIKE lower('%' || notes || '%')))
            AND (location IS NULL OR location = '' OR (LOWER(CSC_LOCATION) LIKE lower('%' || location || '%')))
            AND (trainers IS NULL OR trainers = '' OR LOWER(TRIM(CSC_TRAINERS)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(trainers))))
            AND (providers IS NULL OR providers = '' OR LOWER(TRIM(PRV_CODE) || ' - ' || TRIM(PRV_DESCRIPTION)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providers))))
            AND (scheduledDates IS NULL OR scheduledDates = '' OR TO_CHAR(CSC_DATE,'MM/DD/YYYY') IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(scheduledDates))))
           ORDER BY 
           CASE WHEN sortDirection = 'asc' THEN
                CASE WHEN sortColumn = 'coursecode' THEN LOWER(NVL(TRIM(CRS_CODE), ' ')) WHEN sortColumn = 'coursename' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' ')) 
                     WHEN sortColumn = 'providerid' THEN LOWER(NVL(TRIM(PRV_CODE), ' ')) WHEN sortColumn = 'providername' THEN LOWER(NVL(TRIM(PRV_DESCRIPTION), ' '))
                   ELSE NULL 
                END
            END ASC,
            CASE WHEN sortDirection = 'asc' THEN
                CASE WHEN sortColumn = 'scheduleddate' THEN to_timestamp(to_char(CSC_DATE,'YYYY-MM-DD'), 'YYYY-MM-DD') 
                     WHEN sortColumn = 'scheduledtime' THEN to_timestamp(to_char(sysdate,'YYYY-MM-DD') || ' ' || RPAD(CSC_TIME, 4,'0'), 'YYYY-MM-DD HH24:MI') 
                   ELSE NULL 
                END
            END ASC,
            CASE WHEN sortDirection = 'desc' THEN
                CASE WHEN sortColumn = 'coursecode' THEN LOWER(NVL(TRIM(CRS_CODE), ' ')) WHEN sortColumn = 'coursename' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' ')) 
                     WHEN sortColumn = 'providerid' THEN LOWER(NVL(TRIM(PRV_CODE), ' ')) WHEN sortColumn = 'providername' THEN LOWER(NVL(TRIM(PRV_DESCRIPTION), ' '))
                   ELSE NULL 
                END
            END DESC,
            CASE WHEN sortDirection = 'desc' THEN
                CASE WHEN sortColumn = 'scheduleddate' THEN to_timestamp(to_char(CSC_DATE,'YYYY-MM-DD'), 'YYYY-MM-DD') 
                    WHEN sortColumn = 'scheduledtime' THEN to_timestamp(to_char(sysdate,'YYYY-MM-DD') || ' ' || RPAD(CSC_TIME, 4,'0'), 'YYYY-MM-DD HH24:MI') 
                ELSE NULL 
                END
            END DESC
    OFFSET (pageIndex * totalPageSize) ROWS FETCH NEXT totalPageSize ROWS ONLY;

END get_CrsSchedule;

PROCEDURE get_ListRecord(cvList OUT ListCursor)
    IS BEGIN
    OPEN cvList FOR
    SELECT CSC_KEY,
           ANX_KEY,
           ANX_NO,
           ANX_DESCRIPTION,
           DEP_KEY,
           DEP_DESCRIPTION,
           ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
           CRS_KEY,
           CRS_CODE,
           CRS_DESCRIPTION,
           CRS_TYPE,
           CSC_DATE,
           CSC_TIME,
           CSC_LOCATION,
           CSC_STATUS,
           STATUS_VLL_VALUE,
           CSC_SEATS_AVAIL,
           CSC_CAPACITY,
           CSC_TRAINERS,
           PRV_DESCRIPTION,
           PRV_CODE,
           PRV_KEY,
           CSC_NOTES,
           FIL_KEY,
           CRS_ATTACHMENTS
           FROM TRACKING.V_SCHEDULES
           ORDER BY ANX_NO, DEP_DESCRIPTION;

END get_ListRecord;
------------------------------------------------------------------------
PROCEDURE get_CrsSchedule(cvList OUT ListCursor)
    IS BEGIN
    OPEN cvList FOR
    SELECT CSC_KEY,
           ANX_KEY,
           ANX_NO,
           ANX_DESCRIPTION,
           DEP_KEY,
           DEP_DESCRIPTION,
           ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
           CRS_KEY,
           CRS_CODE,
           CRS_DESCRIPTION,
           CRS_TYPE,
           CSC_DATE,
           CSC_TIME,
           CSC_LOCATION,
           CSC_STATUS,
           STATUS_VLL_VALUE,
           CSC_SEATS_AVAIL,
           CSC_CAPACITY,
           CSC_TRAINERS,
           PRV_KEY,
           PRV_CODE,
           PRV_DESCRIPTION,
           CSC_NOTES,
           FIL_KEY,
           CRS_ATTACHMENTS           
           FROM TRACKING.V_SCHEDULES
           ORDER BY CSC_DATE DESC, CSC_TIME ASC;
END get_CrsSchedule;

PROCEDURE get_CrsSchedule(crsKey IN VARCHAR2, cvList OUT ListCursor)
    IS BEGIN
    OPEN cvList FOR
    SELECT CSC_KEY,
           ANX_KEY,
           ANX_NO,
           ANX_DESCRIPTION,
           DEP_KEY,
           DEP_DESCRIPTION,
           ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
           CRS_KEY,
           CRS_CODE,
           CRS_DESCRIPTION,
           CRS_TYPE,
           CSC_DATE,
           CSC_TIME,
           CSC_LOCATION,
           CSC_STATUS,
           STATUS_VLL_VALUE,
           CSC_SEATS_AVAIL,
           CSC_CAPACITY,
           CSC_TRAINERS,
           PRV_KEY,
           PRV_CODE,
           PRV_DESCRIPTION,
           CSC_NOTES,
           FIL_KEY,
           CRS_ATTACHMENTS
           FROM TRACKING.V_SCHEDULES
           WHERE CRS_KEY = crsKey
           ORDER BY CSC_DATE DESC, CSC_TIME ASC;
END get_CrsSchedule;    
PROCEDURE get_CrsSchedule(cscKey IN VARCHAR2, cvList OUT ListCursor)
    IS BEGIN
    OPEN cvList FOR
    SELECT CSC_KEY,
           ANX_KEY,
           ANX_NO,
           ANX_DESCRIPTION,
           DEP_KEY,
           DEP_DESCRIPTION,
           ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
           CRS_KEY,
           CRS_CODE,
           CRS_DESCRIPTION,
           CRS_TYPE,
           CSC_DATE,
           CSC_TIME,
           CSC_LOCATION,
           CSC_STATUS,
           STATUS_VLL_VALUE,
           CSC_SEATS_AVAIL,
           CSC_CAPACITY,
           CSC_TRAINERS,
           PRV_KEY,
           PRV_CODE,
           PRV_DESCRIPTION,
           CSC_NOTES,
           FIL_KEY,
           CRS_ATTACHMENTS
           FROM TRACKING.V_SCHEDULES
           WHERE CSC_KEY = cscKey
           ORDER BY CSC_DATE DESC, CSC_TIME ASC;
END get_CrsSchedule;    
------------------------------------------------------------------------
PROCEDURE GET_IFSCHEDULE_EXIST( IFEXISTS OUT varchar2, OBJKEY IN VARCHAR2)
IS 
CT INT;
BEGIN
SELECT COUNT(*) INTO CT FROM
TRACKING.CRS_SCHEDULE WHERE CRS_KEY = OBJKEY;

IF CT >0
THEN
IFEXISTS := 'Y';
ELSE
IFEXISTS := 'N';
END IF;

END GET_IFSCHEDULE_EXIST; 
-------------------------------------------------------------------------
PROCEDURE GET_SCHEDULE_CRSCERTS(CVCRSCERTS OUT CRSCERTSCURSOR, EMPKEY IN VARCHAR2)
IS 
 dept varchar2(10);
 dept2 varchar2(10);
 provider int;

 BEGIN

select dep_key into dept from TRACKING.v_personnel where usr_key = empkey;

--ADDED THIS PORTION FOR DEBBIE
IF DEPT ='DEP0' THEN DEPT2 := 'DEP16';
ELSE DEPT2 := DEPT;
END IF;
---END DEBBIE'S PORTION

select count(*)  into provider from tracking_accts.v_usr_group_rights where usr_key = empkey and RIGHTS = 'SCHEDULE PROVIDE';

if provider = 0
then dept := '%';
end if;

 open cvcrscerts for
 SELECT CRS_KEY,
                 CRS_CODE,
                CRS_DESCRIPTION ||' (COURSE)'  as CRS_DESCRIPTION,
                CRS_CODE || ' - ' || CRS_DESCRIPTION ||' (COURSE)' AS COURSE,         
                A.ANX_KEY,
                A.ANX_NO,
                A.DEP_KEY,
                A.DEP_DESCRIPTION                         
         FROM TRACKING.V_COURSES a  WHERE crs_archive='N' 
       AND (a.DEP_KEY LIKE '%'||DEPT||'%' or a.DEP_KEY LIKE '%'||DEPT2||'%' )--  AND a.DEP_KEY LIKE '%'||DEPT||'%'
  UNION
  SELECT CLC_KEY,
        CLC_CODE,
        CLC_DESCRIPTION ||' (CER/LIC)',
        CLC_CODEDESC||' (CER/LIC)',
        B.ANX_KEY,
        B.ANX_NO,
        B.DEP_KEY,
        B.DEP_DESCRIPTION
FROM         
         TRACKING.V_CERT_LICENSE B  WHERE clc_archive='N'
         AND (B.DEP_KEY LIKE '%'||DEPT||'%' or B.DEP_KEY LIKE '%'||DEPT2||'%' )--AND B.DEP_KEY LIKE '%'||DEPT||'%'
         ORDER BY CRS_CODE, CRS_DESCRIPTION;


END GET_SCHEDULE_CRSCERTS;



PROCEDURE delete_CrsSchedule(cscKey IN VARCHAR2)
is
ROSTER int;
BEGIN

ROSTER :=0;

select count(ros_key) into roster from TRACKING.crs_roster
where csc_key = cscKey;

if roster = 0
then
   INSERT INTO TRACKING.REC_CRS_SCHEDULE
   (CSC_KEY,
       CRS_KEY,
    CSC_DATE,
      CSC_LOCATION,
      CSC_STATUS,
      CSC_CAPACITY,
      CSC_SEATS_AVAIL,
      CSC_TRAINERS,
      CSC_NOTES,
      CSC_TIME,
      CSC_CREATED,
      CSC_CREATEDBY,
      CSC_MODIFIED,
      CSC_MODIFIEDBY,
      CSC_DELETED,
      CSC_DELETEDBY
   )
   (SELECT  CSC_KEY,
    CRS_KEY,
      CSC_DATE,
      CSC_LOCATION,
      CSC_STATUS,
      CSC_CAPACITY,
      CSC_SEATS_AVAIL,
      CSC_TRAINERS,
      CSC_NOTES,
      CSC_TIME,
      CSC_CREATED,
      CSC_CREATEDBY,
      CSC_MODIFIED,
      CSC_MODIFIEDBY,
    SYSDATE,
    USER
    FROM TRACKING.CRS_SCHEDULE
    WHERE CSC_KEY = cscKey
    );


   DELETE FROM TRACKING.CRS_SCHEDULE
             WHERE CSC_KEY = cscKey;

   COMMIT;  
   end if;

END delete_CrsSchedule;
------------------------------------------------------------------------
PROCEDURE update_crsSchedule(cscKey IN VARCHAR2, 
                            cscDate IN DATE, 
                          cscTime IN VARCHAR2, 
                          cscLocation IN VARCHAR2,
                          cscTrainers IN VARCHAR2,
                          cscCapacity IN NUMBER,
                          cscStatus IN VARCHAR2,
                          cscNotes IN VARCHAR2,
                          pprvkey in varchar2)
IS 
ROSCT number;
BEGIN
   UPDATE TRACKING.CRS_SCHEDULE
   SET CSC_DATE = cscDate,
          CSC_TIME = cscTime,
       CSC_LOCATION = cscLocation,
       CSC_TRAINERS = cscTrainers,
       CSC_CAPACITY = cscCapacity,
       CSC_STATUS = cscStatus,
       CSC_NOTES = cscNotes,
       PRV_KEY = pprvkey
       WHERE CSC_KEY = cscKey;

select count(*) into rosct from tracking.crs_roster where csc_key =csckey;

IF cscStatus = 'VLL17' and rosct > 0 THEN
   tracking.course_utilities.update_crsrosterstatus(cscKey, 'VLL63');  
END IF;

    commit;

END update_crsSchedule;   
------------------------------------------------------------------------
PROCEDURE insert_crsSchedule(crsKey IN VARCHAR2,
                               cscDate IN DATE, 
                          cscTime IN VARCHAR2, 
                          cscLocation IN VARCHAR2,
                          cscTrainers IN VARCHAR2,
                          cscCapacity IN NUMBER,
                          cscStatus IN VARCHAR2,
                          cscNotes IN VARCHAR2,
                          PPRVKEY IN VARCHAR2)
IS BEGIN
   INSERT INTO TRACKING.CRS_SCHEDULE
   (CRS_KEY, CSC_DATE, CSC_TIME, CSC_LOCATION, CSC_TRAINERS, CSC_CAPACITY, CSC_SEATS_AVAIL, CSC_STATUS, CSC_NOTES, PRV_KEY)
   VALUES
   (crsKey, cscDate, cscTime, cscLocation, cscTrainers, cscCapacity, cscCapacity, cscStatus, cscNotes, PPRVKEY);
   COMMIT;
END insert_crsSchedule;                                     
/*** COURSES LIST SCHEDULE END* ********************************************/

/* ROSTER RECORD*/

PROCEDURE GET_ROSTERRECORD(cvRoster OUT ROSTERCURSOR)
  IS BEGIN
  OPEN cvRoster FOR
          SELECT ROS_KEY, 
                   CSC_KEY, 
                 ROS_STATUS, 
                 STATUS_VLL_VALUE, 
                 ANX_KEY, 
                  ANX_NO, 
                 ANX_DESCRIPTION, 
                 DEP_KEY, 
                 DEP_DESCRIPTION, 
                 ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                 EMPL_ID, 
                  LAST_FIRST_NAME, 
                 PLC_KEY, 
                 PLC_CODE, 
                 PLC_DESCRIPTION, 
                 PRIMARY_PHONE,
                 ROS_EMAIL,
                 ROS_CREATED,
                 ROS_MODIFIED,
                 ROS_SECOND_EMAIL,
                 CRS_KEY,
                 CRS_ATTACHMENTS,
                 ECR_KEY,
                 CSC_LOCATION,
                 CRS_CLASSIFICATION,
                 CRS_EXPDATE,
                 FIL_KEY,
                 FIL_NAME,
                 FIL_PATH,
                 NOTIFY_EMAIL
         FROM TRACKING.V_ROSTER
         ORDER BY ANX_NO, DEP_DESCRIPTION, LAST_FIRST_NAME;

END GET_ROSTERRECORD;

PROCEDURE GET_ROSTERRECORD(cscKey IN VARCHAR2, cvRoster OUT ROSTERCURSOR)
  IS BEGIN
  OPEN cvRoster FOR
    SELECT   distinct ROS_KEY, 
                 CSC_KEY, 
                 ROS_STATUS, 
                 STATUS_VLL_VALUE, 
                 ANX_KEY, 
                  ANX_NO, 
                 ANX_DESCRIPTION, 
                 DEP_KEY, 
                 DEP_DESCRIPTION, 
                 ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                 EMPL_ID, 
                  LAST_FIRST_NAME, 
                 PLC_KEY, 
                 PLC_CODE, 
                 PLC_DESCRIPTION,
                 PRIMARY_PHONE,
                 ROS_EMAIL,
                 ROS_CREATED,
                 ROS_MODIFIED,
                 ROS_SECOND_EMAIL,
                 CRS_KEY,
                 CRS_ATTACHMENTS,
                 ECR_KEY,
                 CSC_LOCATION,
                 CRS_CLASSIFICATION,
                 CRS_EXPDATE,
                 FIL_KEY,
                 FIL_NAME,
                 FIL_PATH,
                 NOTIFY_EMAIL
         FROM TRACKING.V_ROSTER
         WHERE CSC_KEY = cscKey
         ORDER BY ANX_NO, DEP_DESCRIPTION, LAST_FIRST_NAME;

END GET_ROSTERRECORD;

PROCEDURE GET_ROSTERRECORD(cscKey IN VARCHAR2, rosEmail IN VARCHAR2, cvRoster OUT ROSTERCURSOR)
  IS BEGIN
  OPEN cvRoster FOR
    SELECT   distinct ROS_KEY, 
                 CSC_KEY, 
                 ROS_STATUS, 
                 STATUS_VLL_VALUE, 
                 ANX_KEY, 
                  ANX_NO, 
                 ANX_DESCRIPTION, 
                 DEP_KEY, 
                 DEP_DESCRIPTION, 
                 ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                 EMPL_ID, 
                  LAST_FIRST_NAME, 
                 PLC_KEY, 
                 PLC_CODE, 
                 PLC_DESCRIPTION,
                 PRIMARY_PHONE,
                 ROS_EMAIL,
                 ROS_CREATED,
                 ROS_MODIFIED,
                 ROS_SECOND_EMAIL,
                 CRS_KEY,
                 CRS_ATTACHMENTS,
                 ECR_KEY,
                 CSC_LOCATION,
                 CRS_CLASSIFICATION,
                 CRS_EXPDATE,
                 FIL_KEY,
                 FIL_NAME,
                 FIL_PATH,
                 NOTIFY_EMAIL     
         FROM TRACKING.V_ROSTER
         WHERE CSC_KEY = cscKey AND LOWER(ROS_EMAIL) = LOWER(rosEmail)
         ORDER BY ANX_NO, DEP_DESCRIPTION, LAST_FIRST_NAME;

END GET_ROSTERRECORD;

PROCEDURE GET_ROSTERRECORD(cvRoster OUT ROSTERCURSOR, emplID IN VARCHAR2)
  IS BEGIN
  OPEN cvRoster FOR
SELECT distinct ROS_KEY, 
                 CSC_KEY, 
                 ROS_STATUS, 
                 STATUS_VLL_VALUE, 
                 ANX_KEY, 
                  ANX_NO, 
                 ANX_DESCRIPTION, 
                 DEP_KEY, 
                 DEP_DESCRIPTION, 
                 ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                 EMPL_ID, 
                  LAST_FIRST_NAME, 
                 PLC_KEY, 
                 PLC_CODE, 
                 PLC_DESCRIPTION, 
                 PRIMARY_PHONE,
                 ROS_EMAIL,
                 ROS_CREATED,
                 ROS_MODIFIED,
                 ROS_SECOND_EMAIL,
                 CRS_KEY,
                 CRS_ATTACHMENTS,
                 ECR_KEY,
                 CSC_LOCATION,
                 CRS_CLASSIFICATION,
                 CRS_EXPDATE,
                 FIL_KEY,
                 FIL_NAME,
                 FIL_PATH,
                 NOTIFY_EMAIL          
         FROM TRACKING.V_ROSTER
         WHERE EMPL_ID = emplID;
END GET_ROSTERRECORD;

--TODO: INSERT INTO EMPLOYEE TABLES WHEN SCHEDULE STATUS IS MARKED AS COMPLETED


PROCEDURE GET_ROSTERRECORD(cvRoster OUT ROSTERCURSOR, RosKey IN VARCHAR2)
  IS BEGIN
  OPEN cvRoster FOR
SELECT distinct  ROS_KEY, 
                   CSC_KEY, 
                     ROS_STATUS, 
                 STATUS_VLL_VALUE, 
                 ANX_KEY, 
                  ANX_NO, 
                 ANX_DESCRIPTION, 
                 DEP_KEY, 
                 DEP_DESCRIPTION, 
                 ANX_NO || ' / ' || DEP_DESCRIPTION AS ANNEX,
                 EMPL_ID, 
                  LAST_FIRST_NAME, 
                 PLC_KEY, 
                 PLC_CODE, 
                 PLC_DESCRIPTION, 
                 PRIMARY_PHONE,
                 ROS_EMAIL,
                 ROS_CREATED,
                 ROS_MODIFIED,
                 ROS_SECOND_EMAIL,
                 CRS_KEY,
                 CRS_ATTACHMENTS,
                 ECR_KEY,
                 CSC_LOCATION,
                 CRS_CLASSIFICATION,
                 CRS_EXPDATE,
                 FIL_KEY,
                 FIL_NAME,
                 FIL_PATH,
                 NOTIFY_EMAIL          
         FROM TRACKING.V_ROSTER
         WHERE ros_key = roskey;
END GET_ROSTERRECORD;

PROCEDURE insert_crsRoster(emplID  IN VARCHAR2, rosStatus IN VARCHAR2, cscKey IN VARCHAR2, rosName IN VARCHAR2, rosEmail IN VARCHAR2,rosPhone IN VARCHAR2, insertBy IN VARCHAR2)
IS 
pSeats INTEGER;
rosStat VARCHAR2(50);
rosCount INTEGER;
BEGIN
   IF (rosStatus = '-') THEN --Automatically set status to 'Schedule' if they didn't select a status from the DDL 
         SELECT VLL_KEY INTO rosStat FROM TRACKING.VALUELIST WHERE VLL_LISTNAME = 'ROSTER' AND VLL_VALUE = 'Schedule';
   ELSE
      rosStat := rosStatus;
   END IF;
   SELECT CSC_SEATS_AVAIL INTO pSeats FROM TRACKING.CRS_SCHEDULE WHERE CSC_KEY = cscKey;

   IF (pSeats > 0) THEN

       rosCount := 0; 
       IF (NVL(rosEmail, '') <> '') THEN
            SELECT count(*) INTO rosCount FROM TRACKING.CRS_ROSTER WHERE CSC_KEY = cscKey AND lower(ROS_EMAIL) = lower(rosEmail);
       END IF;
       IF (NVL(emplID, '-') <> '-') THEN
            SELECT count(*) INTO rosCount FROM TRACKING.CRS_ROSTER WHERE CSC_KEY = cscKey AND EMPL_ID = emplID;
       END IF;

       IF (nvl(rosCount,0) = 0) THEN
            INSERT INTO TRACKING.CRS_ROSTER(EMPL_ID, ROS_STATUS, CSC_KEY, LAST_FIRST_NAME, ROS_EMAIL, ros_phone, ROS_CREATEDBY) 
            VALUES (emplID , rosStat, cscKey, rosName, rosEmail, rosPhone, insertBy); 

       UPDATE TRACKING.CRS_SCHEDULE SET CSC_SEATS_AVAIL = pSeats - 1
            WHERE CSC_KEY = cscKey;

       COMMIT;
       END IF;
   END IF;      

END insert_crsRoster;   

--TODO: INSERT INTO EMPLOYEE TABLES WHEN SCHEDULE STATUS IS MARKED AS COMPLETED
PROCEDURE update_crsRoster(rosKey IN VARCHAR2, rosStatus IN VARCHAR2,  rosEmail IN VARCHAR2,  rosName IN VARCHAR2,  rosPhone IN VARCHAR2)
IS 
rosStatValue VARCHAR(100);
cscKey VARCHAR(50);
emplID VARCHAR(50);
recCt int;
rname varchar2(50);
remail varchar2(70);
oldStat varchar2(30);
tempcrs varchar2(30);
cscloc varchar2(50);
EMPCOMP VARCHAR2(12);
outputStr varchar2(20);
freqDur int;
provider varchar2(30);
BEGIN

    select empl_id into rname from TRACKING.crs_roster where ros_key = roskey;
    select ros_status into oldStat from TRACKING.crs_roster where ros_key = roskey;

    if rname <> '-'
    then
       UPDATE TRACKING.CRS_ROSTER
       SET ROS_STATUS = rosStatus
       WHERE ROS_KEY = rosKey;
    else
       UPDATE TRACKING.CRS_ROSTER
       SET ROS_STATUS = rosStatus,
       LAST_FIRST_NAME = rosName,
       ROS_EMAIL =rosEmail,
       ROS_PHONE = rosPhone
       WHERE ROS_KEY = rosKey;
     end if;


   /**BELOW USED TO INSERT INTO EMPLOYEE RECORD ONCE STATUS SET TO 'ATTENDED'**/ 

   --GET STATUS 
   SELECT VLL_VALUE INTO rosStatValue FROM TRACKING.VALUELIST WHERE VLL_LISTNAME = 'ROSTER' AND VLL_KEY = rosStatus;
   --GET EMPLOYEE ID            
   SELECT EMPL_ID INTO emplID FROM TRACKING.CRS_ROSTER WHERE ROS_KEY = rosKey;

   --GET CSC_KEY (SCHEDULE KEY)           
   SELECT CSC_KEY INTO cscKey FROM TRACKING.CRS_ROSTER WHERE ROS_KEY = rosKey;    

   SELECT CRS_KEY, TO_CHAR(csc_date,'MM/DD/YYYY'), CSC_LOCATION, prv_key INTO TEMPCRS, EMPCOMP, CSCLOC, provider FROM TRACKING.CRS_SCHEDULE WHERE CSC_KEY = CSCKEY;                      

  IF emplid <> '-' AND rosStatus = 'VLL19' THEN --CHECK IF EMPLOYEE AND STATUS = 'ATTENDED' 
    if substr(TEMPCRS, 0,3) = 'CRS' THEN                
            select count(*) into recCt from TRACKING.emp_course_record where crs_compdate = (select csc_date from TRACKING.v_schedules where csc_key = CSCKEY) and emp_key = emplID and crs_key = tempcrs; 
            if recCt = 0 then
                select (select vll_value from valuelist v where v.vll_key = c.crs_frequency)freq into freqdur  from tracking.courses c where c.crs_key =tempcrs;                            
                EMPLOYEE_UTILITIES.INSERT_EMPTRNREC(emplID,TEMPCRS, cscloc,'COURSES',EMPCOMP, NULL, NULL, NULL,NULL,outputStr,NULL,provider, rosKey);
            end if;
    ELSE      
        select count(*) into recCt from TRACKING.emp_cert_license where clc_compdate = (select csc_date from TRACKING.v_schedules where csc_key = CSCKEY)  and emp_key = emplID and clc_key = tempcrs;                
        if recCt = 0 then                   
            select (select vll_value from valuelist v where v.vll_key = c.clc_frequency)freq into freqdur  from tracking.cert_license c where c.crs_key =tempcrs;     
                EMPLOYEE_UTILITIES.INSERT_EMPTRNREC(EMPLID,TEMPCRS, ' ','CERT',EMPCOMP, NULL, NULL, NULL,NULL,outputStr,NULL,provider, rosKey);                
        end if;
    END IF;
  END IF;    

    --recCt:=0;

    /*TAKE OUT RECORDS FROM EMP_COURSES IF EMPLOYEE MISSED THE TRAINING */
    --select count(*) into recCT from TRACKING.emp_course_record WHERE EMP_KEY = EMPLID and crs_key =(select crs_key from TRACKING.crs_roster where ros_key = roskey); 

    IF ROSSTATUS = 'VLL20' OR ROSSTATUS = 'VLL63' THEN --and recCT > 0  THEN 
        DELETE FROM TRACKING.EMP_COURSE_RECORD WHERE EMP_KEY = EMPLID AND CRS_KEY = TEMPCRS AND (ROS_KEY = rosKey OR TO_CHAR(CRS_COMPDATE,'MM/DD/YYYY') = EMPCOMP);
        DELETE FROM TRACKING.EMP_CERT_LICENSE WHERE EMP_KEY = EMPLID AND CLC_KEY = TEMPCRS AND (ROS_KEY = rosKey OR TO_CHAR(CLC_COMPDATE,'MM/DD/YYYY') = EMPCOMP);
    end if;

    IF rosStatus = 'VLL63' THEN
        UPDATE TRACKING.CRS_SCHEDULE SET CSC_SEATS_AVAIL = CSC_SEATS_AVAIL + 1 WHERE CSC_KEY = cscKey;
    ELSIF rosStatus = 'VLL18' and oldstat <> 'VLL18' THEN  
        UPDATE TRACKING.CRS_SCHEDULE SET CSC_SEATS_AVAIL = CSC_SEATS_AVAIL - 1 WHERE CSC_KEY = cscKey;
    END IF;

   COMMIT;

END update_crsRoster;

PROCEDURE delete_crsRoster(rosKey IN VARCHAR2, cscKey IN VARCHAR2)
IS 
recCt int;
crsKey varchar2(50);
BEGIN 
   SELECT COUNT(*) INTO recCt FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(rosKey));
   SELECT CRS_KEY INTO crsKey FROM TRACKING.CRS_SCHEDULE WHERE CSC_KEY = cscKey;

   IF recCt > 0 AND crsKey IS NOT NULL THEN
        IF(SUBSTR(crsKey, 0, 3) = 'CRS') THEN
            DELETE FROM EMP_COURSE_RECORD WHERE ECR_KEY IN (
                SELECT ECR_KEY FROM V_ROSTER WHERE ROS_STATUS = 'VLL19' AND ROS_KEY IN (SELECT COLUMN_VALUE FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(rosKey))WHERE COLUMN_VALUE <> '-')
            );
            COMMIT;
        END IF;

        IF(SUBSTR(crsKey, 0, 3) = 'CLC') THEN
            DELETE FROM EMP_CERT_LICENSE WHERE ECL_KEY IN (
                SELECT ECR_KEY FROM V_ROSTER WHERE ROS_STATUS = 'VLL19' AND ROS_KEY IN (SELECT COLUMN_VALUE FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(rosKey))WHERE COLUMN_VALUE <> '-')
            );
            COMMIT;
        END IF;

        INSERT INTO TRACKING.REC_CRS_ROSTER (ROS_KEY, ROS_CREATEDBY, ROS_CREATED, ROS_MODIFIEDBY, ROS_MODIFIED, EMPL_ID, ROS_STATUS, CSC_KEY, LAST_FIRST_NAME, ROS_DELETED, ROS_DELETEDBY)
        (SELECT ROS_KEY, ROS_CREATEDBY, ROS_CREATED, ROS_MODIFIEDBY, ROS_MODIFIED, EMPL_ID, ROS_STATUS, CSC_KEY, LAST_FIRST_NAME, SYSDATE, USER FROM TRACKING.CRS_ROSTER 
                WHERE ROS_KEY IN (SELECT * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(rosKey))));

        COMMIT;

        DELETE FROM TRACKING.CRS_ROSTER WHERE ROS_KEY IN (SELECT * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(rosKey)));
        commit;

        UPDATE TRACKING.CRS_SCHEDULE set CSC_SEATS_AVAIL = CSC_SEATS_AVAIL + recCt where  CSC_KEY = cscKey;
        COMMIT;

   END IF;
END delete_crsRoster;

PROCEDURE update_crsRosterStatus(rosKey IN VARCHAR2, rosStatus IN VARCHAR2)
IS 
tempcsc varchar2(50);
tempcrs varchar2(50);
tempemp varchar(10);
tempprv varchar(10);
recCt int;
cscloc varchar2(200);
EMPCOMP VARCHAR2(12);
outputStr varchar2(20);
freqDur int;
BEGIN

IF(SUBSTR(rosKey, 0, 3) = 'CSC') THEN --> UPDATING ROSTER STATUS FOR ALL SIGNED UP TO A COURSE
    UPDATE TRACKING.CRS_ROSTER
    SET ROS_STATUS = rosStatus
    WHERE CSC_KEY = rosKey; --- rosKey IS ACTUALLY A CSC_KEY (SCHEDULE KEY)

    COMMIT;
ELSE

    select csc_key, empl_id into tempcsc, tempemp from tracking.crs_roster  where ros_key = rosKey;
    select crs_key, csc_location, TO_CHAR(csc_date,'MM/DD/YYYY') into tempcrs, cscloc, EMPCOMP from tracking.v_schedules where csc_key = tempcsc;
    select prv_key into tempprv from tracking.crs_schedule where csc_key = tempcsc;    

    --IF(rosStatus = 'VLL19' AND TEMPEMP <> '-') THEN --CHECK IF STATUS = 'ATTENDED' 
    IF(rosStatus = 'VLL19') THEN --CHECK IF STATUS = 'ATTENDED' 
     if substr(TEMPCRS, 0,3) = 'CRS' THEN          
        select count(*) into recCt from tracking.emp_course_record where (TEMPEMP = '-' AND ros_key = rosKey) OR (TEMPEMP <> '-' AND crs_compdate = (select csc_date from tracking.v_schedules where csc_key = tempcsc) and emp_key = tempemp and crs_key = tempcrs); 
        if recCt = 0 then
            select (select vll_value from valuelist v where v.vll_key = c.crs_frequency)freq into freqdur  from tracking.courses c where c.crs_key =tempcrs;                         
            EMPLOYEE_UTILITIES.INSERT_EMPTRNREC(TEMPEMP,TEMPCRS, cscloc,'COURSES',EMPCOMP, NULL, NULL, NULL,NULL,outputStr,NULL,tempprv, rosKey);                            
        end if;
        ELSE      
            select count(*) into recCt from tracking.emp_cert_license where (TEMPEMP = '-' AND ros_key = rosKey) OR (TEMPEMP <> '-' AND clc_compdate = (select csc_date from tracking.v_schedules where csc_key = tempcsc)  and emp_key = tempemp and clc_key = tempcrs);                
            if recCt = 0 then                   
                select (select vll_value from valuelist v where v.vll_key = c.clc_frequency)freq into freqdur  from tracking.cert_license c where c.clc_key =tempcrs;     
                EMPLOYEE_UTILITIES.INSERT_EMPTRNREC(TEMPEMP,TEMPCRS, ' ','CERT',EMPCOMP, NULL, NULL, NULL,NULL,outputStr,NULL,tempprv, rosKey);                
            end if;
        END IF;   
    END IF;    

    IF ROSSTATUS = 'VLL20' OR ROSSTATUS = 'VLL63' THEN --and recCT > 0  THEN 
        DELETE FROM TRACKING.EMP_COURSE_RECORD WHERE EMP_KEY = TEMPEMP AND CRS_KEY = TEMPCRS AND (ROS_KEY = rosKey OR TO_CHAR(CRS_COMPDATE,'MM/DD/YYYY') = EMPCOMP);
        DELETE FROM TRACKING.EMP_CERT_LICENSE WHERE EMP_KEY = TEMPEMP AND CLC_KEY = TEMPCRS AND (ROS_KEY = rosKey OR TO_CHAR(CLC_COMPDATE,'MM/DD/YYYY') = EMPCOMP);
    end if;
    
    IF (rosStatus = 'VLL63') THEN -- CHECK IF STATUS = 'CANCELLED'
       UPDATE TRACKING.CRS_SCHEDULE SET CSC_SEATS_AVAIL = CSC_SEATS_AVAIL + (SELECT COUNT(1) FROM TRACKING.CRS_ROSTER WHERE csc_KEY = tempcsc) WHERE CSC_KEY = tempcsc; 
    END IF;
    
    UPDATE TRACKING.CRS_ROSTER SET ROS_STATUS = rosStatus WHERE ros_KEY = rosKey;

    COMMIT;
END IF; 

END update_crsRosterStatus;

PROCEDURE update_crsRosterNotifyEmail(rosKey IN VARCHAR2, rosNotifyEmail IN VARCHAR2)
IS 
BEGIN

IF(SUBSTR(rosKey, 0, 3) = 'CSC') THEN --> UPDATING ROSTER STATUS FOR ALL SIGNED UP TO A COURSE
    UPDATE TRACKING.CRS_ROSTER
    SET NOTIFY_EMAIL = rosNotifyEmail
    WHERE CSC_KEY = rosKey; --- rosKey IS ACTUALLY A CSC_KEY (SCHEDULE KEY)
    COMMIT;
ELSE

    UPDATE TRACKING.CRS_ROSTER SET NOTIFY_EMAIL = rosNotifyEmail WHERE ros_KEY IN (SELECT * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(rosKey)));
    commit;
END IF; 

END update_crsRosterNotifyEmail;

PROCEDURE GET_RELATED_COURSES(CRSKEY IN VARCHAR2, CVRELATEDCRS OUT RELATEDCRSCURSOR)
IS
BEGIN
OPEN CVRELATEDCRS FOR
select crs_key, 
crs_code, 
crs_description, 
anx_no, 
prv_description, 
crs_frequency 
from v_courses 
WHERE CRS_KEY IN (SELECT CRS_ALT FROM TRACKING.COURSE_ALTERNATES WHERE CRS_KEY = CRSKEY AND COA_DEACTIVATE IS NULL) AND nvl(CRS_ARCHIVE, 'Y') = 'N'
ORDER BY CRS_DESCRIPTION;

END;

-------------------------------------------------------------------------------------------------
-------------------------------------------------------------------------------------------------
PROCEDURE UPDATE_RELATED_CRS(CRSKEY IN VARCHAR2, CRSRELATED IN VARCHAR2)
IS
tempct int;
BEGIN

INSERT INTO TRACKING.COURSE_ALTERNATES(CRS_KEY, CRS_ALT, COA_EFFECTIVE)
VALUES(CRSKEY, CRSRELATED, SYSDATE);

COMMIT;

END;

-------------------------------------------------------------------------------------------------
PROCEDURE DELETE_RELATED_CRS(CRSKEY in varchar2,CRSRELATED IN VARCHAR2)
IS
tempalt varchar2(500);
BEGIN
UPDATE TRACKING.COURSE_ALTERNATES SET COA_DEACTIVATE = SYSDATE
WHERE CRS_KEY = CRSKEY AND CRS_ALT IN (select * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(CRSRELATED)));

COMMIT;
END;


PROCEDURE DELETE_RELATED_CRS(CRSKEY in varchar2)
IS
tempalt varchar2(500);
BEGIN
UPDATE TRACKING.COURSE_ALTERNATES SET COA_DEACTIVATE = SYSDATE
WHERE CRS_KEY = CRSKEY;

COMMIT;
END;
----------------------------------------------------------------------------------------------------
PROCEDURE GET_COURSETRAINREC(PCRSKEY IN VARCHAR2, PCRSTRAINCURSOR OUT CRSTRAINCURSOR)
IS
BEGIN
OPEN PCRSTRAINCURSOR FOR
select    ecr_key,
            emp_key, 
            usr_fullname, 
            crs_key, 
            crs_compdate, 
            crs_expdate, 
            dep_key, 
            dep_description,
            fil_key, 
            anx_no,
            prv_key,
            prv_code,
            crs_location  from TRACKING.v_emp_course_record v
         where v.crs_key = PCRSKEY
         order by usr_fullname, crs_compdate;

END GET_COURSETRAINREC;

PROCEDURE UPLOAD_ROSTER_FILE ( pCSCKEY IN VARCHAR2,pfilName IN VARCHAR2, pfilSize IN NUMBER, pfilType IN VARCHAR2, pfilPath IN VARCHAR2, pnewFilPath OUT VARCHAR2)
IS
FILECT INT;

BEGIN

SELECT COUNT(*) INTO FILECT FROM TRACKING.FILES WHERE OBJ_KEY = PCSCKEY;

IF FILECT >0 THEN
    UPDATE TRACKING.FILES SET FIL_NAME = PFILNAME, FIL_TYPE = PFILTYPE, FIL_SIZE = PFILSIZE, FIL_PATH = PFILPATH
    WHERE OBJ_KEY = PCSCKEY
    RETURNING FIL_PATH INTO pnewFilPath;
ELSE
    INSERT INTO TRACKING.FILES(FIL_NAME, FIL_TYPE, FIL_SIZE, OBJ_KEY, FIL_PATH)
        VALUES(pfilName, pfilType, pfilSize, pCSCKey, pfilPath)
    RETURNING FIL_PATH INTO pnewFilPath;
END IF;

commit;

END UPLOAD_ROSTER_FILE;

PROCEDURE GET_TRAINMATERIAL(PCRSKEY IN VARCHAR2, PTRAINMATERIAL OUT PTRAINMATERIALCURSOR)
IS
matct number;
BEGIN

--select count(*) into matct from tracking.materials m where m.obj_key = PCRSKEY;

--if matct > 0 then
OPEN PTRAINMATERIAL FOR
        SELECT MAT_KEY,
        MAT_NAME,
        MAT_TYPE,
        --trim(to_char((mat_size/1000000),'99990D99')) || ' MB' MAT_SIZE,
        MAT_SIZE,
        MAT_DESCRIPTION,
        MAT_URL,
        MAT_CREATED,
        MAT_CREATEDBY,
        MAT_MODIFIED,
        MAT_MODIFIEDBY,
        MAT_PATH,
        ICO_KEY,
        OBJ_KEY,
        MAT_PLC 
        from TRACKING.MATERIALS M
            JOIN TRACKING.COURSES C ON M.OBJ_KEY = C.CRS_KEY
         where M.OBJ_key = PCRSKEY AND (C.ACK_MATERIAL_ID IS NULL OR C.ACK_MATERIAL_ID = '' OR  M.MAT_KEY <> C.ACK_MATERIAL_ID)
         order by MAT_DESCRIPTION;

--ELSE
    --OPEN PTRAINMATERIAL FOR
        --SELECT '' MAT_KEY,
        --''MAT_NAME,
        --''MAT_TYPE,
        --''MAT_SIZE,
        --''MAT_DESCRIPTION,
        --''MAT_URL,
        --null MAT_CREATED,
       --'' MAT_CREATEDBY,
       -- null MAT_MODIFIED,
       -- null MAT_MODIFIEDBY,
       -- ''MAT_PATH,
       -- ''ICO_KEY,
       -- pcrskey OBJ_KEY from dual;
       --  end if;

END GET_TRAINMATERIAL;

PROCEDURE GET_TRAINMATERIAL_BY_ID(MATKEY IN VARCHAR2, PTRAINMATERIAL OUT PTRAINMATERIALCURSOR)
IS
matct number;
BEGIN

OPEN PTRAINMATERIAL FOR
        SELECT MAT_KEY,
        MAT_NAME,
        MAT_TYPE,
        --trim(to_char((mat_size/1000000),'99990D99')) || ' MB' MAT_SIZE,
        MAT_SIZE,
        MAT_DESCRIPTION,
        MAT_URL,
        MAT_CREATED,
        MAT_CREATEDBY,
        MAT_MODIFIED,
        MAT_MODIFIEDBY,
        MAT_PATH,
        ICO_KEY,
        OBJ_KEY,
        MAT_PLC 
            from TRACKING.MATERIALS M            
         where M.MAT_KEY = MATKEY
         order by MAT_DESCRIPTION;

END GET_TRAINMATERIAL_BY_ID;

PROCEDURE INSERT_TRAINMATERIAL(POBJKEY IN VARCHAR2,pMATName IN VARCHAR2, pMATSize IN NUMBER, pMATType IN VARCHAR2, pMATPath IN VARCHAR2, pdesc in varchar2, purl in varchar2, pmatPlc in varchar2, PTRAINMATERIAL OUT PTRAINMATERIALCURSOR)
IS        
materialKey varchar2(50);
BEGIN

     IF (pmatName IS NOT NULL) THEN      

         INSERT INTO TRACKING.MATERIALS (MAT_NAME, MAT_TYPE, MAT_SIZE, OBJ_KEY, MAT_PATH, MAT_DESCRIPTION, MAT_URL, MAT_PLC)
            VALUES(pmatName, NVL(pmatType,'.url'), NVL(pmatSize,10), pObjKey, pMATPath, pDesc, substr(pUrl,0,1999), pmatPlc)                     
         RETURNING MAT_KEY into materialKey;

        COMMIT;

        OPEN PTRAINMATERIAL FOR
           SELECT MAT_KEY, MAT_NAME, MAT_TYPE, MAT_SIZE, MAT_DESCRIPTION, MAT_URL, MAT_CREATED, MAT_CREATEDBY, MAT_MODIFIED, MAT_MODIFIEDBY, MAT_PATH, ICO_KEY, OBJ_KEY, MAT_PLC 
            FROM TRACKING.MATERIALS M where M.MAT_KEY = materialKey;
     END IF;

END INSERT_TRAINMATERIAL;


  -------------------------------COURSE_PROVIDER PROCEDURE STRAT------------------------------------------------


PROCEDURE get_CourseProviders(crsKey IN VARCHAR2,cvCoursesProviders OUT courseproviderCursor)
IS BEGIN
   OPEN cvCoursesProviders FOR

 SELECT
    crp_key,
    cp.prv_key,
    cp.crs_key,
    crp_created,
    crp_createdby,
    crp_modified,
    crp_modifiedby,
    crp_notes,
    crp_isprimaryprovider,
    PRV_DESCRIPTION,
    CRS_DESCRIPTION,
    PRV_CODE
FROM
    courses_providers cp 
    INNER JOIN COURSES c ON cp.crs_key=c.crs_key
    INNER JOIN PROVIDERS p ON cp.prv_key=p.prv_key
    WHERE cp.crs_key=crskey;

END get_CourseProviders;



PROCEDURE insert_ProviderToCourse(prvKey IN VARCHAR2, crsKey IN VARCHAR2,crpIsPrimaryProvider IN CHAR)
IS BEGIN
   INSERT INTO TRACKING.COURSES_PROVIDERS
   (PRV_KEY, CRS_KEY,CRP_ISPRIMARYPROVIDER)
   VALUES
   (prvKey, crsKey,crpIsPrimaryProvider);
   COMMIT;
END insert_ProviderToCourse;   

PROCEDURE delete_ProviderFromCourse(crpKey IN VARCHAR2)
IS BEGIN
   DELETE FROM TRACKING.COURSES_PROVIDERS
   WHERE crp_key = crpKey;  
   COMMIT;
END delete_ProviderFromCourse;      

PROCEDURE delete_ProviderFromCourse(prvKey IN VARCHAR2, crsKey IN VARCHAR2) IS
BEGIN
   DELETE FROM TRACKING.COURSES_PROVIDERS
   WHERE 
      CRS_KEY = crsKey 
      AND (
         PRV_KEY IS NULL 
         OR PRV_KEY='' 
         OR PRV_KEY IN (select * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(prvKey))) 
      );  
   COMMIT;
END delete_ProviderFromCourse;



   -------------------------------COURSE_PROVIDER PROCEDURE END------------------------------------------------


END Course_Utilities;