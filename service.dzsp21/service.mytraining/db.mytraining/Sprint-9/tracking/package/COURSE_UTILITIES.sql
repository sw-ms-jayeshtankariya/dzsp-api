create or replace PACKAGE                   Course_Utilities AS
/******************************************************************************
   NAME:       COURSE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        12/2/2008             1. Created this package.
******************************************************************************/


/*** COURSES LIST START ******************************************************/
TYPE CoursesRecord IS RECORD(
fcrsKey     TRACKING.V_COURSES.CRS_KEY%TYPE,
fcrsCode TRACKING.V_COURSES.CRS_CODE%TYPE,
fcrsDesc TRACKING.V_COURSES.CRS_DESCRIPTION%TYPE,
fcrs     VARCHAR2(250),
fcrsDetl TRACKING.V_COURSES.CRS_DETAILS%TYPE,
fanxKey    TRACKING.V_COURSES.ANX_KEY%TYPE,
fanxNo     TRACKING.V_COURSES.ANX_NO%TYPE,
fdepKey  TRACKING.V_COURSES.DEP_KEY%TYPE,
fdepDesc TRACKING.V_COURSES.DEP_DESCRIPTION%TYPE,
fanxDep  VARCHAR2(200),
fprvKey     TRACKING.V_COURSES.PRV_KEY%TYPE,
fprvDesc TRACKING.V_COURSES.PRV_DESCRIPTION%TYPE,
fvalFreq TRACKING.V_COURSES.VLL_KEY_FREQ%TYPE,
fvalueFreq TRACKING.V_COURSES.VLL_VALUE_FREQ%TYPE,
fcrsFreq TRACKING.V_COURSES.CRS_FREQUENCY%TYPE,
fvalClassKey TRACKING.V_COURSES.VLL_KEY_CLASSIFICATION%TYPE,
fcrsClassification TRACKING.V_COURSES.CRS_CLASSIFICATION%TYPE,
fcrsArch TRACKING.V_COURSES.CRS_ARCHIVE%TYPE,
fcrsAtt     TRACKING.V_COURSES.CRS_ATTACHMENTS%TYPE,
fprvInt     TRACKING.V_COURSES.PRV_TYPE%TYPE,
ffilKey  TRACKING.V_COURSES.FIL_KEY%TYPE,
fcontact TRACKING.V_COURSES.PRV_CONTACT%TYPE,
fphone TRACKING.V_COURSES.PRV_PHONE%TYPE,
femail TRACKING.V_COURSES.PRV_EMAIL%TYPE,
floc TRACKING.V_COURSES.PRV_LOCATION%TYPE,
faddr1 TRACKING.V_COURSES.PRV_ADDR1%TYPE,
faddr2 TRACKING.V_COURSES.PRV_ADDR2%TYPE,
fcity TRACKING.V_COURSES.PRV_CITY%TYPE,
fstate TRACKING.V_COURSES.PRV_STATE%TYPE,
fzip TRACKING.V_COURSES.PRV_ZIP%TYPE,
fparent TRACKING.V_COURSES.CRS_ALTERNATES%TYPE,
fackmaterialid TRACKING.V_COURSES.ACK_MATERIAL_ID%TYPE
);

TYPE CoursesCursor IS REF CURSOR RETURN CoursesRecord;

TYPE CoursesFilterCursor IS REF CURSOR;
PROCEDURE get_Courses_Filters(cvCoursesFilter OUT CoursesFilterCursor);

PROCEDURE get_Courses(cvCourses OUT CoursesCursor);
PROCEDURE get_Courses(cvCourses OUT CoursesCursor, empKey in VARCHAR2);
PROCEDURE get_Courses(cvCourses OUT CoursesCursor, isGetAllBasicCourseDetails IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER, providerIds IN VARCHAR2, frequencyIds IN VARCHAR2, classificationIds IN VARCHAR2, status IN VARCHAR2, totalRecord OUT NUMBER);
PROCEDURE get_Courses_by_id(cvCourses OUT CoursesCursor,crsKey IN VARCHAR2);
PROCEDURE get_Courses_by_id(crsKey IN VARCHAR2, cvCourses OUT CoursesCursor, cvPLCCourses OUT Tracking.PLC_UTILITIES.PLCCoursesCursor, CVRELATEDCRS OUT Tracking.COURSE_UTILITIES.RELATEDCRSCURSOR, cvCoursesProviders OUT Tracking.COURSE_UTILITIES.courseproviderCursor);

--BELOW USED FOR INSERTING NEW COURSE AND RETURNING THE NEW CRS_KEY BACK TO APP
TYPE CrsKeyRecord IS RECORD( fcrsKey COURSES.CRS_KEY%TYPE);
TYPE CrsKeyCursor IS REF CURSOR RETURN CrsKeyRecord;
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
                                crsType IN VARCHAR2,
                                 crsCode in varchar2,
                                crsClassification IN VARCHAR2, ackmatid IN VARCHAR2 );
                                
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
                         crsType IN VARCHAR2, 
                         crsPrefix in varchar2);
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
                         ,crsCode in varchar2,crsClassification IN VARCHAR2, ackmatid IN VARCHAR2);
                         
                         
                         
PROCEDURE delete_Course(crsKey IN VARCHAR2);
                                                     
/*** COURSE DETAILS END *****************************************************/

/*** COURSE SCHEDULE LIST START *********************************************/
TYPE CrsListRecord IS RECORD(
fcscKey         TRACKING.V_SCHEDULES.CSC_KEY%TYPE,
fanxNo         TRACKING.V_SCHEDULES.ANX_NO%TYPE,
fanxKey         TRACKING.V_SCHEDULES.ANX_KEY%TYPE,
fanxDesc     TRACKING.V_SCHEDULES.ANX_DESCRIPTION%TYPE,
fannex         VARCHAR2(150),
fdeptKey     TRACKING.V_SCHEDULES.DEP_KEY%TYPE,
fdept         TRACKING.V_SCHEDULES.DEP_DESCRIPTION%TYPE,
fcrsKey         TRACKING.V_SCHEDULES.CRS_KEY%TYPE,
fcrsCode     TRACKING.V_SCHEDULES.CRS_CODE%TYPE,
fcrsDesc     TRACKING.V_SCHEDULES.CRS_DESCRIPTION%TYPE,
fcrsType     TRACKING.V_SCHEDULES.CRS_TYPE%TYPE,
fcscDate     TRACKING.V_SCHEDULES.CSC_DATE%TYPE,
fcscTime     TRACKING.V_SCHEDULES.CSC_DATE%TYPE,
fcscLoc      TRACKING.V_SCHEDULES.CSC_LOCATION%TYPE,
fcscStat     TRACKING.V_SCHEDULES.CSC_STATUS%TYPE,
fstatus         TRACKING.V_SCHEDULES.STATUS_VLL_VALUE%TYPE,
fcscCap      TRACKING.V_SCHEDULES.CSC_CAPACITY%TYPE,
fseatAvail     TRACKING.V_SCHEDULES.CSC_SEATS_AVAIL%TYPE,
fcsctrainers TRACKING.V_SCHEDULES.CSC_TRAINERS%TYPE,
fprvkey     TRACKING.V_SCHEDULES.PRV_KEY%TYPE,
fprvdesc     TRACKING.V_SCHEDULES.PRV_DESCRIPTION%TYPE,
fprvcode     TRACKING.V_SCHEDULES.PRV_CODE%TYPE,
fcscnotes     TRACKING.V_SCHEDULES.CSC_NOTES%TYPE,
FFILKEY TRACKING.V_SCHEDULES.FIL_KEY%TYPE,
fCRS_ATTACHMENTS TRACKING.V_SCHEDULES.CRS_ATTACHMENTS%TYPE
);

TYPE ListCursor IS REF CURSOR RETURN CrsListRecord;

TYPE ScheduleFilterCursor IS REF CURSOR;
PROCEDURE get_CrsSchedule_Filters(cvScheduleFilter OUT ScheduleFilterCursor);

PROCEDURE get_ListRecord(cvList OUT ListCursor);
PROCEDURE get_CrsSchedule(cvList OUT ListCursor);
PROCEDURE get_CrsSchedule(crsKey IN VARCHAR2, cvList OUT ListCursor);
PROCEDURE get_CrsSchedule(cscKey IN VARCHAR2, cvList OUT ListCursor);
PROCEDURE get_CrsSchedule(cvList OUT ListCursor, crsKey IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER,
    providerIds IN VARCHAR2, courseIds IN VARCHAR2, statusIds IN VARCHAR2, minCapacity IN NUMBER, maxCapacity IN NUMBER, minAvailableSeats IN NUMBER, maxAvailableSeats IN NUMBER,
    startDate IN DATE, endDate IN DATE, scheduledDates IN VARCHAR2, courseCodes IN VARCHAR2, courseNames IN VARCHAR2, notes IN VARCHAR2, location IN VARCHAR2, trainers IN VARCHAR2, providers IN VARCHAR2,
    totalRecord OUT NUMBER);
PROCEDURE GET_IFSCHEDULE_EXIST( IFEXISTS OUT varchar2, OBJKEY IN VARCHAR2);

TYPE crscertsRecord IS RECORD(
fcrsKey     TRACKING.V_COURSES.CRS_KEY%TYPE,
fcrsCode TRACKING.V_COURSES.CRS_CODE%TYPE,
fcrsDesc TRACKING.V_COURSES.CRS_DESCRIPTION%TYPE,
fcrs     VARCHAR2(250),
fanxKey     TRACKING.V_COURSES.ANX_KEY%TYPE,
fanxNo     TRACKING.V_COURSES.ANX_NO%TYPE,
fdepKey  TRACKING.V_COURSES.DEP_KEY%TYPE,
fdepDesc TRACKING.V_COURSES.DEP_DESCRIPTION%TYPE
);

TYPE CrsCertsCursor IS REF CURSOR RETURN CrsCertsRecord;
PROCEDURE GET_SCHEDULE_CRSCERTS(CVCRSCERTS OUT CRSCERTSCURSOR, EMPKEY IN VARCHAR2);
-------------------------------------------------------------------------------------
PROCEDURE delete_CrsSchedule(cscKey IN VARCHAR2);
PROCEDURE update_crsSchedule(cscKey IN VARCHAR2, 
                            cscDate IN DATE, 
                          cscTime IN VARCHAR2, 
                          cscLocation IN VARCHAR2,
                          cscTrainers IN VARCHAR2,
                          cscCapacity IN NUMBER,
                          cscStatus IN VARCHAR2,
                          cscNotes IN VARCHAR2,
                          pprvkey in varchar2);
PROCEDURE insert_crsSchedule(crsKey IN VARCHAR2,
                            cscDate IN DATE, 
                          cscTime IN VARCHAR2, 
                          cscLocation IN VARCHAR2,
                          cscTrainers IN VARCHAR2,
                          cscCapacity IN NUMBER,
                          cscStatus IN VARCHAR2,
                          cscNotes IN VARCHAR2,
                          PPRVKEY IN VARCHAR2);                          
/*** COURSE SCHEDULE LIST END **********************************************/

/* ROSTER RECORD*/
TYPE ROSTERRECORD IS RECORD(
frosKey           TRACKING.V_ROSTER.ROS_KEY%TYPE,
fcscKey           TRACKING.V_ROSTER.CSC_KEY%TYPE,
frosStatus           TRACKING.V_ROSTER.ROS_STATUS%TYPE,
fstatusVal           TRACKING.V_ROSTER.STATUS_VLL_VALUE%TYPE,
fanxKey           TRACKING.V_ROSTER.ANX_KEY%TYPE,
fanxNo               TRACKING.V_ROSTER.ANX_NO%TYPE,
fanxDesc           TRACKING.V_ROSTER.ANX_DESCRIPTION%TYPE,
fdepKey           TRACKING.V_ROSTER.DEP_KEY%TYPE,
fdepDesc           TRACKING.V_ROSTER.DEP_DESCRIPTION%TYPE,
fannex               VARCHAR2(150),
fempId                 TRACKING.V_ROSTER.EMPL_ID%TYPE,
fname               TRACKING.V_ROSTER.LAST_FIRST_NAME%TYPE,
fplcKey              TRACKING.V_ROSTER.PLC_KEY%TYPE,
fplcCode           TRACKING.V_ROSTER.PLC_CODE%TYPE,
fplcDesc          TRACKING.V_ROSTER.PLC_DESCRIPTION%TYPE,
fcontact          TRACKING.V_ROSTER.PRIMARY_PHONE%TYPE,
femail            TRACKING.V_ROSTER.ROS_EMAIL%TYPE,
fcreated            TRACKING.V_ROSTER.ROS_CREATED%TYPE,
fmodified            TRACKING.V_ROSTER.ROS_MODIFIED%TYPE,
fsecondemail         TRACKING.V_ROSTER.ROS_SECOND_EMAIL%TYPE,
fcrskey         TRACKING.V_ROSTER.CRS_KEY%TYPE,
fcrsattachment  TRACKING.V_ROSTER.CRS_ATTACHMENTS%TYPE,
fecrkey         TRACKING.V_ROSTER.ECR_KEY%TYPE,
fcsclocation    TRACKING.V_ROSTER.CSC_LOCATION%TYPE,
fcrsclassification TRACKING.V_ROSTER.CRS_CLASSIFICATION%TYPE,
fcrsexpdate     TRACKING.V_ROSTER.CRS_EXPDATE%TYPE,
ffilekey    TRACKING.V_ROSTER.FIL_KEY%TYPE,
ffilename   TRACKING.V_ROSTER.FIL_NAME%TYPE,
ffilepath   TRACKING.V_ROSTER.FIL_PATH%TYPE,
fnotifyemail TRACKING.V_ROSTER.NOTIFY_EMAIL%TYPE
);

TYPE ROSTERCURSOR IS REF CURSOR RETURN ROSTERRECORD;

PROCEDURE GET_ROSTERRECORD(cvRoster OUT ROSTERCURSOR);
PROCEDURE GET_ROSTERRECORD(cscKey IN VARCHAR2, cvRoster OUT ROSTERCURSOR);
PROCEDURE GET_ROSTERRECORD(cscKey IN VARCHAR2, rosEmail IN VARCHAR2, cvRoster OUT ROSTERCURSOR);
PROCEDURE GET_ROSTERRECORD(cvRoster OUT ROSTERCURSOR, emplID IN VARCHAR2);
PROCEDURE GET_ROSTERRECORD(cvRoster OUT ROSTERCURSOR, RosKey IN VARCHAR2);
PROCEDURE insert_crsRoster(emplID  IN VARCHAR2, rosStatus IN VARCHAR2, cscKey IN VARCHAR2, rosName IN VARCHAR2, rosEmail IN VARCHAR2,rosPhone IN VARCHAR2, insertBy IN VARCHAR2);
PROCEDURE update_crsRoster(rosKey IN VARCHAR2, rosStatus IN VARCHAR2,  rosEmail IN VARCHAR2,  rosName IN VARCHAR2,  rosPhone IN VARCHAR2);
PROCEDURE delete_crsRoster(rosKey IN VARCHAR2, cscKey IN VARCHAR2);
PROCEDURE update_crsRosterStatus(rosKey IN VARCHAR2, rosStatus IN VARCHAR2);
PROCEDURE update_crsRosterNotifyEmail(rosKey IN VARCHAR2, rosNotifyEmail IN VARCHAR2);
/* END ROSTER RECORD*/



TYPE RELATEDCRSRECORD IS RECORD(
PKEY TRACKING.V_COURSES.crs_key%TYPE, 
PCODE TRACKING.V_COURSES.crs_code%TYPE, 
PDESC TRACKING.V_COURSES.crs_description%TYPE, 
PANX TRACKING.V_COURSES.anx_no%TYPE, 
PPRV TRACKING.V_COURSES.prv_description%TYPE, 
PFREQ TRACKING.V_COURSES.crs_frequency%TYPE
);

TYPE RELATEDCRSCURSOR IS REF CURSOR RETURN RELATEDCRSRECORD;


PROCEDURE GET_RELATED_COURSES(CRSKEY IN VARCHAR2, CVRELATEDCRS OUT RELATEDCRSCURSOR);
PROCEDURE UPDATE_RELATED_CRS(CRSKEY IN VARCHAR2, CRSRELATED IN VARCHAR2);
-------------------------------------------------------------------------------------------------
PROCEDURE DELETE_RELATED_CRS(CRSKEY in varchar2,CRSRELATED IN VARCHAR2);
PROCEDURE DELETE_RELATED_CRS(CRSKEY in varchar2);
----------------------------------------------------------------------------------------------------
TYPE CRSTRAINRECORD IS RECORD(
PKEY TRACKING.V_EMP_COURSE_RECORD.ECR_KEY%TYPE, 
PEMPKEY TRACKING.V_EMP_COURSE_RECORD.EMP_KEY%TYPE, 
PNAME TRACKING.V_EMP_COURSE_RECORD.USR_FULLNAME%TYPE, 
PCRS TRACKING.V_EMP_COURSE_RECORD.CRS_KEY%TYPE, 
PCOMP TRACKING.V_EMP_COURSE_RECORD.CRS_COMPDATE%TYPE, 
PEXP TRACKING.V_EMP_COURSE_RECORD.CRS_EXPDATE%TYPE,
PDEP TRACKING.V_EMP_COURSE_RECORD.DEP_KEY%TYPE, 
PDESC TRACKING.V_EMP_COURSE_RECORD.DEP_DESCRIPTION%TYPE,
PLOC TRACKING.V_EMP_COURSE_RECORD.CRS_LOCATION%TYPE,
PANX TRACKING.V_EMP_COURSE_RECORD.ANX_NO%TYPE,    
PFIL TRACKING.V_EMP_COURSE_RECORD.FIL_KEY%TYPE,
PPRV TRACKING.V_EMP_COURSE_RECORD.PRV_KEY%TYPE,
PPRVCODE TRACKING.V_EMP_COURSE_RECORD.PRV_CODE%TYPE
);

TYPE CRSTRAINCURSOR IS REF CURSOR RETURN CRSTRAINRECORD;

PROCEDURE GET_COURSETRAINREC(PCRSKEY IN VARCHAR2, PCRSTRAINCURSOR OUT CRSTRAINCURSOR);

PROCEDURE UPLOAD_ROSTER_FILE ( pCSCKEY IN VARCHAR2,pfilName IN VARCHAR2, pfilSize IN NUMBER, pfilType IN VARCHAR2, pfilPath IN VARCHAR2, pnewFilPath OUT VARCHAR2);
TYPE PTRAINMATERIALCURSOR IS REF CURSOR;
PROCEDURE GET_TRAINMATERIAL(PCRSKEY IN VARCHAR2, PTRAINMATERIAL OUT PTRAINMATERIALCURSOR);
PROCEDURE GET_TRAINMATERIAL_BY_ID(MATKEY IN VARCHAR2, PTRAINMATERIAL OUT PTRAINMATERIALCURSOR);
PROCEDURE INSERT_TRAINMATERIAL(POBJKEY IN VARCHAR2,pMATName IN VARCHAR2, pMATSize IN NUMBER, pMATType IN VARCHAR2, pMATPath IN VARCHAR2, pdesc in varchar2,  purl in varchar2, pmatPlc in varchar2, PTRAINMATERIAL OUT PTRAINMATERIALCURSOR);
 
 
 -------------------------------COURSE_PROVIDER PROCEDURE STRAT------------------------------------------------
 
TYPE CoursesProvidersRecord IS RECORD(
crpKey   COURSES_PROVIDERS.CRP_KEY%TYPE,
prvKey   COURSES_PROVIDERS.PRV_KEY%TYPE,
crsKey   COURSES_PROVIDERS.CRS_KEY%TYPE,
crpCreated   COURSES_PROVIDERS.CRP_CREATED%TYPE,
crpCreatedBy   COURSES_PROVIDERS.CRP_CREATEDBY%TYPE,
crpModified   COURSES_PROVIDERS.CRP_MODIFIED%TYPE,
crpModifiedBy   COURSES_PROVIDERS.CRP_MODIFIEDBY%TYPE,
crpNotes   COURSES_PROVIDERS.CRP_NOTES%TYPE,
crpIsPrimaryProvider   COURSES_PROVIDERS.CRP_ISPRIMARYPROVIDER%TYPE,
providername PROVIDERS.PRV_DESCRIPTION%TYPE,
coursename COURSES.CRS_DESCRIPTION%TYPE,
providercode PROVIDERS.PRV_CODE%TYPE
);

TYPE courseproviderCursor IS REF CURSOR RETURN CoursesProvidersRecord;

PROCEDURE get_CourseProviders(crsKey IN VARCHAR2,cvCoursesProviders OUT courseproviderCursor);
PROCEDURE insert_ProviderToCourse(prvKey IN VARCHAR2, crsKey IN VARCHAR2,crpIsPrimaryProvider IN CHAR);
PROCEDURE delete_ProviderFromCourse(crpKey IN VARCHAR2);
PROCEDURE delete_ProviderFromCourse(prvKey IN VARCHAR2, crsKey IN VARCHAR2);
 
 --------------------------------COURSE_PROVIDER PROCEDURE END--------------------------------------------
 
END Course_Utilities;