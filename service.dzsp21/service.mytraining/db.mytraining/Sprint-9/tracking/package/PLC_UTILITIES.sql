create or replace PACKAGE          PLC_UTILITIES AS
/******************************************************************************
   NAME:       OTHER_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        11/10/2008             1. Created this package.
******************************************************************************/
--PLC
TYPE PLCRECORD IS RECORD
(
plcKey         V_PLC.PLC_KEY%TYPE,
plcCode         V_PLC.PLC_CODE%TYPE,
plcDesc         V_PLC.PLC_DESCRIPTION%TYPE,
jobDesc         V_PLC.JOB_DESCRIPTION%TYPE,
anxKey         V_PLC.ANX_KEY%TYPE,
anxNo         V_PLC.ANX_NO%TYPE,
anxDesc         V_PLC.ANX_DESCRIPTION%TYPE,
depKey         V_PLC.DEP_KEY%TYPE,
depDesc         V_PLC.DEP_DESCRIPTION%TYPE
);

TYPE PLCCURSOR IS REF CURSOR RETURN PLCRECORD;

PROCEDURE GET_PLCRECORDS(dept in varchar2,cvPLC OUT PLCCURSOR);
PROCEDURE GET_PLCRECORDS(cvPLC OUT PLCCURSOR);

--PLC CERTS & LICENSES
TYPE PCLRECORD IS RECORD
(     pcl_key v_plc_cert.pcl_key%type,
      clc_key v_plc_cert.clc_key%TYPE,
      clc_code v_plc_cert.clc_code%TYPE,
     clc_description v_plc_cert.clc_description%TYPE,
     clc_category v_plc_cert.clc_category%TYPE
);
TYPE PCLCURSOR IS REF CURSOR RETURN PCLRECORD;

PROCEDURE GET_PCLRECORDS(plckey in varchar2,cvPCL OUT PCLCURSOR);

TYPE PLCCertLicRecord IS RECORD(
pcrKey        V_PLC_CERT.PCL_KEY%TYPE,
plcKey        V_PLC_CERT.PLC_KEY%TYPE,
crs_key        V_PLC_CERT.CLC_KEY%TYPE,
plcCode        V_PLC_CERT.PLC_CODE%TYPE,
depKey        V_PLC_CERT.DEP_KEY%TYPE,
plcDesc        V_PLC_CERT.PLC_DESCRIPTION%TYPE,
crsCode        V_PLC_CERT.CLC_CODE%TYPE,
crsDesc        V_PLC_CERT.CLC_DESCRIPTION%TYPE
);

TYPE PLCCertLicCursor IS REF CURSOR RETURN PLCCertLicRecord;

PROCEDURE get_PLCCertLic(clcKey IN VARCHAR2, cvPLCCertLic OUT PLCCertLicCursor);
PROCEDURE insert_PLCsToCertLic(plcKey IN VARCHAR2, clcKey IN VARCHAR2);
PROCEDURE delete_PLCsFromCertLic(pclKey IN VARCHAR2);
PROCEDURE get_UnassignedPLCCertLic(clcKey IN VARCHAR2, cvPLC OUT PLCCURSOR);
---------------------------------------------------------------------------------

--PLC Required Courses
TYPE PCRRECORD IS RECORD
(
      pcr_key v_req_courses_byplc.pcr_key%TYPE,
     crs_key v_req_courses_byplc.crs_key%TYPE,
      crs_code v_req_courses_byplc.crs_code%TYPE, 
     crs_description v_req_courses_byplc.CRS_DESCRIPTION%TYPE,
     crs_type v_req_courses_byplc.crs_type%TYPE, 
     crs_frequency v_req_courses_byplc.crs_frequency%TYPE 
);
TYPE PCRCURSOR IS REF CURSOR RETURN PCRRECORD;

PROCEDURE GET_PCRRECORDS(plckey in varchar2,cvPCR OUT PCRCURSOR);

TYPE PLCCoursesRecord IS RECORD(
pcrKey        V_PLC_COURSES.PCR_KEY%TYPE,
plcKey        V_PLC_COURSES.PLC_KEY%TYPE,
crs_key        V_PLC_COURSES.CRS_KEY%TYPE,
plcCode        V_PLC_COURSES.PLC_CODE%TYPE,
depKey        V_PLC_COURSES.DEP_KEY%TYPE,
plcDesc        V_PLC_COURSES.PLC_DESCRIPTION%TYPE,
crsCode        V_PLC_COURSES.CRS_CODE%TYPE,
crsDesc        V_PLC_COURSES.CRS_DESCRIPTION%TYPE,
anxKey        VARCHAR2(50)      
);

TYPE PLCCoursesCursor IS REF CURSOR;

PROCEDURE get_PLCCourses(crsKey IN VARCHAR2, cvPLCCourses OUT PLCCoursesCursor);
PROCEDURE insert_PLCsToCourse(plcKey IN VARCHAR2, crsKey IN VARCHAR2);
PROCEDURE delete_PLCsFromCourse(pcrKey IN VARCHAR2);
PROCEDURE delete_PLCsFromCourse(plcKey IN VARCHAR2, crsKey IN VARCHAR2);
PROCEDURE get_UnassignedPLCCourses(crsKey IN VARCHAR2, cvPLC OUT PLCCURSOR);


PROCEDURE get_UnassignedPLCCourses(cvPLCCourses OUT PLCCoursesCursor, plcKey IN VARCHAR2);

TYPE PLCCourseFiltersCursor IS REF CURSOR;
PROCEDURE get_PLCCourse_Filters(cvPLCCourseFilters OUT PLCCourseFiltersCursor, plcKey IN VARCHAR2);

PROCEDURE get_PLCCourses(cvPLCCourses OUT PLCCoursesCursor, plcKey IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER, courseCodes IN VARCHAR2, courseNames IN VARCHAR2, classificationIds IN VARCHAR2, frequencyIds IN VARCHAR2, totalRecord OUT NUMBER);
PROCEDURE get_PLCCourses(cvPLCCourses OUT PLCCoursesCursor, pcrKey IN VARCHAR2, plcKey IN VARCHAR2, crsKey IN VARCHAR2);

---------------------------------------------------------------

--PLC Job Description
TYPE JOBRECORD IS RECORD
(
plc_key PLC.PLC_KEY%TYPE,
plc_job_desc PLC.JOB_DESCRIPTION%TYPE
);

TYPE JOBCURSOR IS REF CURSOR RETURN JOBRECORD;

PROCEDURE GETJOB_DESC_RECORDS(plckey in varchar2,cvJOB OUT JOBCURSOR);

PROCEDURE UPDATE_JOBDESC(plckey in varchar2, jobdesc_upd IN clob);

PROCEDURE INSERT_JOBDESCRIPTION(plcKey IN VARCHAR2, jobName IN VARCHAR2, jobSize IN NUMBER, jobType IN VARCHAR2, jobPath IN VARCHAR2, jobTitle IN VARCHAR2, jobDesc IN VARCHAR2, jobUploadedBy IN VARCHAR2, newJobPath OUT VARCHAR2);

TYPE PJOBDESCCURSOR IS REF CURSOR;
PROCEDURE GET_JOBDESCFILES(PPLCKEY IN VARCHAR2, PJOBDESCFILES OUT PJOBDESCCURSOR);

PROCEDURE get_PLCJobDescFiles(cvPLCJobDescFiles OUT PJOBDESCCURSOR, plcKey IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER, totalRecord OUT NUMBER);
PROCEDURE get_PLCJobDescFiles(cvPLCJobDescFiles OUT PJOBDESCCURSOR, jobKey IN VARCHAR2);

END PLC_UTILITIES;