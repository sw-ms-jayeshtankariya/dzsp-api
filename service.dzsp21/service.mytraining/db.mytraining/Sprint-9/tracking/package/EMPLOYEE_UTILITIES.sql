create or replace PACKAGE          Employee_Utilities AS
/******************************************************************************
   NAME:       EMPLOYEE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        1/7/2009             1. Created this package.
******************************************************************************/


TYPE EMPLISTCURSOR IS REF CURSOR;-- RETURN EMPLISTRECORD;
TYPE EMPLISTDYNAMICCURSOR IS REF CURSOR;

PROCEDURE get_EmployeeList(pempListCursor OUT EMPLISTCURSOR);
PROCEDURE get_EmployeeListForRoster(csckey IN VARCHAR2, depkey IN VARCHAR2, anxkey IN VARCHAR2, pempListCursor OUT EMPLISTCURSOR);
PROCEDURE get_EmployeeToRead(PUSRKEY IN VARCHAR2, pempListCursor OUT EMPLISTCURSOR);
PROCEDURE get_EmployeeToWRITE(PUSRKEY IN VARCHAR2, pempListCursor OUT EMPLISTCURSOR);
-------------------------------------------------------------------------------

TYPE EMPTRNSCHEDRECORD IS RECORD(
froskey TRACKING.V_EMP_TRN_ROSTER.ROS_KEY%TYPE,
fempkey TRACKING.V_EMP_TRN_ROSTER.EMPL_ID%TYPE,
fcrskey TRACKING.V_EMP_TRN_ROSTER.CRS_KEY%TYPE,
fcrsdesc TRACKING.V_EMP_TRN_ROSTER.CRS_DESC%TYPE,
fcscloc TRACKING.V_EMP_TRN_ROSTER.CSC_LOCATION%TYPE,
fcscdate TRACKING.V_EMP_TRN_ROSTER.CSC_DATE%TYPE,
fcsckey TRACKING.V_EMP_TRN_ROSTER.CSC_KEY%TYPE,
fmand TRACKING.V_EMP_TRN_ROSTER.MANDATORY%TYPE);

TYPE EMPTRNSCHEDCURSOR IS REF CURSOR RETURN EMPTRNSCHEDRECORD;

PROCEDURE get_EmpTrnSched(pempID IN VARCHAR2, pempTrnSchedCursor OUT EMPTRNSCHEDCURSOR);

-------------------------------------------------------------------------------
TYPE EMPTRNRECCURSOR IS REF CURSOR;

PROCEDURE get_EmpTrnRec(pempID IN VARCHAR2, pempTrnRecCursor OUT EMPTRNRECCURSOR);
PROCEDURE get_EmpTrnRec(pempKey IN VARCHAR2, pcrsKey IN VARCHAR2, pCompDate IN DATE, pempTrnRecCursor OUT EMPTRNRECCURSOR);
PROCEDURE get_EmpTrnRec(pempKey IN VARCHAR2, pcrsKey IN VARCHAR2, pCompDate IN DATE, pECRKey IN VARCHAR2, pempTrnRecCursor OUT EMPTRNRECCURSOR);
PROCEDURE get_EmpTrnRecArchive(pempID IN VARCHAR2, pempTrnRecCursor OUT EMPTRNRECCURSOR);

-------------------------------------------------------------------------------

TYPE COURSESRECORD IS RECORD(
fcrskey TRACKING.COURSES.CRS_KEY%TYPE,
fcrsdesc TRACKING.COURSES.CRS_DESCRIPTION%TYPE,
fdepkey COURSES.DEP_KEY%TYPE,
fclass varchar2(20));

TYPE COURSESCURSOR IS REF CURSOR RETURN COURSESRECORD;

PROCEDURE get_Courses(pcoursesCursor OUT COURSESCURSOR);

-------------------------------------------------------------------------------

PROCEDURE insert_EmpTrnRec(pempKey IN VARCHAR2, pcrsKey IN VARCHAR2, pecrLoc IN VARCHAR2, pPLC IN VARCHAR2, pCompDate IN VARCHAR2, 
                           pfilName IN VARCHAR2, pfilSize IN NUMBER, pfilType IN VARCHAR2, pfilPath IN VARCHAR2, pnewFilPath OUT VARCHAR2, pExpires IN VARCHAR2, pPRVKEY IN VARCHAR2, pROSKEY IN VARCHAR2);

PROCEDURE insert_EmpTrnRecExcel(pempKey IN VARCHAR2, pcrsCode IN VARCHAR2, pecrLoc IN VARCHAR2,  pCompDate IN VARCHAR2,
                            pExpires IN VARCHAR2, pPRVKEY IN VARCHAR2);

-------------------------------------------------------------------------------

PROCEDURE update_EmpTrnRec(pecrKey IN VARCHAR2, pcrsKey IN VARCHAR2, pecrLoc IN VARCHAR2, pPLC IN VARCHAR2, pCompDate IN VARCHAR2, pExpDate IN VARCHAR2, pprvkey IN VARCHAR2,
                             pfilKey IN VARCHAR2, pfilName IN VARCHAR2, pfilSize IN NUMBER, pfilType IN VARCHAR2, pfilPath IN VARCHAR2, pnewFilPath OUT VARCHAR2);

-------------------------------------------------------------------------------
PROCEDURE update_EmpID(poldEmpID IN VARCHAR2, pnewEmpID IN VARCHAR2);

PROCEDURE delete_EmpTrnRec(pecrKey IN VARCHAR2, pusrKey IN VARCHAR2);

-------------------------------------------------------------------------------

TYPE EMPTRNCERTLICRECORD IS RECORD(
fecrkey TRACKING.V_EMP_CERT_LICENSE.ECL_KEY%TYPE,
fempkey TRACKING.V_EMP_CERT_LICENSE.EMP_KEY%TYPE,
fclckey TRACKING.V_EMP_CERT_LICENSE.CLC_KEY%TYPE,
fclcdesc TRACKING.V_EMP_CERT_LICENSE.CLC_DESC%TYPE,
fclccomp TRACKING.V_EMP_CERT_LICENSE.CLC_COMPDATE%TYPE,
fclcexp TRACKING.V_EMP_CERT_LICENSE.CLC_EXPDATE%TYPE,
fplc TRACKING.V_EMP_CERT_LICENSE.PLC_CODE%TYPE,
fdep TRACKING.V_EMP_CERT_LICENSE.DEP_DESCRIPTION%TYPE,
fanxno TRACKING.V_EMP_CERT_LICENSE.ANX_KEY%TYPE,
ffilobj TRACKING.V_EMP_CERT_LICENSE.FIL_KEY%TYPE,
fclccode TRACKING.V_EMP_CERT_LICENSE.CLC_CODE%TYPE,
fclcfreq TRACKING.V_EMP_CERT_LICENSE.CLC_FREQ_VALUE%TYPE);

TYPE EMPTRNCERTLICCURSOR IS REF CURSOR RETURN EMPTRNCERTLICRECORD;

PROCEDURE get_EmpTrnCertLic(pempID IN VARCHAR2, pempTrnCertLicCursor OUT EMPTRNCERTLICCURSOR);

PROCEDURE delete_EmpTrnCertLic(peclKey IN VARCHAR2, pusrKey IN VARCHAR2);

-------------------------------------------------------------------------------

TYPE CERTLICRECORD IS RECORD(
fclckey TRACKING.CERT_LICENSE.CLC_KEY%TYPE,
fclcdesc TRACKING.CERT_LICENSE.CLC_DESCRIPTION%TYPE,
fclccode TRACKING.CERT_LICENSE.CLC_CODE%TYPE,
fdepkey CERT_LICENSE.DEP_KEY%TYPE);

TYPE CERTLICCURSOR IS REF CURSOR RETURN CERTLICRECORD;

PROCEDURE get_CertLic(pcertLicCursor OUT CERTLICCURSOR);

-------------------------------------------------------------------------------

TYPE EMPREQCOURSESCURSOR IS REF CURSOR;

PROCEDURE get_EmpReqCourses(pEMPID IN VARCHAR2, pempReqCoursesCursor OUT EMPREQCOURSESCURSOR);
----------------------------------------------------------------------
PROCEDURE INSERT_EXEMPTION(pEMPID in VARCHAR2, pREQKEY in varchar2);
PROCEDURE DELETE_EXEMPTION(PEMPID IN VARCHAR2, PREQKEY IN VARCHAR2);
---------------------------------------------------------------
PROCEDURE DELETE_ADDITION(PEMPID IN VARCHAR2, PREQKEY IN VARCHAR2);
PROCEDURE INSERT_ADDITION(pEMPID in VARCHAR2, pREQKEY in varchar2);
--------------------------------------------------------------------------------------------------
/*
TYPE EMPREQCERTSRECORD IS RECORD(
fpclkey TRACKING.V_PLC_CERT.PCL_KEY%TYPE,
fclckey TRACKING.V_PLC_CERT.CLC_KEY%TYPE,
fclccode TRACKING.V_PLC_CERT.CLC_CODE%TYPE,
fclcdesc TRACKING.V_PLC_CERT.CLC_DESCRIPTION%TYPE,
fclccat TRACKING.V_PLC_CERT.CLC_CATEGORY%TYPE,
fclcfeq TRACKING.V_PLC_CERT.CLC_FREQUENCY%TYPE,
fprvtype TRACKING.V_PLC_CERT.PRV_TYPE%TYPE,
fprvkey TRACKING.V_PLC_CERT.PRV_KEY%TYPE,
fprvdesc TRACKING.V_PLC_CERT.PRV_DESCRIPTION%TYPE,
fplckey TRACKING.V_PLC_CERT.PLC_KEY%TYPE,
fexempt varchar2(20),
fadd varchar2(20),
fanxno TRACKING.V_PLC_CERT.ANX_NO%TYPE,
fdepdesc TRACKING.V_PLC_CERT.DEP_DESCRIPTION%TYPE,
fclcclass TRACKING.V_PLC_CERT.CLC_CLASSIFICATION%TYPE);*/

TYPE EMPREQCERTSCURSOR IS REF CURSOR; --RETURN EMPREQCERTSRECORD;

PROCEDURE get_EmpReqCerts(pEMPID IN VARCHAR2, pempReqCertsCursor OUT EMPREQCERTSCURSOR); 

-------------------------------------------------------------------------------

TYPE ANNEXESRECORD IS RECORD(
fanxkey TRACKING.V_EMP_ANX_PLC.ANX_KEY%TYPE,
fanxno TRACKING.V_EMP_ANX_PLC.ANX_NO%TYPE,
fempkey TRACKING.V_EMP_ANX_PLC.EMP_KEY%TYPE);

TYPE ANNEXESCURSOR IS REF CURSOR RETURN ANNEXESRECORD;

PROCEDURE get_Annexes(pannexesCursor OUT ANNEXESCURSOR);

-------------------------------------------------------------------------------

TYPE PLCSRECORD IS RECORD(
fplckey        TRACKING.V_PLC.PLC_KEY%TYPE,
fplccode    TRACKING.V_PLC.PLC_CODE%TYPE,
fplcdesc    TRACKING.V_PLC.PLC_DESCRIPTION%TYPE,
fdepkey        TRACKING.V_PLC.DEP_KEY%TYPE
);

TYPE PLCSCURSOR IS REF CURSOR RETURN PLCSRECORD;

PROCEDURE get_PLCs(pPLCsCursor OUT PLCSCURSOR);

-------------------------------------------------------------------------------

TYPE FILESRECORD IS RECORD(
ffilkey TRACKING.FILES.FIL_KEY%TYPE,
ffilname TRACKING.FILES.FIL_NAME%TYPE,
ffiltype TRACKING.FILES.FIL_TYPE%TYPE,
ffilsize TRACKING.FILES.FIL_SIZE%TYPE,
ficnkey TRACKING.FILES.ICN_KEY%TYPE,
ffilpath TRACKING.FILES.FIL_PATH%TYPE,
ffilobj TRACKING.FILES.OBJ_KEY%TYPE);

TYPE FILESCURSOR IS REF CURSOR RETURN FILESRECORD;

PROCEDURE get_Files(pfilesCursor OUT FILESCURSOR);

-------------------------------------------------------------------------------
PROCEDURE get_empl_data;
-------------------------------------------------------------------------------
TYPE EMPLOYEERECORD IS RECORD(
fusrkey TRACKING.v_personnel.usr_key%type,
fanx TRACKING.v_personnel.anx_no%type,
fempl TRACKING.v_personnel.empl_id%type,
fname TRACKING.v_personnel.usr_full_name%type,
fplccd TRACKING.v_personnel.plc_code%type,
forg TRACKING.v_personnel.org_name%type,
fspvr TRACKING.v_personnel.spvsr_name%type,
fclass TRACKING.v_personnel.empl_class%type,
fstat TRACKING.v_personnel.usr_status%type,
fdepkey TRACKING.v_personnel.dep_key%type,
femail TRACKING.v_personnel.email_id%type,
fplckey TRACKING.v_personnel.plc_key%type,
fanxkey TRACKING.v_personnel.anx_key%type,
fename varchar2(100)

);

TYPE EMPCURSOR IS REF CURSOR RETURN EMPLOYEERECORD;
-----------------------------------------------------
PROCEDURE GET_EMPLOYEES_ROSTER (pempListCursor OUT EMPLISTCURSOR, PUSRKEY IN VARCHAR2, PCSCKEY IN VARCHAR2);

TYPE TRNPROVIDERCURSOR IS REF CURSOR;
PROCEDURE GET_EMP_TRAINING_PROVIDERS(PTRNPROVIDERCURSOR OUT TRNPROVIDERCURSOR, PEMPKEY IN VARCHAR2);

TYPE NOTIFICATIONSCURSOR IS REF CURSOR;
PROCEDURE GET_EMP_NOTIFICATIONS(PNOTIFICATIONSCURSOR OUT NOTIFICATIONSCURSOR, PEMPKEY IN VARCHAR2);
PROCEDURE INSERT_EMP_NOTIFICATION(PTRNKEY IN VARCHAR2, PEMPKEY IN VARCHAR2);
PROCEDURE DELETE_EMP_NOTIFICATION(PENOKEY IN VARCHAR2);

TYPE EMPREQCURSOR IS REF CURSOR;
PROCEDURE get_Emp_Requirements(pempreqCursor OUT EMPREQCURSOR, PEMPKEY IN VARCHAR2);
PROCEDURE get_EmpGroup_Requirements(pempreqCursor OUT EMPREQCURSOR, PEMPKEY IN VARCHAR2);

TYPE EmployeesCursor IS REF CURSOR;
PROCEDURE get_Employees_Filters(departmentKeys IN VARCHAR2, cvEmployeeFilters OUT EmployeesCursor);
PROCEDURE get_Employees(cvEmployees OUT EmployeesCursor, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER,
    annexes IN VARCHAR2, departments IN VARCHAR2, plcs IN VARCHAR2, supervisors IN VARCHAR2, classes IN VARCHAR2, status IN VARCHAR2, totalRecord OUT NUMBER);
PROCEDURE get_Employee_By_Id(cvEmployees OUT EmployeesCursor, employeeId IN varchar2);

TYPE EMPLOYEECURRENTRECORD IS REF CURSOR;
PROCEDURE GET_EMPLOYEE_CURRENT_RECORD(cvEMPLOYEECURRENTRECORD OUT EMPLOYEECURRENTRECORD, employeeid IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2,
pageIndex IN NUMBER, pageSize IN NUMBER,
courseCodes IN VARCHAR2, courseNames IN VARCHAR2,classificationIds IN VARCHAR2,providerIds IN VARCHAR2,annexes IN VARCHAR2, departments IN VARCHAR2, plcs IN VARCHAR2,
completionStartDate IN TIMESTAMP,completionEndDate IN TIMESTAMP,expirationStartDate IN TIMESTAMP,expirationEndDate IN TIMESTAMP, frequencyIds IN VARCHAR2,requiredtrainings IN VARCHAR2,
totalRecord OUT NUMBER);

TYPE EMPLOYEECURRENTRECORDFILTER IS REF CURSOR;
PROCEDURE GET_EMPLOYEE_CURRENT_RECORD_FILTER(employeeid IN VARCHAR2, cvEmployeeRecordFilters OUT EMPLOYEECURRENTRECORDFILTER);

TYPE EMPLOYEEARCHIVEDRECORD IS REF CURSOR;
PROCEDURE GET_EMPLOYEE_ARCHIVED_RECORD_FILTER(employeeid IN VARCHAR2, cvEMPLOYEEARCHIVEDRECORD OUT EMPLOYEEARCHIVEDRECORD);
PROCEDURE GET_EMPLOYEE_ARCHIVED_RECORD(cvEMPLOYEEARCHIVEDRECORD OUT EMPLOYEEARCHIVEDRECORD, employeeid IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2,
pageIndex IN NUMBER, pageSize IN NUMBER,
courseCodes IN VARCHAR2, courseNames IN VARCHAR2,classificationIds IN VARCHAR2,providerIds IN VARCHAR2,annexes IN VARCHAR2, departments IN VARCHAR2, plcs IN VARCHAR2,
completionStartDate IN TIMESTAMP,completionEndDate IN TIMESTAMP,expirationStartDate IN TIMESTAMP,expirationEndDate IN TIMESTAMP, frequencyIds IN VARCHAR2,requiredtrainings IN VARCHAR2,
totalRecord OUT NUMBER);
PROCEDURE DELETE_EMP_CURRENT_ARCHIVED_RECORD(recKey IN VARCHAR2, userId IN VARCHAR2);

TYPE EMPLOYEECURRENTARCHIVEDRECORD IS REF CURSOR;
PROCEDURE GET_EMPLOYEE_CURRENT_RECORD_BYID(cvEMPLOYEECURRENTARCHIVEDRECORD OUT EMPLOYEECURRENTARCHIVEDRECORD, recKey IN varchar2);
PROCEDURE GET_EMPLOYEE_ARCHIVED_RECORD_BYID(cvEMPLOYEECURRENTARCHIVEDRECORD OUT EMPLOYEECURRENTARCHIVEDRECORD, recKey IN varchar2);

PROCEDURE get_Employee_Training_Schedule(cvEmployees OUT EmployeesCursor, employeeId IN varchar2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER, totalRecord OUT NUMBER);

END Employee_Utilities;