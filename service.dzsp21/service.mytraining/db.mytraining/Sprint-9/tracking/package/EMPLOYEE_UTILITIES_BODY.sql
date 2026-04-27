create or replace PACKAGE BODY          Employee_Utilities AS
/******************************************************************************
   NAME:       EMPLOYEE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        1/7/2009                        1. Created this package body.
   2.0          12/4/2009      DUENAS, LISA       2. UPDATED: GET_EMPL_DATA
   3.0          02/10/2010  DUENAS, LISA     3. UPDATED: INSERT/UPDATE PROCS TO HANDLE DEP KEY
 ******************************************************************************/

PROCEDURE get_EmployeeList(pempListCursor OUT EMPLISTCURSOR)
IS
BEGIN
OPEN pempListCursor FOR

SELECT   ' ' AS USR_KEY,
            ANNEX AS ANX_NO,
            EMPL_ID USR_EMPID,
            UPPER(USR_FULLNAME) AS USR_FULLNAME,
            PLC_CODE,
            PLC_CODEDESC,
            ORG_NAME USR_ORG,
            SPVSR_NAME,
            EMPL_STATUS AS USR_STATUS,
            DEP_KEY,
            EMAIL_ID USR_EMAIL,
            '' USR_PRIMARY_PHONE,
            TRUNC (ORIG_HIRE_DT) USR_ORIGHIRE,
            DEP_DESC,
            LABORCODE PLC_KEY,
            ANX_KEY, 
            ANX_DEP
            FROM     TRACKING.V_ALL_EMPL_DATA P
               WHERE EMPL_STATUS = 'ACT'
            ORDER BY USR_FULLNAME;


END get_EmployeeList;

PROCEDURE get_EmployeeListForRoster(csckey IN VARCHAR2, depkey IN VARCHAR2, anxkey IN VARCHAR2, pempListCursor OUT EMPLISTCURSOR)
IS
BEGIN
OPEN pempListCursor FOR

SELECT   '' AS USR_KEY,
            E.ANNEX AS ANX_NO,
            NVL(EMPL.EMPL_ID, E.EMPL_ID) AS EMPL_ID,
            CASE WHEN EMPL.EMPL_ID IS NOT NULL THEN EMPL.LAST_NAME || ', ' || EMPL.FIRST_NAME ELSE UPPER(USR_FULLNAME) END AS LAST_FIRST_NAME,
            E.PLC_CODE,
            E.PLC_CODEDESC,
            E.ORG_NAME USR_ORG,
            E.SPVSR_NAME,
            E.EMPL_STATUS AS USR_STATUS,
            E.DEP_KEY,
            NVL(EMPL.EMAIL, E.EMAIL_ID) AS ROS_EMAIL,
            NVL(EMPL.PHONE_NUMBER,'') AS PRIMARY_PHONE,
            TRUNC (E.ORIG_HIRE_DT) USR_ORIGHIRE,
            E.DEP_DESC,
            E.LABORCODE PLC_KEY,
            E.ANX_KEY, 
            E.ANX_DEP,
            CASE WHEN NVL(EMPL.SECONDARY_EMAIL_NOTIFY,'N') = 'Y' THEN EMPL.SECONDARY_EMAIL ELSE NULL END AS ROS_SECOND_EMAIL
            FROM TRACKING.V_ALL_EMPL_DATA E
               LEFT JOIN EPORTAL.EMPLOYEES EMPL ON E.EMPL_ID = EMPL.EMPL_ID
               LEFT JOIN CRS_ROSTER R ON R.EMPL_ID = E.EMPL_ID AND R.CSC_KEY = csckey
            WHERE EMPL_STATUS = 'ACT' 
                AND (anxkey IS NULL OR anxkey = '' OR NVL(EMPL.ANNEX_KEY, E.ANX_KEY) IN (select * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(anxkey)))) 
                AND (depkey IS NULL OR depkey = '' OR NVL(EMPL.DEP_KEY, E.DEP_KEY) IN (select * FROM TABLE (Common_Utilities.GET_TABLE_COMMASEPRATEDVALUE(depkey)))) 
            AND R.EMPL_ID IS NULL
            ORDER BY USR_FULLNAME;


END get_EmployeeListForRoster;
-------------------------------------------------------------------------------
-------------------------------------------------------------------------------
PROCEDURE get_EmployeeToRead(PUSRKEY IN VARCHAR2, pempListCursor OUT EMPLISTCURSOR)
IS
GRP VARCHAR2(50);
USR VARCHAR2(50);
USRCT INT;
BEGIN


IF SUBSTR(PUSRKEY,0,3) <> 'USR'
 THEN
 SELECT USR_KEY INTO USR FROM TRACKING.V_PERSONNEL WHERE EMPL_ID=PUSRKEY;
 ELSE
 USR := PUSRKEY;
 END IF;

 SELECT COUNT(*) INTO USRCT  FROM TRACKING_ACCTS.USER_GROUP WHERE USR_KEY =PUSRKEY;

       IF USRCT > 0 THEN
  SELECT GRP_KEY INTO GRP FROM TRACKING_ACCTS.USER_GROUP WHERE USR_KEY =PUSRKEY;
  ELSE GRP := NULL;
  END IF;

  IF GRP IS NOT NULL THEN
      OPEN pempListCursor FOR  
        SELECT USR_KEY, 
                    ANX_NO, 
                    EMPL_ID USR_EMPID, 
                    UPPER(USR_FULL_NAME) USR_FULLNAME, 
                    PLC_CODE,
                    (SELECT plc_code||' '||plc_description FROM TRACKING.V_plc WHERE plc_key =p.plc_key) AS plc_codedesc, 
                    ORG_NAME USR_ORG, 
                    SPVSR_NAME, 
                    EMPL_CLASS USR_CLASS, 
                    USR_STATUS, 
                    DEP_KEY, 
                    EMAIL_ID USR_EMAIL,
                    PRIMARY_PHONE USR_PRIMARY_PHONE, 
                    NULL USR_LABDESC, 
                    TRUNC(ORIG_HIRE_DT) USR_ORIGHIRE, 
                    TRUNC(ADJ_HIRE_DT) USR_ADJHIRE, 
                    (SELECT DEP_DESCRIPTION FROM   DZSP.DEPARTMENTS D WHERE D.DEP_KEY=p.DEP_KEY) DEP_DESC,  
                    PLC_KEY,
                    (SELECT JOB_DESCRIPTION FROM TRACKING.V_PLC WHERE PLC_KEY = p.PLC_KEY) JOB_DESCRIPTION,
                    ANX_KEY,
                    (SELECT ANX_NO||' / '||DEP_DESCRIPTION   FROM   DZSP.V_ANNEX_DEPT D WHERE D.DEP_KEY=p.DEP_KEY) ANX_DEP                    
        FROM TRACKING.V_PERSONNEL p
        WHERE UPPER(USR_STATUS) = 'ACTIVE'
        AND (DEP_KEY IN (SELECT DISTINCT DEP_KEY FROM TRACKING_ACCTS.V_GROUP_RIGHTS WHERE GRP_KEY =GRP AND RIGHTS IN ('READ','WRITE','ADMIN','PROVIDE')) OR USR_KEY = PUSRKEY)
        ORDER BY USR_FULL_NAME;
  ELSE
   OPEN pempListCursor FOR  
      SELECT USR_KEY, 
                ANX_NO, 
                EMPL_ID USR_EMPID, 
                UPPER(USR_FULL_NAME) USR_FULLNAME, 
                PLC_CODE,
                (SELECT plc_code||' '||plc_description FROM TRACKING.V_PLC WHERE plc_key = p.plc_key) AS plc_codedesc, 
                ORG_NAME USR_ORG, 
                SPVSR_NAME, 
                EMPL_CLASS USR_CLASS, 
                USR_STATUS, 
                DEP_KEY, 
                EMAIL_ID USR_EMAIL,
                PRIMARY_PHONE USR_PRIMARY_PHONE, 
                NULL USR_LABDESC, 
                TRUNC(ORIG_HIRE_DT) USR_ORIGHIRE, 
                TRUNC(ADJ_HIRE_DT) USR_ADJHIRE, 
                (SELECT DEP_DESCRIPTION FROM   DZSP.DEPARTMENTS D WHERE D.DEP_KEY=p.DEP_KEY) DEP_DESC,  
                PLC_KEY,
                (SELECT JOB_DESCRIPTION FROM TRACKING.PLC WHERE PLC_KEY = p.PLC_KEY) JOB_DESCRIPTION, 
                ANX_KEY,
                (SELECT ANX_NO||' / '||DEP_DESCRIPTION   FROM   DZSP.V_ANNEX_DEPT D WHERE D.DEP_KEY=p.DEP_KEY) ANX_DEP             
        FROM TRACKING.V_PERSONNEL p
       WHERE empl_id = pusrKey
       ORDER BY USR_FULL_NAME;
       END IF;

END;

-------------------------------------------------------------------------------
PROCEDURE get_EmployeeToWRITE(PUSRKEY IN VARCHAR2, pempListCursor OUT EMPLISTCURSOR)
IS
GRP VARCHAR2(50);
USR VARCHAR2(50);
USRCT INT;
EMPGRP VARCHAR2(20);
BEGIN
    IF SUBSTR(PUSRKEY,0,3) <> 'USR' THEN
     SELECT USR_KEY INTO USR FROM TRACKING.V_PERSONNEL WHERE EMPL_ID=PUSRKEY;
    ELSE
     USR := PUSRKEY;
    END IF;

     SELECT GRP_KEY INTO EMPGRP FROM TRACKING_ACCTS.GROUPS WHERE GRP_NAME ='EMPLOYEE';
     SELECT COUNT(*) INTO USRCT  FROM TRACKING_ACCTS.USER_GROUP WHERE USR_KEY =PUSRKEY;

    IF USRCT > 0 THEN
        SELECT GRP_KEY INTO GRP FROM TRACKING_ACCTS.USER_GROUP WHERE USR_KEY =PUSRKEY;
    ELSE GRP := EMPGRP;
    END IF;

    IF GRP IS NOT NULL THEN
        OPEN pempListCursor FOR  
            SELECT USR_KEY, 
                        ANX_NO, 
                        EMPL_ID USR_EMPID, 
                        UPPER(USR_FULL_NAME) USR_FULLNAME, 
                        PLC_CODE,
                        (SELECT plc_code||' '||plc_description FROM TRACKING.V_PLC WHERE plc_key =p.plc_key) AS plc_codedesc, 
                        ORG_NAME USR_ORG, 
                        SPVSR_NAME, 
                        EMPL_CLASS USR_CLASS, 
                        USR_STATUS, 
                        DEP_KEY, 
                        EMAIL_ID USR_EMAIL,
                        PRIMARY_PHONE USR_PRIMARY_PHONE, 
                        NULL USR_LABDESC, 
                        TRUNC(ORIG_HIRE_DT) USR_ORIGHIRE, 
                        TRUNC(ADJ_HIRE_DT) USR_ADJHIRE, 
                        (SELECT DEP_DESCRIPTION FROM   DZSP.DEPARTMENTS D WHERE D.DEP_KEY=p.DEP_KEY) DEP_DESC,  
                        PLC_KEY,
                        (SELECT JOB_DESCRIPTION FROM TRACKING.V_PLC WHERE PLC_KEY = p.PLC_KEY) JOB_DESCRIPTION,
                        ANX_KEY,
                        (SELECT ANX_NO||' / '||DEP_DESCRIPTION   FROM   DZSP.V_ANNEX_DEPT D WHERE D.DEP_KEY=p.DEP_KEY) ANX_DEP   ,               
                         (SELECT RIGHTS FROM TRACKING_ACCTS.V_GROUP_RIGHTS WHERE GRP_KEY =GRP AND DEP_KEY = P.DEP_KEY AND ROWNUM=1) GRPACCESS   
            FROM TRACKING.V_PERSONNEL p
            WHERE UPPER(USR_STATUS) = 'ACTIVE'
            AND DEP_KEY IN (SELECT DISTINCT DEP_KEY FROM TRACKING_ACCTS.V_GROUP_RIGHTS WHERE GRP_KEY =GRP AND RIGHTS IN ('WRITE','PROVIDE','ADMIN'))
            ORDER BY USR_FULL_NAME;
    END IF;

END;
------------------------------------------------------------------------------------------------------
PROCEDURE get_EmpTrnSched(pempID IN VARCHAR2, pempTrnSchedCursor OUT EMPTRNSCHEDCURSOR)
IS
BEGIN
OPEN pempTrnSchedCursor FOR
     SELECT ROS_KEY, 
                EMPL_ID USR_EMPID, 
                CRS_KEY, 
                CRS_DESC, 
                CSC_LOCATION,  
                CSC_DATE, 
                MANDATORY, 
                CSC_KEY
     FROM TRACKING.V_EMP_TRN_ROSTER
     WHERE ROS_STATUS='VLL18' 
     AND empl_id = pempID;
END get_EmpTrnSched;

-------------------------------------------------------------------------------

PROCEDURE get_EmpTrnRec(pempID IN VARCHAR2, pempTrnRecCursor OUT EMPTRNRECCURSOR)
IS
BEGIN
OPEN pempTrnRecCursor FOR
     SELECT ECR_KEY, 
                EMP_KEY USR_EMPID, 
                CRS_KEY, 
                CRS_CODE||'-'||CRS_DESC CRS_DESC,  
                CRS_LOCATION, 
                TRUNC(CRS_COMPDATE) CRS_COMPDATE, 
                case frequency when 'ONCE' then null else crs_expdate end CRS_EXPDATE,
                PLC_CODE, 
                NVL(ANX_NO, ' ') ANX_NO, 
                FIL_KEY,
                DEP_KEY, 
                DEP_DESCRIPTION,
                "CLASS" ,
                PRV_KEY,
                PROVIDER,
                FREQUENCY ,
                                (      select dep_key from TRACKING.COURSEs where crs_key = r.crs_key
      union all
      select dep_key from TRACKING.CERT_LICENSE where clc_key = r.crs_key) CRS_DEPKEY
         FROM TRACKING.V_EMP_TRAINING_RECORDS r
      WHERE  emp_key = pempID;

END get_EmpTrnRec;

PROCEDURE get_EmpTrnRec(pempKey IN VARCHAR2, pcrsKey IN VARCHAR2, pCompDate IN DATE, pempTrnRecCursor OUT EMPTRNRECCURSOR)
IS
BEGIN
OPEN pempTrnRecCursor FOR
     SELECT ECR_KEY, 
                EMP_KEY USR_EMPID, 
                CRS_KEY, 
                CRS_CODE||'-'||CRS_DESC CRS_DESC,  
                CRS_LOCATION, 
                TRUNC(CRS_COMPDATE) CRS_COMPDATE, 
                case frequency when 'ONCE' then null else crs_expdate end CRS_EXPDATE,
                PLC_CODE, 
                NVL(ANX_NO, ' ') ANX_NO, 
                FIL_KEY,
                DEP_KEY, 
                DEP_DESCRIPTION,
                "CLASS" ,
                PRV_KEY,
                PROVIDER,
                FREQUENCY ,
                (select dep_key from TRACKING.COURSEs where crs_key = r.crs_key
                    union all
                select dep_key from TRACKING.CERT_LICENSE where clc_key = r.crs_key) CRS_DEPKEY
         FROM TRACKING.V_EMP_TRAINING_RECORDS r
      WHERE  emp_key = pempKey AND CRS_KEY = pcrsKey; --AND CRS_COMPDATE = pCompDate;

END get_EmpTrnRec;

PROCEDURE get_EmpTrnRec(pempKey IN VARCHAR2, pcrsKey IN VARCHAR2, pCompDate IN DATE, pECRKey IN VARCHAR2, pempTrnRecCursor OUT EMPTRNRECCURSOR)
IS
BEGIN
OPEN pempTrnRecCursor FOR
     SELECT ECR_KEY, 
         EMP_KEY USR_EMPID, 
         CRS_KEY, 
         CRS_CODE||'-'||CRS_DESC CRS_DESC,  
         CRS_LOCATION, 
         TRUNC(CRS_COMPDATE) CRS_COMPDATE, 
         CRS_EXPDATE,
         PLC_CODE, 
         NVL(ANX_NO, ' ') ANX_NO, 
         FIL_KEY,
         DEP_KEY, 
         DEP_DESCRIPTION,
         CRS_CLASS_VALUE AS CLASS,
         PRV_KEY,
         PRV_CODE ||'-'|| PRV_DESCRIPTION AS PROVIDER,
         CRS_FREQUENCY AS FREQUENCY ,
         (select dep_key from TRACKING.COURSEs where crs_key = r.crs_key
            union all
         select dep_key from TRACKING.CERT_LICENSE where clc_key = r.crs_key) CRS_DEPKEY
         FROM (SELECT ECR_KEY, EMP_KEY, CRS_KEY, CRS_CODE, CRS_DESC, CRS_LOCATION, CRS_COMPDATE, CRS_FREQUENCY, CRS_CLASS_VALUE, CRS_EXPDATE, PLC_CODE, ANX_NO, FIL_KEY, DEP_KEY, DEP_DESCRIPTION, PRV_KEY, PRV_CODE, PRV_DESCRIPTION  FROM V_EMP_COURSE_RECORD
               UNION
               SELECT ECL_KEY, EMP_KEY, CLC_KEY, CLC_CODE, CLC_DESC, CLC_LOCATION, CLC_COMPDATE, CLC_FREQUENCY, CLC_CLASS_VALUE, CLC_EXPDATE, PLC_CODE, ANX_NO, FIL_KEY, DEP_KEY, DEP_DESCRIPTION, PRV_KEY, PRV_CODE, PRV_DESCRIPTION  FROM V_EMP_CERT_LICENSE
              ) r
      WHERE (pECRKey IS NULL OR ecr_key = pECRKey) AND emp_key = pempKey AND CRS_KEY = pcrsKey AND TRUNC(CRS_COMPDATE) = TRUNC(pCompDate);

END get_EmpTrnRec;
-------------------------------------------------------------------------------

PROCEDURE get_EmpTrnRecArchive(pempID IN VARCHAR2, pempTrnRecCursor OUT EMPTRNRECCURSOR)
IS
BEGIN
OPEN pempTrnRecCursor FOR
         SELECT ECR_KEY, 
                EMP_KEY USR_EMPID, 
                CRS_KEY, 
                CRS_CODE||'-'||CRS_DESC CRS_DESC,  
                CRS_LOCATION, 
                TRUNC(CRS_COMPDATE) CRS_COMPDATE, 
                case frequency when 'ONCE' then null else crs_expdate end CRS_EXPDATE,
                PLC_CODE, 
                NVL(ANX_NO, ' ') ANX_NO, 
                FIL_KEY,
                DEP_KEY, 
                DEP_DESCRIPTION,
                "CLASS" ,
                PRV_KEY,
                PROVIDER,
                FREQUENCY ,
                        (      select dep_key from TRACKING.COURSEs where crs_key = r.crs_key
      union all
      select dep_key from TRACKING.CERT_LICENSE where clc_key = r.crs_key) CRS_DEPKEY
         FROM TRACKING.V_EMP_TRAINING_RECORDS_ARC r
      WHERE  emp_key = pempID;

END get_EmpTrnRecArchive;

-------------------------------------------------------------------------------


PROCEDURE get_Courses(pcoursesCursor OUT COURSESCURSOR)
IS
BEGIN
OPEN pcoursesCursor FOR
     SELECT r.crs_key, r.crs_code||'-'||r.crs_description crs_description, r.dep_key, 'Course' "CLASS" 
       FROM TRACKING.COURSES  R    
      WHERE crs_archive ='N'
     UNION ALL
     SELECT c.CLC_KEY, c.CLC_CODE||'-'||CLC_DESCRIPTION, c.DEP_KEY,
               (SELECT VLL_VALUE  FROM TRACKING.VALUELIST   WHERE VLL_KEY = C.CLC_CLASSIFICATION)  "CLASS"
     FROM TRACKING.CERT_LICENSE C
     WHERE CLC_ARCHIVE ='N'   
     ORDER BY crs_description;

END get_Courses;

-------------------------------------------------------------------------------
PROCEDURE insert_EmpTrnRec(pempKey IN VARCHAR2, pcrsKey IN VARCHAR2, pecrLoc IN VARCHAR2, pPLC IN VARCHAR2, pCompDate IN VARCHAR2,
                             pfilName IN VARCHAR2, pfilSize IN NUMBER, pfilType IN VARCHAR2, pfilPath IN VARCHAR2, pnewFilPath OUT VARCHAR2, pExpires IN VARCHAR2, pPRVKEY IN VARCHAR2, pROSKEY IN VARCHAR2)
IS
pObjKey VARCHAR2(50);
pExpDate DATE;
pTempDate VARCHAR2(20);
inPlcKey VARCHAR2(25);
TPLC VARCHAR2(25);
TDEP VARCHAR2(25);
message varchar2(2000);
subject varchar2(300);
crsdesc varchar2(500);
sender varchar2(40);
crlf VARCHAR2( 2 ):= CHR( 13 ) || CHR( 10 ); 
empname varchar2(60); empid varchar2(10); 
RECCT INT;
BEGIN 

    IF pPLC IN( 'COURSES','CERT') AND PEMPKEY <> '-' THEN
        SELECT DISTINCT PLC_KEY INTO TPLC FROM tracking.V_ALL_EMPL_DATA WHERE EMPL_ID = PEMPKEY;
    ELSE 
        TPLC:=PPLC;
    END IF;

    --SELECT APS_VALUE INTO sender FROM DZSP.APPSETTINGS WHERE UPPER(APS_APPLICATION) = 'TRACKING' AND UPPER(APS_NAME) = 'MAILFROMADD'; 

    pTempDate:= PEXPIRES;
    IF PEXPIRES = 'MATERIALS' THEN pTempDate := NULL;
    END IF;

 pExpDate:= null;
 IF SUBSTR(PCRSKEY,0,3) = 'CRS' THEN
     SELECT (SELECT TO_DATE(pCompDate, 'MM/DD/YYYY') + TO_NUMBER(vll_value) FROM tracking.VALUELIST WHERE vll_key = c.crs_frequency and TO_NUMBER(vll_value) > 0) INTO pExpDate 
        FROM TRACKING.COURSES c WHERE crs_key = pcrsKey;

     INSERT INTO TRACKING.EMP_COURSE_RECORD (EMP_KEY, CRS_KEY, CRS_LOCATION, PLC_KEY, CRS_COMPDATE, CRS_EXPDATE,PRV_KEY, ROS_KEY) 
        VALUES (pempKey, pcrsKey, pecrLoc, TPLC , TO_DATE(pCompDate, 'MM/DD/YYYY'),nvl(TO_DATE(pTempDate, 'MM/DD/YYYY'),pExpDate), pPRVKEY, pROSKEY) 
     RETURNING ECR_KEY INTO pObjKey;       

     SELECT CRS_CODE ||' '||CRS_DESCRIPTION INTO CRSDESC FROM TRACKING.COURSES WHERE CRS_KEY = pcrskey;
     select crs_expdate into pexpdate from TRACKING.EMP_COURSE_RECORD where ecr_key = pobjkey;
  ELSE
     SELECT (SELECT TO_DATE(PCOMPDATE, 'MM/DD/YYYY') +  TO_NUMBER(VLL_VALUE) FROM TRACKING.VALUELIST WHERE VLL_KEY = C.CLC_FREQUENCY and TO_NUMBER(vll_value) > 0) INTO pExpDate 
     FROM TRACKING.CERT_LICENSE c WHERE CLC_key = pcrsKey;

     INSERT INTO TRACKING.EMP_CERT_LICENSE (EMP_KEY, CLC_KEY, PLC_KEY, CLC_COMPDATE, CLC_EXPDATE, PRV_KEY) 
     VALUES (pempKey, pcrsKey,TPLC , TO_DATE(pCompDate, 'MM/DD/YYYY'),nvl(TO_DATE(pTempDate, 'MM/DD/YYYY'),pExpDate), pPRVKEY)
     RETURNING ECL_KEY INTO pObjKey; 

     SELECT CLC_CODE ||' '||CLC_DESCRIPTION INTO CRSDESC FROM TRACKING.CERT_LICENSE WHERE CLC_KEY = pcrskey;
     select clc_expdate into pexpdate from TRACKING.EMP_CERT_LICENSE where ecl_key = pobjkey;
  END IF;

IF (pfilName IS NOT NULL) THEN      
     DELETE FROM FILES WHERE OBJ_KEY = pObjKey;
     COMMIT;

     INSERT INTO TRACKING.FILES (FIL_NAME, FIL_TYPE, FIL_SIZE, OBJ_KEY, FIL_PATH)
     VALUES(translate(pfilname, '!,@#$%^&*()', ' '), pfilType, pfilSize, pObjKey, pfilPath)
     RETURNING FIL_PATH INTO pnewFilPath;
END IF;

COMMIT;

     /*SELECT VLL_VALUE INTO SUBJECT FROM TRACKING.VALUELIST WHERE VLL_KEY = 'VLL64';
     SELECT USR_FULL_NAME INTO EMPNAME FROM TRACKING.V_PERSONNEL WHERE EMPL_ID = pempkey; 

     FOR rec IN (
        SELECT P.USR_KEY,P.USR_FULL_NAME, P.EMAIL_ID, P.EMPL_ID,P.PLC_KEY, P.DEP_KEY        
        FROM TRACKING.V_PERSONNEL P 
        WHERE P.USR_STATUS = 'ACTIVE'   
        AND (P.EMPL_ID = pempkey                
                OR P.USR_KEY IN (SELECT USR_KEY 
                                           FROM TRACKING_ACCTS.USER_GROUP 
                                           WHERE GRP_KEY IN (SELECT GRP_KEY FROM TRACKING_ACCTS.V_GROUP_RIGHTS VG 
                                                                          WHERE VG.GRP_NAME LIKE '%REP%' 
                                                                          AND DEP_KEY =  (SELECT DEP_KEY FROM V_PERSONNEL WHERE EMPL_ID = PEMPKEY) 
                                           AND RIGHTS = 'WRITE')
                                           AND USR_KEY IN (SELECT TRU_KEY FROM TRACKING_ACCTS.USERS WHERE TRU_STATUS <> 'INACTIVE')
                                           )        
                   ) 
        AND P.EMAIL_ID IS NOT NULL           
        ) 
       LOOP


         message:= 'This is a confirmation.  A new training record has been added for ' ||crlf ||
                          'Employee: ' ||empname|| crlf ||
                          'Empl ID: ' ||pempkey|| crlf||
                          'Training: ' ||crsdesc||crlf||
                          'Completion: '||pcompdate||crlf||
                          'Expires: '||to_char(pexpdate,'MM/DD/YYYY')||crlf||
                          'You can review it in the Tracking App http://trackingapp.dzsp21.com';

            TRACKING.SENDMAIL_UTILITY.SEND_sEMAIL(rec.email_id, subject,message); --10.7.2020 mcb

       END LOOP;

            IF PCRSKEY ='CRS795' THEN
            -TRACKING.SENDMAIL_UTILITY.SEND_sEMAIL('DZSP21CyberAwareness@dzsp21.com', EMPNAME||' - CYBER AWARENESS CERT' ,message);
            END IF;

        IF SUBSTR(PCRSKEY, 0, 3) = 'CRS' THEN
            INSERT INTO TRACKING.NOTIFICATIONS(obj_key, not_type, not_message, empl_id, not_msg_type)
            VALUES(pcrskey, 'COURSE',message, pempkey, 'EMP RECORD');
        ELSE
            INSERT INTO TRACKING.NOTIFICATIONS(obj_key, not_type, not_message, empl_id, not_msg_type)
            VALUES(pcrskey, 'CERT LICENSE',message, pempkey, 'EMP RECORD');
        END IF;
        commit;  */   

    /*CHECK IF THIS IS NOTIFIED TRAINING*/
    /*SELECT COUNT(*) INTO RECCT FROM TRACKING.EMP_NOTIFICATIONS_OPT
    WHERE EMP_KEY = PEMPKEY AND TRN_KEY = PCRSKEY;

    IF RECCT > 0 THEN
    UPDATE TRACKING.EMP_NOTIFICATIONS_OPT SET ENO_EXPDATE = PEXPDATE
    WHERE EMP_KEY = PEMPKEY AND TRN_KEY = PCRSKEY;
    COMMIT;
    END IF;*/


END insert_EmpTrnRec;-------------------------------------------------------------------------------

PROCEDURE insert_EmpTrnRecExcel(pempKey IN VARCHAR2, pcrsCode IN VARCHAR2, pecrLoc IN VARCHAR2,  pCompDate IN VARCHAR2,
                            pExpires IN VARCHAR2, pPRVKEY IN VARCHAR2)
IS
pObjKey VARCHAR2(50);
pExpDate DATE;
pTempDate VARCHAR2(20);
inPlcKey VARCHAR2(25);
TPLC VARCHAR2(25);
TDEP VARCHAR2(25);
message varchar2(2000);
subject varchar2(300);
crsdesc varchar2(500);
sender varchar2(40);
crlf VARCHAR2( 2 ):= CHR( 13 ) || CHR( 10 ); 
empname varchar2(60); empid varchar2(10); 
RECCT INT;
CrsKey varchar2(50);
provide varchar2(50);
exist int;
CRSEXIST INT;
BEGIN 


    SELECT  LABORCODE INTO TPLC FROM tracking.V_ALL_EMPL_DATA WHERE EMPL_ID = PEMPKEY;

    select COUNT(*) into crsEXist from (
    select crs_key from TRACKING.COURSES where crs_code = pcrsCode
    union all
    select clc_key from TRACKING.CERT_LICENSE where cLC_code = pcrsCode) where rownum = 1;

    IF CRSEXIST > 0 THEN 
    select crs_key into crskey from (
    select crs_key from TRACKING.COURSES where crs_code = pcrsCode
    union all
    select clc_key from TRACKING.CERT_LICENSE where cLC_code = pcrsCode) where rownum = 1;

    EXIST := 0;
    select count(*) into exist from tracking.v_all_emp_training_records where crs_code = pcrscode and empl_id = pempkey and completed = pcompdate;
    END IF;

if exist = 0 AND CRSEXIST > 0  then
    select prv_key into provide from TRACKING.PROVIDERS where prv_code = pprvkey;

    --SELECT APS_VALUE INTO sender FROM DZSP.APPSETTINGS WHERE UPPER(APS_APPLICATION) = 'TRACKING' AND UPPER(APS_NAME) = 'MAILFROMADD'; 

    pTempDate:= PEXPIRES;
    IF PEXPIRES = 'MATERIALS' THEN pTempDate := NULL;
    END IF;

     IF SUBSTR(CRSKEY,0,3) = 'CRS' THEN
         SELECT TO_DATE(pCompDate, 'MM/DD/YYYY') + (SELECT TO_NUMBER(vll_value) FROM tracking.VALUELIST WHERE vll_key = c.crs_frequency ) INTO pExpDate 
        FROM TRACKING.COURSES c 
         WHERE crs_key = crsKey;

     INSERT INTO TRACKING.EMP_COURSE_RECORD
     (EMP_KEY, CRS_KEY, CRS_LOCATION, PLC_KEY, CRS_COMPDATE, CRS_EXPDATE,PRV_KEY) 
     VALUES 
     (pempKey, crsKey, pecrLoc, TPLC , TO_DATE(pCompDate, 'MM/DD/YYYY'),nvl(TO_DATE(pTempDate, 'MM/DD/YYYY'),pExpDate), provide) 
     RETURNING ECR_KEY INTO pObjKey;       

      SELECT CRS_CODE ||' '||CRS_DESCRIPTION INTO CRSDESC FROM TRACKING.COURSES WHERE CRS_KEY = crskey;
      select crs_expdate into pexpdate from TRACKING.EMP_COURSE_RECORD where ecr_key = pobjkey;
  ELSE
       SELECT TO_DATE(PCOMPDATE, 'MM/DD/YYYY') + (SELECT TO_NUMBER(VLL_VALUE) FROM TRACKING.VALUELIST WHERE VLL_KEY = C.CLC_FREQUENCY ) INTO pExpDate 
       FROM TRACKING.CERT_LICENSE c 
       WHERE CLC_key = crsKey;

       INSERT INTO TRACKING.EMP_CERT_LICENSE
       (EMP_KEY, CLC_KEY, PLC_KEY, CLC_COMPDATE, CLC_EXPDATE, PRV_KEY) 
       VALUES 
       (pempKey, crsKey,TPLC , TO_DATE(pCompDate, 'MM/DD/YYYY'),nvl(TO_DATE(pTempDate, 'MM/DD/YYYY'),pExpDate), provide)
       RETURNING ECL_KEY INTO pObjKey; 

       SELECT CLC_CODE ||' '||CLC_DESCRIPTION INTO CRSDESC FROM TRACKING.CERT_LICENSE WHERE CLC_KEY = crskey;
      select clc_expdate into pexpdate from TRACKING.EMP_CERT_LICENSE where ecl_key = pobjkey;
    END IF;



     COMMIT;

     /*SELECT VLL_VALUE INTO SUBJECT FROM TRACKING.VALUELIST WHERE VLL_KEY = 'VLL64';
     SELECT USR_FULL_NAME INTO EMPNAME FROM TRACKING.V_PERSONNEL WHERE EMPL_ID = pempkey; 

     FOR rec IN (
        SELECT P.USR_KEY,P.USR_FULL_NAME, P.EMAIL_ID, P.EMPL_ID,P.PLC_KEY, P.DEP_KEY        
        FROM TRACKING.V_PERSONNEL P 
        WHERE P.USR_STATUS = 'ACTIVE'   
        AND (P.EMPL_ID = pempkey              
                OR P.USR_KEY IN (SELECT USR_KEY 
                                           FROM TRACKING_ACCTS.USER_GROUP 
                                           WHERE GRP_KEY IN (SELECT GRP_KEY FROM TRACKING_ACCTS.V_GROUP_RIGHTS VG 
                                                                          WHERE VG.GRP_NAME LIKE '%REP%' 
                                                                          AND DEP_KEY =  (SELECT DEP_KEY FROM V_PERSONNEL WHERE EMPL_ID = PEMPKEY) 
                                           AND RIGHTS = 'WRITE')
                                           AND USR_KEY IN (SELECT TRU_KEY FROM TRACKING_ACCTS.USERS WHERE TRU_STATUS <> 'INACTIVE')
                                           )        
                   ) 
        AND P.EMAIL_ID IS NOT NULL           
        ) 
       LOOP


         message:= 'This is a confirmation.  A new training record has been added for ' ||crlf ||
                          'Employee: ' ||empname|| crlf ||
                          'Empl ID: ' ||pempkey|| crlf||
                          'Training: ' ||crsdesc||crlf||
                          'Completion: '||pcompdate||crlf||
                          'Expires: '||to_char(pexpdate,'MM/DD/YYYY')||crlf||
                          'You can review it in the Tracking App http://trackingapp.dzsp21.com';

            TRACKING.SENDMAIL_UTILITY.SEND_sEMAIL(rec.email_id, subject,message); --10.7.2020 mcb

       END LOOP;

            IF CRSKEY ='CRS795' THEN
            TRACKING.SENDMAIL_UTILITY.SEND_sEMAIL('DZSP21CyberAwareness@dzsp21.com', EMPNAME||' - CYBER AWARENESS CERT' ,message);
            END IF;

        IF SUBSTR(CRSKEY, 0, 3) = 'CRS' THEN
            INSERT INTO TRACKING.NOTIFICATIONS(obj_key, not_type, not_message, empl_id, not_msg_type)
            VALUES(crskey, 'COURSE',message, pempkey, 'EMP RECORD');
        ELSE
            INSERT INTO TRACKING.NOTIFICATIONS(obj_key, not_type, not_message, empl_id, not_msg_type)
            VALUES(crskey, 'CERT LICENSE',message, pempkey, 'EMP RECORD');
        END IF;
        commit;*/     

    /*CHECK IF THIS IS NOTIFIED TRAINING*/
    /*SELECT COUNT(*) INTO RECCT FROM TRACKING.EMP_NOTIFICATIONS_OPT
    WHERE EMP_KEY = PEMPKEY AND TRN_KEY = CRSKEY;

    IF RECCT > 0 THEN
    UPDATE TRACKING.EMP_NOTIFICATIONS_OPT SET ENO_EXPDATE = PEXPDATE
    WHERE EMP_KEY = PEMPKEY AND TRN_KEY = CRSKEY;
    COMMIT;
    END IF;*/

    end if;  -- if record does not exist
END insert_EmpTrnRecExcel;

PROCEDURE update_EmpTrnRec(pecrKey IN VARCHAR2, pcrsKey IN VARCHAR2, pecrLoc IN VARCHAR2, pPLC IN VARCHAR2, pCompDate IN VARCHAR2, pExpDate IN VARCHAR2, pprvkey IN VARCHAR2,
                             pfilKey IN VARCHAR2, pfilName IN VARCHAR2, pfilSize IN NUMBER, pfilType IN VARCHAR2, pfilPath IN VARCHAR2, pnewFilPath OUT VARCHAR2)
IS
inPlcKey VARCHAR2(25);
TPLC VARCHAR2(25);
TDEP VARCHAR2(25);
pempkey varchar(10);
message varchar2(2000);
subject varchar2(300);
crsdesc varchar2(500);
sender varchar2(40);
crlf VARCHAR2( 2 ):= CHR( 13 ) || CHR( 10 ); 
empname varchar2(60); empid varchar2(10); 
RECCT INT;
BEGIN 

--SELECT aps_value INTO sender FROM dzsp.appsettings WHERE UPPER(aps_application) = 'TRACKING' AND UPPER(aps_name) = 'MAILFROMADD'; 



 IF SUBSTR(PCRSKEY,0,3) = 'CRS' AND SUBSTR(PECRKEY,0,3) ='ECR' THEN
    SELECT EMP_KEY INTO pempkey FROM TRACKING.EMP_COURSE_RECORD WHERE ECR_KEY = pecrkey;
    SELECT PLC_KEY INTO TPLC FROM TRACKING.EMP_COURSE_RECORD WHERE ECR_KEY = PECRKEY;

    UPDATE TRACKING.EMP_COURSE_RECORD 
    SET CRS_KEY = pcrsKey, 
           CRS_LOCATION = pecrLoc, 
           PRV_KEY = nvl(pprvkey,PRV_KEY), PLC_KEY = TPLC, CRS_COMPDATE = TO_DATE(pCompDate, 'MM/DD/YYYY'), CRS_EXPDATE = TO_DATE(pExpDate, 'MM/DD/YYYY'), ECR_MODIFIED = SYSDATE
     WHERE ECR_KEY = pecrKey;
         select crs_code ||' '||crs_description into crsdesc from tracking.courses where crs_key = pcrskey;
  elsIF  SUBSTR(PCRSKEY,0,3) = 'CLC' AND SUBSTR(PECRKEY,0,3) ='ECL' 
  THEN
  select plc_key INTO TPLC from tracking.EMP_CERT_LICENSE WHERE ECl_KEY = PECRKEY;
  select emp_key into pempkey from tracking.emp_CERT_LICENSE where ecl_key = pecrkey;
  UPDATE TRACKING.EMP_CERT_LICENSE SET CLC_KEY = PCRSKEY, PRV_KEY = nvl(PPRVKEY,PRV_KEY), PLC_KEY = TPLC, CLC_COMPDATE = TO_DATE(pCompDate, 'MM/DD/YYYY'), 
  CLC_EXPDATE = TO_DATE(pExpDate, 'MM/DD/YYYY'), ECL_MODIFIED = SYSDATE WHERE ECL_KEY = PECRKEY;
      select CLC_code ||' '||CLC_description into crsdesc from tracking.CERT_LICENSE where CLC_key = pcrskey;
  END IF;

    IF (SUBSTR(PCRSKEY,0,3) = 'CRS' AND SUBSTR(PECRKEY,0,3) ='ECR') OR (SUBSTR(PCRSKEY,0,3) = 'CLC' AND SUBSTR(PECRKEY,0,3) ='ECL') THEN   
     IF (pfilKey IS NOT NULL AND pfilName IS NOT NULL) THEN
         UPDATE tracking.FILES SET FIL_NAME = pfilName, FIL_SIZE = pfilSize, FIL_TYPE = pfilType, FIL_PATH = pfilPath
            WHERE FIL_KEY = pfilKey
        RETURNING FIL_PATH INTO pnewFilPath;
     END IF;

     IF (pfilName IS NOT NULL AND pfilKey IS NULL) THEN
        DELETE FROM FILES WHERE OBJ_KEY = pecrKey;
        COMMIT;

        INSERT INTO tracking.FILES(FIL_NAME, FIL_TYPE, FIL_SIZE, OBJ_KEY, FIL_PATH)
             VALUES(pfilName, pfilType, pfilSize, pecrKey, pfilPath)
          RETURNING FIL_PATH INTO pnewFilPath;
     END IF;

        commit;

       /*SELECT VLL_VALUE INTO SUBJECT FROM TRACKING.VALUELIST WHERE VLL_KEY = 'VLL64';
       SELECT USR_FULL_NAME INTO EMPNAME FROM TRACKING.V_PERSONNEL WHERE EMPL_ID = pempkey;          

       FOR rec IN (
            SELECT P.USR_KEY,P.USR_FULL_NAME, P.EMAIL_ID, P.EMPL_ID,P.PLC_KEY, P.DEP_KEY        
            FROM TRACKING.V_PERSONNEL P
            WHERE P.USR_STATUS = 'ACTIVE'   
            AND (P.EMPL_ID = pempkey 
                    OR P.EMPL_ID IN ( 
                            SELECT TRU_EMPID 
                            FROM TRACKING_ACCTS.V_USR_GROUP_RIGHTS 
                            WHERE GRP_NAME LIKE '%PROVIDER%' --AND RIGHTS 
                            AND DEP_KEY IN (SELECT DEP_KEY 
                                                        FROM TRACKING.COURSES 
                                                        WHERE CRS_KEY = pcrskey 
                                                        AND CRS_TYPE = 'VLL14'  
                                                     UNION ALL 
                                                        SELECT DEP_KEY 
                                                        FROM TRACKING.CERT_LICENSE WHERE CLC_KEY = pcrskey))
                    OR P.USR_KEY IN (SELECT USR_KEY 
                                                FROM TRACKING_ACCTS.USER_GROUP 
                                                WHERE GRP_KEY IN (SELECT GRP_KEY 
                                                                   FROM TRACKING_ACCTS.V_GROUP_RIGHTS VG 
                                                                   WHERE VG.GRP_NAME LIKE '%REP%' 
                                                                   AND DEP_KEY =  (SELECT DEP_KEY FROM tracking.V_PERSONNEL WHERE EMPL_ID = PEMPKEY) 
                                                                   AND RIGHTS = 'WRITE')
                                                 AND USR_KEY IN (SELECT TRU_KEY FROM TRACKING_ACCTS.USERS WHERE TRU_STATUS <> 'INACTIVE')                  

                                    ))
        AND P.EMAIL_ID IS NOT NULL          
        ) 
        LOOP


         message:= 'This is a confirmation.  Training record has been updated for ' ||crlf ||
                          'Employee: ' ||empname|| crlf ||
                          'Empl ID: ' ||pempkey|| crlf||
                          'Training: ' ||crsdesc||crlf||
                          'Completion: '||pcompdate||crlf||
                           'Expires: '||pexpdate||crlf||
                          'You can review it in the Tracking App http://trackingapp.dzsp21.com';

         TRACKING.SENDMAIL_UTILITY.SEND_SEMAIL(rec.email_id, subject,message);

        END LOOP;

        IF SUBSTR(PCRSKEY, 0, 3) = 'CRS' THEN
            INSERT INTO TRACKING.NOTIFICATIONS
                (OBJ_KEY, NOT_TYPE, NOT_MESSAGE, EMPL_ID, NOT_MSG_TYPE)
            VALUES
                (pcrskey, 'COURSE',message, pempkey, 'EMP RECORD');
        ELSE
            INSERT INTO TRACKING.NOTIFICATIONS
                (obj_key, not_type, not_message, empl_id, not_msg_type)
            VALUES(pcrskey, 'CERT LICENSE',message, pempkey, 'EMP RECORD');
        END IF;


        COMMIT;

    IF RECCT > 0 THEN
        UPDATE TRACKING.EMP_NOTIFICATIONS_OPT 
        SET ENO_EXPDATE = PEXPDATE
        WHERE EMP_KEY = PEMPKEY AND TRN_KEY = PCRSKEY;

        COMMIT;
    END IF;*/


     END IF;
END update_EmpTrnRec;

-------------------------------------------------------------------------------
PROCEDURE update_EmpID(poldEmpID IN VARCHAR2, pnewEmpID IN VARCHAR2)
IS
pCount INT;
BEGIN

SELECT COUNT(1) INTO pCount FROM TRACKING.EMP_ADDL_REQUIREMENTS WHERE EMPL_ID = poldEmpID;
 IF pCount > 0 THEN
 INSERT INTO TRACKING.EMPID_UPD_LOG (OLD_EMPID, NEW_EMPID, TABLE_NAME, MEMO, OBJ_KEY, EID_CREATEDBY, EID_CREATED) (SELECT poldEmpID, pnewEmpID, 'EMP_ADDL_REQUIREMENTS', (EMPL_ID || ',' || ADDED_REQ), EAD_KEY, USER, SYSDATE FROM TRACKING.EMP_ADDL_REQUIREMENTS WHERE EMPL_ID = poldEmpID);    
  UPDATE TRACKING.EMP_ADDL_REQUIREMENTS SET EMPL_ID = pnewEmpID WHERE EMPL_ID = poldEmpID;
  pCount := 0;
 END IF;

SELECT COUNT(1) INTO pCount FROM TRACKING.EMP_CERT_LICENSE  WHERE EMP_KEY  = poldEmpID;
 IF pCount > 0 THEN
 INSERT INTO TRACKING.EMPID_UPD_LOG (OLD_EMPID, NEW_EMPID, TABLE_NAME, MEMO, OBJ_KEY, EID_CREATEDBY, EID_CREATED) (SELECT poldEmpID, pnewEmpID, 'EMP_CERT_LICENSE', (EMP_KEY || ',' || CLC_KEY || ',' || PLC_KEY || ',' || CLC_COMPDATE || ',' || CLC_EXPDATE || ',' || ECL_ACTIVE || ',' || CP_ROWID || ',' || ECL_NOTES || ',' || PRV_KEY), ECL_KEY, USER, SYSDATE FROM TRACKING.EMP_CERT_LICENSE WHERE EMP_KEY = poldEmpID);    
  UPDATE TRACKING.EMP_CERT_LICENSE SET EMP_KEY = pnewEmpID WHERE EMP_KEY = poldEmpID and (CLC_COMPDATE||CLC_KEY|| EMP_KEY) IN  
  (SELECT CLC_COMPDATE||CLC_KEY|| EMP_KEY from TRACKING.EMP_CERT_LICENSE where EMP_KEY = poldEmpID
  minus
  SELECT CLC_COMPDATE||CLC_KEY|| poldEmpID from TRACKING.EMP_CERT_LICENSE where EMP_KEY = pnewEmpID);
  pCount := 0;
 END IF;

 SELECT COUNT(1) INTO pCount FROM TRACKING.EMP_COURSE_RECORD WHERE EMP_KEY  = poldEmpID;
 IF pCount > 0 THEN
 INSERT INTO TRACKING.EMPID_UPD_LOG (OLD_EMPID, NEW_EMPID, TABLE_NAME, MEMO, OBJ_KEY, EID_CREATEDBY, EID_CREATED) (SELECT poldEmpID, pnewEmpID, 'EMP_COURSE_RECORD', (EMP_KEY || ',' || CRS_KEY || ',' || CRS_SCHEDDATE || ',' || CRS_COMPDATE || ',' || CRS_EXPDATE || ',' || PLC_KEY || ',' || CRS_LOCATION || ',' || ECR_ACTIVE || ',' || CP_ROWID || ',' || PRV_KEY), ECR_KEY, USER, SYSDATE FROM TRACKING.EMP_COURSE_RECORD WHERE EMP_KEY = poldEmpID);    
  UPDATE TRACKING.EMP_COURSE_RECORD SET EMP_KEY = pnewEmpID WHERE EMP_KEY = poldEmpID and (CRS_COMPDATE||CRS_KEY|| EMP_KEY) IN 
  (SELECT CRS_COMPDATE||CRS_KEY||EMP_KEY FROM TRACKING.EMP_COURSE_RECORD where EMP_KEY = poldEmpID
  minus
  SELECT CRS_COMPDATE||CRS_KEY||poldEmpID FROM TRACKING.EMP_COURSE_RECORD where EMP_KEY = pnewEmpID) ;
  pCount := 0;
 END IF;

 SELECT COUNT(1) INTO pCount FROM TRACKING.EMP_EXEMPTIONS WHERE EMPL_ID = poldEmpID;
 IF pCount > 0 THEN
 INSERT INTO TRACKING.EMPID_UPD_LOG (OLD_EMPID, NEW_EMPID, TABLE_NAME, MEMO, OBJ_KEY, EID_CREATEDBY, EID_CREATED) (SELECT poldEmpID, pnewEmpID, 'EMP_EXEMPTIONS', (EMPL_ID || ',' || EXEMP_REQ || ',' || EMX_NOTES), EMX_KEY, USER, SYSDATE FROM TRACKING.EMP_EXEMPTIONS WHERE EMPL_ID = poldEmpID);    
  UPDATE TRACKING.EMP_EXEMPTIONS SET EMPL_ID = pnewEmpID WHERE EMPL_ID = poldEmpID;
  pCount := 0;
 END IF;

SELECT COUNT(1) INTO pCount FROM TRACKING.EMP_NOTIFICATIONS_OPT WHERE EMP_KEY  = poldEmpID;
 IF pCount > 0 THEN
 INSERT INTO TRACKING.EMPID_UPD_LOG (OLD_EMPID, NEW_EMPID, TABLE_NAME, MEMO, OBJ_KEY, EID_CREATEDBY, EID_CREATED) (SELECT poldEmpID, pnewEmpID, 'EMP_NOTIFICATIONS_OPT', (EMP_KEY || ',' || TRN_KEY || ',' || ENO_LASTDATE || ',' || ENO_EXPDATE || ',' || ENO_ARCHIVE), ENO_KEY, USER, SYSDATE FROM TRACKING.EMP_NOTIFICATIONS_OPT WHERE EMP_KEY = poldEmpID);    
  UPDATE TRACKING.EMP_NOTIFICATIONS_OPT SET EMP_KEY = pnewEmpID WHERE EMP_KEY = poldEmpID;
  pCount := 0;
 END IF;

 SELECT COUNT(1) INTO pCount FROM TRACKING.EMP_REQ_HISTORY WHERE EMPL_ID = poldEmpID;
 IF pCount > 0 THEN
 INSERT INTO TRACKING.EMPID_UPD_LOG (OLD_EMPID, NEW_EMPID, TABLE_NAME, MEMO, OBJ_KEY, EID_CREATEDBY, EID_CREATED) (SELECT poldEmpID, pnewEmpID, 'EMP_REQ_HISTORY', (EMPL_ID || ',' || REQ_KEY|| ',' || DELETED_DATE|| ',' || DELETED_BY|| ',' || ADDED_DATE|| ',' || ADDED_BY|| ',' || EHS_TYPE), EHS_KEY, USER, SYSDATE FROM TRACKING.EMP_REQ_HISTORY WHERE EMPL_ID = poldEmpID);    
  UPDATE TRACKING.EMP_REQ_HISTORY SET EMPL_ID = pnewEmpID WHERE EMPL_ID = poldEmpID;
  pCount := 0;
 END IF;

  SELECT COUNT(1) INTO pCount FROM TRACKING.REC_CRS_ROSTER WHERE EMPL_ID = poldEmpID;
 IF pCount > 0 THEN
 INSERT INTO TRACKING.EMPID_UPD_LOG (OLD_EMPID, NEW_EMPID, TABLE_NAME, MEMO, OBJ_KEY, EID_CREATEDBY, EID_CREATED) (SELECT poldEmpID, pnewEmpID, 'REC_CRS_ROSTER', (EMPL_ID || ',' || ROS_STATUS || ',' || CSC_KEY || ',' || LAST_FIRST_NAME || ',' || ROS_DELETED || ',' || ROS_DELETEDBY), ROS_KEY, USER, SYSDATE FROM TRACKING.REC_CRS_ROSTER WHERE EMPL_ID = poldEmpID);    
  UPDATE TRACKING.REC_CRS_ROSTER SET EMPL_ID = pnewEmpID WHERE EMPL_ID = poldEmpID;
  pCount := 0;
 END IF;

SELECT COUNT(1) INTO pCount FROM TRACKING.REC_EMP_CERT_LICENSE WHERE EMP_KEY  = poldEmpID;
 IF pCount > 0 THEN
 INSERT INTO TRACKING.EMPID_UPD_LOG (OLD_EMPID, NEW_EMPID, TABLE_NAME, MEMO, OBJ_KEY, EID_CREATEDBY, EID_CREATED) (SELECT poldEmpID, pnewEmpID, 'REC_EMP_CERT_LICENSE', (EMP_KEY || ',' || CLC_KEY || ',' || ANX_KEY || ',' || DEP_KEY || ',' || PLC_KEY || ',' || CLC_COMPDATE || ',' || CLC_EXPDATE || ',' || ECL_ACTIVE || ',' || DELETED || ',' || DELETEDBY), ECL_KEY, USER, SYSDATE FROM TRACKING.REC_EMP_CERT_LICENSE WHERE EMP_KEY = poldEmpID);    
  UPDATE TRACKING.REC_EMP_CERT_LICENSE SET EMP_KEY = pnewEmpID WHERE EMP_KEY = poldEmpID;
  pCount := 0;
 END IF;

SELECT COUNT(1) INTO pCount FROM TRACKING.REC_EMP_COURSE_RECORD WHERE EMP_KEY  = poldEmpID;
 IF pCount > 0 THEN
 INSERT INTO TRACKING.EMPID_UPD_LOG (OLD_EMPID, NEW_EMPID, TABLE_NAME, MEMO, OBJ_KEY, EID_CREATEDBY, EID_CREATED) (SELECT poldEmpID, pnewEmpID, 'REC_EMP_COURSE_RECORD', (EMP_KEY|| ',' ||CRS_KEY|| ',' ||CRS_SCHEDDATE|| ',' ||CRS_COMPDATE|| ',' ||CRS_EXPDATE|| ',' ||PLC_KEY|| ',' ||CRS_LOCATION|| ',' ||ANX_KEY|| ',' ||ECR_ACTIVE|| ',' ||DELETED|| ',' ||DELETEDBY), ECR_KEY, USER, SYSDATE FROM TRACKING.REC_EMP_COURSE_RECORD WHERE EMP_KEY = poldEmpID);    
  UPDATE TRACKING.REC_EMP_COURSE_RECORD SET EMP_KEY = pnewEmpID WHERE EMP_KEY = poldEmpID;
  pCount := 0;
 END IF;

commit;

END update_EmpID;

PROCEDURE delete_EmpTrnRec(pecrKey IN VARCHAR2, pusrKey IN VARCHAR2)
IS
BEGIN

if SUBSTR(PECRKEY,0,3) = 'ECR' THEN 
      INSERT INTO TRACKING.REC_EMP_COURSE_RECORD
     (ECR_KEY, EMP_KEY, CRS_KEY, CRS_SCHEDDATE, CRS_COMPDATE, CRS_EXPDATE, PLC_KEY,
     ECR_CREATED, ECR_CREATEDBY, ECR_MODIFIED, ECR_MODIFIEDBY, CRS_LOCATION, ANX_KEY,
     ECR_ACTIVE, DELETED, DELETEDBY) 
     (SELECT ECR_KEY, EMP_KEY, CRS_KEY, CRS_SCHEDDATE, CRS_COMPDATE, CRS_EXPDATE, PLC_KEY,
             ECR_CREATED, ECR_CREATEDBY, ECR_MODIFIED, ECR_MODIFIEDBY, CRS_LOCATION, ANX_KEY,
             ECR_ACTIVE, SYSDATE, pusrKey
             FROM TRACKING.V_EMP_COURSE_RECORD 
             WHERE ECR_KEY = pecrKey);                       
    DELETE FROM TRACKING.EMP_COURSE_RECORD WHERE ECR_KEY = pecrKey;

      ELSE

    INSERT INTO TRACKING.REC_EMP_CERT_LICENSE (SELECT ECL_KEY, EMP_KEY, CLC_KEY, ANX_KEY, DEP_KEY, PLC_KEY, CLC_COMPDATE,
                                              CLC_EXPDATE, ECL_CREATED, ECL_CREATEDBY, ECL_MODIFIED, ECL_MODIFIEDBY,
                                              ECL_ACTIVE, SYSDATE, pusrKey
                                     FROM TRACKING.V_EMP_CERT_LICENSE 
                                    WHERE ECL_KEY = pecRKey);                                           

     DELETE FROM TRACKING.EMP_CERT_LICENSE WHERE ECL_KEY = pecrKey;
     END IF;

     COMMIT;

END delete_EmpTrnRec;

-------------------------------------------------------------------------------

PROCEDURE get_EmpTrnCertLic(pempID IN VARCHAR2, pempTrnCertLicCursor OUT EMPTRNCERTLICCURSOR)
IS
BEGIN
OPEN pempTrnCertLicCursor FOR
     SELECT ecl_key, emp_key USR_EMPID, 
               clc_key, clc_code||'-'||clc_desc clc_desc, TRUNC(clc_compdate) clc_compdate, 
            TRUNC(clc_expdate) clc_expdate, plc_code, 
            dep_description, 
            anx_no, fil_key, clc_code,
            clc_freq_value clc_frequency
         FROM TRACKING.V_EMP_CERT_LICENSE r
      WHERE ecl_active = 'Y'
        AND emp_key = pempID
      ORDER BY ecl_created DESC;

END get_EmpTrnCertLic;

-------------------------------------------------------------------------------

PROCEDURE delete_EmpTrnCertLic(peclKey IN VARCHAR2, pusrKey IN VARCHAR2)
IS
BEGIN

     INSERT INTO TRACKING.REC_EMP_CERT_LICENSE (SELECT ECL_KEY, EMP_KEY, CLC_KEY, ANX_KEY, DEP_KEY, PLC_KEY, CLC_COMPDATE,
                                              CLC_EXPDATE, ECL_CREATED, ECL_CREATEDBY, ECL_MODIFIED, ECL_MODIFIEDBY,
                                              ECL_ACTIVE, SYSDATE, pusrKey
                                     FROM TRACKING.V_EMP_CERT_LICENSE 
                                    WHERE ECL_KEY = peclKey);                                            

     DELETE FROM TRACKING.EMP_CERT_LICENSE WHERE ECL_KEY = peclKey;

END delete_EmpTrnCertLic;

-------------------------------------------------------------------------------

PROCEDURE get_CertLic(pCertLicCursor OUT CERTLICCURSOR)
IS
BEGIN
OPEN pCertLicCursor FOR
     SELECT clc_key, clc_code||'-'||clc_description clc_description, clc_code, dep_key 
         FROM TRACKING.CERT_LICENSE
         where clc_archive = 'N'
      ORDER BY clc_code;

END get_CertLic;
-------------------------------------------------------------------------------

PROCEDURE get_EmpReqCourses(pEmpID IN VARCHAR2, pempReqCoursesCursor OUT EMPREQCOURSESCURSOR)
IS tempPLC varchar2(20);
BEGIN
--select plc_key into tempPLC from TRACKING.v_emp_anx_plc where emp_key = pEmpID;

OPEN pempReqCoursesCursor FOR
   SELECT
     null  EXEMPT,
           decode(requirement, 'ADDITION','YES','')  ADDITION,
            crs_key, 
            anx_no,
            DESCRIPTION crs_code,
            DECODE(SUBSTR(CRS_KEY, 0,3),'CLC','CERT/LICENSE','COURSE') CLASS,
            freq_value crs_frequency,
            plc_key, 
            ' 'pcr_key,
            STATUS,
               decode(status, 'EXPIRED',1,'EXPIRING',2,'MISSING',3,4) SORTSTAT
            FROM TRACKING.V_RPT_EMP_REQUIREMENT_STAT B
            WHERE EMP_KEY = PEMPID
            union all
             select 
             'YES' EXEMPT,
             NULL ADDITION,
             EXEMP_REQ, 
             'NA' ANX_NO,
             CODE||' - '||DESCRIPTION CRS_CODE,
             TRAININGTYPE,
             FREQUENCY,
             ' ' PLC,
             ' ' PCR,
             NULL STATUS,
            5 SORTSTAT
             from
             tracking.emp_exemptions e,          
              (SELECT crs_key, 'COURSE' AS TRAININGTYPE,
           crs_code AS CODE,
           crs_description AS DESCRIPTION,
           (SELECT vll_value
              FROM tracking.valuelist
             WHERE vll_key = prv_type)
              AS TYPE,
           (SELECT vll_type
              FROM tracking.valuelist
             WHERE vll_key = crs_frequency)
              AS FREQUENCY,
           prv_description AS PRV_DESCRIPTION,
           CRS_ARCHIVE AS CRS_ARCHIVE
      FROM tracking.courses a, tracking.providers b
     WHERE a.prv_key = b.prv_key and CRS_ARCHIVE='N'
    UNION ALL
    SELECT clc_key, 'CERTIFICATION',
           CLC_CODE,
           CLC_DESCRIPTION,
           PRV_TYPE,
           CLC_FREQUENCY,
           PRV_DESCRIPTION,
           clc_archive
      FROM tracking.v_cert_license where clc_archive='N')   crs
      where e.exemp_req = crs.crs_key
      and e.empl_id = pempid
             order by SORTSTAT,  crs_code;


END get_EmpReqCourses;

PROCEDURE INSERT_EXEMPTION(pEMPID in VARCHAR2, pREQKEY in varchar2)
IS TEMPCNT int;
BEGIN
select count(exemp_req) into tempcnt from TRACKING.emp_exemptions
where empl_id = pempID and exemp_req = pReqKey;

if tempcnt = 0 then
INSERT INTO TRACKING.EMP_EXEMPTIONS(EMPL_ID, EXEMP_REQ)
VALUES (PEMPID, PREQKEY); 
end if;
COMMIT;
END;
------------------------------------------------------------------------------
PROCEDURE DELETE_EXEMPTION(PEMPID IN VARCHAR2, PREQKEY IN VARCHAR2)
IS TEMPCNT INT;
BEGIN
SELECT COUNT(EXEMP_REQ) INTO TEMPCNT FROM TRACKING.EMP_EXEMPTIONS
where empl_id = pempID and exemp_req = pReqKey;

IF TEMPCNT > 0 THEN
DELETE FROM TRACKING.EMP_EXEMPTIONS
WHERE EMPL_ID =PEMPID AND EXEMP_REQ = PREQKEY; 
END IF;
COMMIT;
END;

PROCEDURE INSERT_ADDITION(pEMPID in VARCHAR2, pREQKEY in varchar2)
IS TEMPCNT int;
BEGIN
select count(ADDED_REQ) into tempcnt from TRACKING.EMP_ADDL_REQUIREMENTS
where empl_id = pempID and ADDED_REQ = pReqKey;

if tempcnt = 0 then
INSERT INTO TRACKING.EMP_ADDL_REQUIREMENTS(EMPL_ID, ADDED_REQ)
VALUES (PEMPID, PREQKEY); 
end if;
COMMIT;
END;
------------------------------------------------------------------------------
PROCEDURE DELETE_ADDITION(PEMPID IN VARCHAR2, PREQKEY IN VARCHAR2)
IS TEMPCNT INT;
BEGIN
SELECT COUNT(ADDED_REQ) INTO TEMPCNT FROM TRACKING.EMP_ADDL_REQUIREMENTS
where empl_id = pempID and ADDED_REQ = pReqKey;

IF TEMPCNT > 0 THEN
DELETE FROM TRACKING.EMP_ADDL_REQUIREMENTS
WHERE EMPL_ID =PEMPID AND ADDED_REQ = PREQKEY; 
END IF;
COMMIT;
END;

------------------------------------------------------------------------------
PROCEDURE get_EmpReqCerts(pEMPID IN VARCHAR2, pempReqCertsCursor OUT EMPREQCERTSCURSOR)
IS tempPLC varchar2(20);
BEGIN
select plc_key into tempPLC from TRACKING.v_emp_anx_plc where emp_key = pEmpID;  
OPEN pempReqCertsCursor FOR
        SELECT
            (select decode(exemp_req, '','NO','YES') from TRACKING.emp_exemptions a where a.exemp_req = b.CLC_key and empl_id = pEmpID )   EXEMPT,
            (select decode(added_req, '','NO','YES') from TRACKING.emp_addl_requirements a where A.ADDED_REQ = b.CLC_key and empl_id = pEmpID )   ADDITION,
            null PCL_KEY, 
            CLC_KEY, 
            CLC_CODE,
            CLC_CODE ||' - '||CLC_DESCRIPTION as CLC_DESCRIPTION, 
            CLC_CATEGORY, 
            CLC_FREQUENCY, 
            PRV_TYPE, 
            PRV_KEY, 
            PRV_DESCRIPTION, 
            tempPLC PLC_KEY,
            ANX_NO, 
            DEP_DESCRIPTION,
            CLC_CLASSIFICATION
       FROM TRACKING.V_CERT_LICENSE B
       WHERE clc_key in
      (select clc_key from TRACKING.v_plc_cert where plc_key =tempPLC
        union
        select added_req from TRACKING.emp_addl_requirements where empl_id = pEmpID  )
         order by exempt nulls first, addition nulls first, anx_no, clc_description;

END get_EmpReqCerts;

-------------------------------------------------------------------------------

PROCEDURE get_Annexes(pannexesCursor OUT ANNEXESCURSOR)
IS
BEGIN
OPEN pannexesCursor FOR
      SELECT DISTINCT anx_key, anx_no, emp_key
        FROM TRACKING.V_EMP_ANX_PLC
      ORDER BY anx_no;

END get_Annexes;

-------------------------------------------------------------------------------

PROCEDURE get_PLCs(pPLCsCursor OUT PLCSCURSOR)
IS
BEGIN
OPEN pPLCsCursor FOR
     SELECT DISTINCT plc_key, plc_code, plc_description, 
             dep_key 
        FROM TRACKING.V_PLC
      ORDER BY plc_code;

END get_PLCs;

-------------------------------------------------------------------------------

PROCEDURE get_Files(pfilesCursor OUT FILESCURSOR)
IS
BEGIN
OPEN pfilesCursor FOR
     SELECT FIL_KEY, FIL_NAME, FIL_TYPE, FIL_SIZE, ICN_KEY, FIL_PATH, OBJ_KEY
       FROM TRACKING.FILES
      ORDER BY FIL_NAME;

END get_Files;

PROCEDURE GET_EMPL_DATA
IS
BEGIN

/*  --commented by MCB 12/28/20 to prevent new departments from getting updated
DELETE FROM DZSP.CP_DEPARTMENTS@ .WORLD
      WHERE udef_lbl_key <> 2;
COMMIT ;

UPDATE DZSP.CP_DEPARTMENTS@ .WORLD
   SET dep_key = 'DEP' || dzsp.dept_seq.NEXTVAL@ .WORLD
WHERE dep_key IS NULL;
COMMIT;

UPDATE DZSP.CP_DEPARTMENTS@ .WORLD
   SET active = 'N'
WHERE dep_description NOT IN (SELECT udef_id
                                  FROM deltek.udef_valid_values@ .WORLD
                                 WHERE udef_lbl_key = 2);
COMMIT;
*/
/**ADD NEW PLCS INTO SYSTEM**/
/*INSERT INTO TRACKING.PLC
(PLC_CODE, PLC_DESCRIPTION, DEP_KEY)
(SELECT DISTINCT LABORCODE, LABORDESC, DEP_KEY
FROM dzsp.v_training_empl_data@ .world e
WHERE    LABORCODE||DEP_KEY NOT IN 
          (SELECT PLC_CODE||DEP_KEY FROM TRACKING.PLC) and e.empl_status ='ACT' 
);
comment out for now 6.20.23 MCB*/
/***END**/

--Inserts new employees

INSERT INTO TRACKING.CP_EMPL_DATA a(
empl_id, 
last_name,
first_name,
laborcode,
plc_key,
labordesc,
email_id,
sup_email_id,
org_id,
org_name,
orig_hire_dt,
empl_class,
effect_dt,
empl_status,
spvsr_name,
glc,
glc_desc,
annex,
dep_key)
(SELECT
empl_id, 
last_name,
first_name,
b.laborcode,
(SELECT PLC_KEY FROM TRACKING.PLC p WHERE  p.PLC_CODE||p.DEP_KEY =  b.LABORCODE||b.DEP_KEY),
labordesc,
email,
sup_email,
org_id,
org_name,
orig_hire_dt,
empl_class,
effect_dt,
empl_status,
spvsr_name,
glc,
glc_desc,
annex,
dep_key 
FROM dzsp.v_training_empl_data  B --@ .world b
WHERE b.empl_status = 'ACT' AND b.empl_id NOT IN (SELECT empl_id FROM TRACKING.CP_EMPL_DATA));

--updates employee info
UPDATE TRACKING.CP_EMPL_DATA a
SET (
laborcode,
plc_key,
labordesc,
email_id,
sup_email_id,
org_id,
org_name,
empl_class,
empl_status,
spvsr_name,
glc,
glc_desc,
annex,
last_name, 
first_name, 
dep_key 
) =
(SELECT
b.laborcode,
(SELECT PLC_KEY FROM TRACKING.PLC p WHERE  p.PLC_CODE||p.DEP_KEY =  b.LABORCODE||b.DEP_KEY),
labordesc,
DECODE(email, ' ', sup_email, email),
sup_email,
org_id,
org_name,
empl_class,
empl_status,
spvsr_name,
glc,
glc_desc,
annex,
trim(trailing ' ' from last_name), 
first_name, 
dep_key 
FROM dzsp.v_training_empl_data B --@ .world b
WHERE a.empl_id = b.empl_id)
WHERE EXISTS (SELECT empl_id FROM dzsp.v_training_empl_data B--@ .world b
WHERE a.empl_id = b.empl_id); 

COMMIT;


END GET_EMPL_DATA;
------------------------------------------------------------------------------
PROCEDURE GET_EMPLOYEES_ROSTER( pempListCursor OUT EMPLISTCURSOR, PUSRKEY IN VARCHAR2, PCSCKEY IN VARCHAR2)
IS
grp VARCHAR2(50);
SCHEDDEP VARCHAR2(10);
USRDEP VARCHAR2(10);
PROVIDE INT;
PROVREP VARCHAR2(2);
ISEMPL INT;
CRSKEY VARCHAR(10);
BEGIN

--CHECKS IF USER IS NON DZSP EMPLOYEE, NO DEPT
SELECT COUNT(*) INTO ISEMPL FROM tracking.V_PERSONNEL WHERE USR_KEY = PUSRKEY;
IF ISEMPL >0 THEN
SELECT DEP_KEY INTO USRDEP FROM tracking.V_PERSONNEL WHERE USR_KEY = PUSRKEY;
ELSE USRDEP :='NA'; END IF;

IF PUSRKEY LIKE 'USR%' THEN
 SELECT GRP_KEY INTO GRP FROM TRACKING_ACCTS.USER_GROUP WHERE USR_KEY =PUSRKEY;
END IF;

SELECT CRS_KEY INTO CRSKEY FROM TRACKING.CRS_SCHEDULE WHERE CSC_KEY = PCSCKEY;

IF SUBSTR(CRSKEY, 1, 3) = 'CLC' THEN 
 SELECT DEP_KEY INTO SCHEDDEP FROM tracking.V_CERT_LICENSE WHERE CLC_KEY = (SELECT CRS_KEY FROM TRACKING.CRS_SCHEDULE WHERE CSC_KEY = PCSCKEY);
ELSE
  SELECT DEP_KEY INTO SCHEDDEP FROM tracking.V_CRS_SCHEDULE WHERE CSC_KEY = PCSCKEY;
END IF;

 select COUNT(*) INTO PROVIDE from tracking_accts.v_group_rights where ror_key = 'ROR81' AND GRP_KEY = GRP;

 IF PROVIDE > 0 AND SCHEDDEP = USRDEP THEN
PROVREP := 'N';  --THIS MEANS USER IS PROVIDING A TRAINING
 ELSE
PROVREP := 'Y';  -- THIS MEANS A PROVIDER REP IS SIGNING UP EMPLOYEES FOR OTHER (NON-DEPT) TRAINING
 END IF;

  IF GRP IS NOT NULL THEN
    IF PROVREP = 'N' THEN
  OPEN pempListCursor FOR  
    SELECT USR_KEY, ANX_NO, EMPL_ID USR_EMPID, UPPER(USR_FULL_NAME)||' ('||empl_id||')' USR_FULLNAME, 
                      PLC_CODE,(SELECT plc_code||' '||plc_description FROM tracking.plc WHERE plc_key =p.plc_key) AS plc_codedesc, ORG_NAME USR_ORG, SPVSR_NAME, EMPL_CLASS USR_CLASS, USR_STATUS, DEP_KEY, EMAIL_ID USR_EMAIL,
                     PRIMARY_PHONE USR_PRIMARY_PHONE, NULL USR_LABDESC, TRUNC(ORIG_HIRE_DT) USR_ORIGHIRE, TRUNC(ADJ_HIRE_DT) USR_ADJHIRE, 
                        (SELECT DEP_DESCRIPTION 
                     FROM   DZSP.DEPARTMENTS D
                     WHERE D.DEP_KEY=p.DEP_KEY) DEP_DESC,  
                     PLC_KEY,
                     (SELECT JOB_DESCRIPTION FROM tracking.PLC WHERE PLC_KEY = p.PLC_KEY) JOB_DESCRIPTION,
                    ANX_KEY, (SELECT ANX_NO||' / '||DEP_DESCRIPTION   FROM   DZSP.V_ANNEX_DEPT D WHERE D.DEP_KEY=p.DEP_KEY) ANX_DEP
                FROM tracking.V_PERSONNEL p
               WHERE UPPER(USR_STATUS) = 'ACTIVE'
               AND (DEP_KEY IN (SELECT DISTINCT DEP_KEY FROM TRACKING_ACCTS.V_GROUP_RIGHTS WHERE GRP_KEY =GRP AND RIGHTS IN ('WRITE','ADMIN','PROVIDE'))
                 OR USR_KEY = pusrkey)
                 AND EMPL_ID NOT IN (SELECT EMPL_ID FROM tracking.CRS_ROSTER WHERE CSC_KEY = PCSCKEY)
               ORDER BY USR_FULL_NAME;
     ELSE
         OPEN pempListCursor FOR  
    SELECT USR_KEY, ANX_NO, EMPL_ID USR_EMPID, UPPER(USR_FULL_NAME)||' ('||empl_id||')' USR_FULLNAME, 
                      PLC_CODE,(SELECT plc_code||' '||plc_description FROM tracking.plc WHERE plc_key =p.plc_key) AS plc_codedesc, ORG_NAME USR_ORG, SPVSR_NAME, EMPL_CLASS USR_CLASS, USR_STATUS, DEP_KEY, EMAIL_ID USR_EMAIL,
                     PRIMARY_PHONE USR_PRIMARY_PHONE, NULL USR_LABDESC, TRUNC(ORIG_HIRE_DT) USR_ORIGHIRE, TRUNC(ADJ_HIRE_DT) USR_ADJHIRE, 
                        (SELECT DEP_DESCRIPTION 
                     FROM   DZSP.DEPARTMENTS D
                     WHERE D.DEP_KEY=p.DEP_KEY) DEP_DESC,  
                     PLC_KEY,
                     (SELECT JOB_DESCRIPTION FROM tracking.PLC WHERE PLC_KEY = p.PLC_KEY) JOB_DESCRIPTION,
                    ANX_KEY, (SELECT ANX_NO||' / '||DEP_DESCRIPTION   FROM   DZSP.V_ANNEX_DEPT D WHERE D.DEP_KEY=p.DEP_KEY) ANX_DEP
                FROM tracking.V_PERSONNEL p
               WHERE UPPER(USR_STATUS) = 'ACTIVE'
               AND (DEP_KEY IN (SELECT DISTINCT DEP_KEY FROM TRACKING_ACCTS.V_GROUP_RIGHTS WHERE GRP_KEY =GRP AND RIGHTS IN ('WRITE'))
                 OR USR_KEY = pusrkey)
                 AND EMPL_ID NOT IN (SELECT EMPL_ID FROM tracking.CRS_ROSTER WHERE CSC_KEY = PCSCKEY)
               ORDER BY USR_FULL_NAME; 
               END IF;       
     ELSE
               OPEN pempListCursor FOR  
                      SELECT USR_KEY, ANX_NO, EMPL_ID USR_EMPID, UPPER(USR_FULL_NAME)||' ('||empl_id||')' USR_FULLNAME, 
              PLC_CODE,(SELECT plc_code||' '||plc_description FROM tracking.plc WHERE plc_key = p.plc_key) AS plc_codedesc, ORG_NAME USR_ORG, SPVSR_NAME, EMPL_CLASS USR_CLASS, USR_STATUS, DEP_KEY, EMAIL_ID USR_EMAIL,
             PRIMARY_PHONE USR_PRIMARY_PHONE, NULL USR_LABDESC, TRUNC(ORIG_HIRE_DT) USR_ORIGHIRE, TRUNC(ADJ_HIRE_DT) USR_ADJHIRE, 
                        (SELECT DEP_DESCRIPTION 
             FROM   DZSP.DEPARTMENTS D
             WHERE D.DEP_KEY=p.DEP_KEY) DEP_DESC,  
             PLC_KEY,
             (SELECT JOB_DESCRIPTION FROM tracking.PLC WHERE PLC_KEY = p.PLC_KEY) JOB_DESCRIPTION, 
             ANX_KEY, (SELECT ANX_NO||' / '||DEP_DESCRIPTION   FROM   DZSP.V_ANNEX_DEPT D WHERE D.DEP_KEY=p.DEP_KEY) ANX_DEP
        FROM tracking.V_PERSONNEL p
       WHERE USR_KEY = pusrKey
       AND UPPER(USR_STATUS) = 'ACTIVE'
       AND USR_KEY NOT IN (SELECT EMPL_ID FROM tracking.CRS_ROSTER WHERE CSC_KEY = PCSCKEY)
       ORDER BY USR_FULL_NAME;
       END IF;

END GET_EMPLOYEES_ROSTER;

-------------------------------------------------------------------------------------------------------------------------------------------------------
PROCEDURE GET_EMP_TRAINING_PROVIDERS(PTRNPROVIDERCURSOR OUT TRNPROVIDERCURSOR, PEMPKEY IN VARCHAR2)
IS
BEGIN
OPEN PTRNPROVIDERCURSOR FOR
select p.prv_key, pt.trn_key, coalesce( p.prv_description,'NOT AVAILABLE') provider from providers_training pt, providers p
where p.prv_key = pt.prv_key
and trn_key in 
(select distinct crs_key from v_emp_training_records
where emp_key = pempkey
);

END GET_EMP_TRAINING_PROVIDERS;


/*NOTIFICATIONS**/
PROCEDURE GET_EMP_NOTIFICATIONS(PNOTIFICATIONSCURSOR OUT NOTIFICATIONSCURSOR, PEMPKEY IN VARCHAR2)
IS
N INT;
BEGIN
SELECT COUNT(*) INTO N
FROM TRACKING.V_EMP_NOTIFICATIONS_OPT
WHERE EMP_KEY = PEMPKEY;

IF N >= 1 THEN
OPEN PNOTIFICATIONSCURSOR FOR
SELECT ENO_KEY, 
    EMP_KEY, 
    TRN_KEY,
    EXP_DATE, 
    LAST_DATE,
    DESCRIPTION,
    TYPE,
    clASS
FROM TRACKING.V_EMP_NOTIFICATIONS_OPT
WHERE EMP_KEY = PEMPKEY;
ELSE
OPEN PNOTIFICATIONSCURSOR FOR
SELECT ' ' ENO_KEY, 
    PEMPKEY EMP_KEY, 
    ' ' TRN_KEY,
    null EXP_DATE, 
    null LAST_DATE,
    '' DESCRIPTION,
    ' ' TYPE,
    ' ' CLASS
FROM DUAL;
END IF;

END GET_EMP_NOTIFICATIONS;


-------------------------------
PROCEDURE INSERT_EMP_NOTIFICATION(PTRNKEY IN VARCHAR2, PEMPKEY IN VARCHAR2)
IS
TRNCT INT;
RECCT INT;
EXPDATE DATE;
BEGIN
SELECT COUNT(*) INTO TRNCT FROM TRACKING.EMP_NOTIFICATIONS_OPT
WHERE EMP_KEY = PEMPKEY AND TRN_KEY = PTRNKEY;
SELECT COUNT(*) INTO RECCT FROM TRACKING.V_EMP_TRAINING_RECORDS
WHERE EMP_KEY = PEMPKEY AND CRS_KEY = PTRNKEY;
IF TRNCT = 0 AND RECCT > 0
THEN
    IF PTRNKEY LIKE 'CRS%' THEN
    SELECT max(crs_expdate) INTO EXPDATE FROM EMP_COURSE_RECORD
    WHERE EMP_KEY =PEMPKEY and crs_key = PTRNKEY
    GROUP BY CRS_KEY;
    ELSE
    SELECT max(CLC_expdate) INTO EXPDATE FROM EMP_CERT_LICENSE
    WHERE EMP_KEY =PEMPKEY and CLC_key = PTRNKEY
    GROUP BY CLC_KEY;
    END IF;
INSERT INTO TRACKING.EMP_NOTIFICATIONS_OPT(EMP_KEY, TRN_KEY, ENO_EXPDATE)
VALUES(PEMPKEY, PTRNKEY, EXPDATE);
END IF;

COMMIT;

END INSERT_EMP_NOTIFICATION;
-----------------------------
PROCEDURE DELETE_EMP_NOTIFICATION(PENOKEY IN VARCHAR2)
IS
BEGIN

DELETE FROM TRACKING.EMP_NOTIFICATIONS_OPT
WHERE ENO_KEY = PENOKEY;

COMMIT;

END DELETE_EMP_NOTIFICATION;




PROCEDURE get_Emp_Requirements(pempreqCursor OUT EMPREQCURSOR, PEMPKEY IN VARCHAR2)
IS
BEGIN

OPEN pempreqCursor FOR
SELECT   ANX_NO,
    DEP_DESCRIPTION,
    PLC_KEY,
    EMP_KEY,
    EMP_NAME,
    CRS_KEY,
    DESCRIPTION,
     FREQ_VALUE,
     REQUIREMENT,
     LABORDESC,
     CRS_CODE,
     COMP,
     EXP,
     STATUS,
     decode(status, 'EXPIRED',1,'EXPIRING',2,'MISSING',3,4) SORTSTAT,
     MATERIAL,
     CASE WHEN STATUS IN ('EXPIRED','EXPIRING','MISSING') AND MATERIAL = 1
     THEN 'TAKE'
     WHEN STATUS IN ('EXPIRED','EXPIRING','MISSING') AND MATERIAL = 0
     THEN 'UPLOAD'
     ELSE 'NA' END AS ACTION,
     ALT_TRAINING,
     ALT_COMP,
     ALT_EXPIRE,
     ALT_STATUS
     FROM TRACKING.V_RPT_EMP_REQUIREMENT_STAT R
     WHERE R.EMP_KEY = PEMPKEY
     order by SORTSTAT, EMP_KEY, ACTION DESC;


END get_Emp_Requirements;

PROCEDURE get_EmpGroup_Requirements(pempreqCursor OUT EMPREQCURSOR, PEMPKEY IN VARCHAR2)
IS
usr varchar2(20);
empgrp varchar2(30);
grp varchar2(30);
usrct int;
BEGIN

   -- IF SUBSTR(PUSRKEY,0,3) <> 'USR' THEN
     SELECT USR_KEY INTO USR FROM TRACKING.V_PERSONNEL WHERE EMPL_ID=PEMPKEY;
    --ELSE
    -- USR := PUSRKEY;
    --END IF;

    SELECT GRP_KEY INTO EMPGRP FROM TRACKING_ACCTS.GROUPS WHERE GRP_NAME ='EMPLOYEE';
     SELECT COUNT(*) INTO USRCT  FROM TRACKING_ACCTS.USER_GROUP WHERE USR_KEY = USR;

    IF USRCT > 0 THEN
        SELECT GRP_KEY INTO GRP FROM TRACKING_ACCTS.USER_GROUP WHERE USR_KEY =USR;
     ELSE GRP := EMPGRP;
       END IF;

OPEN pempreqCursor FOR
SELECT   ANX_NO,
    DEP_DESCRIPTION,
    PLC_KEY,
    EMP_KEY,
    EMP_NAME,
    CRS_KEY,
    DESCRIPTION,
     FREQ_VALUE,
     REQUIREMENT,
     LABORDESC,
     CRS_CODE,
     COMP,
     EXP,
     STATUS,
     decode(status, 'EXPIRED',1,'EXPIRING',2,'MISSING',3,4) SORTSTAT,
     MATERIAL,
     CASE WHEN STATUS IN ('EXPIRED','EXPIRING','MISSING') AND MATERIAL = 1
     THEN 'TAKE'
     WHEN STATUS IN ('EXPIRED','EXPIRING','MISSING') AND MATERIAL = 0
     THEN 'UPLOAD'
     ELSE 'NA' END AS ACTION,
     ALT_TRAINING,
     ALT_COMP,
     ALT_EXPIRE,
     ALT_STATUS
     FROM TRACKING.V_RPT_EMP_REQUIREMENT_STAT R
     WHERE R.EMP_KEY
     in (SELECT USR_KEY
            FROM TRACKING.V_PERSONNEL p
            WHERE UPPER(USR_STATUS) = 'ACTIVE'
            AND DEP_KEY IN (SELECT DISTINCT DEP_KEY FROM TRACKING_ACCTS.V_GROUP_RIGHTS WHERE GRP_KEY = GRP AND RIGHTS IN ('WRITE','PROVIDE','ADMIN')))
            and STATUS <> 'MET'
     order by SORTSTAT, exp ASC;

end get_EmpGroup_Requirements;

PROCEDURE get_Employees_Filters(departmentKeys IN VARCHAR2, cvEmployeeFilters OUT EmployeesCursor)
IS BEGIN
    OPEN cvEmployeeFilters FOR
        SELECT Id, Value, Value2, Type 
        FROM (SELECT DISTINCT ANX_KEY AS Id, ANNEX AS Value, ANNEX || ' - ' || ANX_DEP AS Value2, 'ANNEX' AS Type FROM TRACKING.V_ALL_EMPL_DATA WHERE ANNEX IS NOT NULL
              AND DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departmentKeys)))
              AND EMPL_STATUS  = 'ACT'
                UNION
              SELECT DISTINCT DEP_KEY AS Id, DEP_DESC AS Value, ANNEX || ' - ' || DEP_DESC AS Value2, 'DEPARTMENT' AS Type FROM TRACKING.V_ALL_EMPL_DATA  WHERE ANNEX IS NOT NULL 
              AND DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departmentKeys)))
              AND EMPL_STATUS  = 'ACT'
                UNION
              SELECT DISTINCT LABORCODE AS Id, LABORDESC AS Value, PLC_CODEDESC AS Value2, 'PLC' AS Type FROM TRACKING.V_ALL_EMPL_DATA  WHERE PLC_CODE IS NOT NULL 
              AND DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departmentKeys)))
              AND EMPL_STATUS  = 'ACT'
                UNION
              SELECT DISTINCT SUPERVISOR AS Id, SUP_LAST_NAME || ', ' || SUP_FIRST_NAME AS Value, '' AS Value2, 'SUPERVISOR' AS Type FROM TRACKING.V_ALL_EMPL_DATA E JOIN EMPL_SUPERVISOR S ON E.EMPL_ID = S.EMPLOYEE WHERE SUPERVISOR IS NOT NULL 
              AND E.DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departmentKeys)))
              AND EMPL_STATUS  = 'ACT'
                UNION
              SELECT DISTINCT EMPL_CLASS AS Id, EMPL_CLASS AS Value, '' AS Value2, 'CLASS' AS Type FROM TRACKING.V_ALL_EMPL_DATA  WHERE EMPL_CLASS IS NOT NULL 
              AND DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departmentKeys)))
              AND EMPL_STATUS  = 'ACT'
              )
        ORDER BY Type;
END get_Employees_Filters;

PROCEDURE get_Employees(cvEmployees OUT EmployeesCursor, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER,
    annexes IN VARCHAR2, departments IN VARCHAR2, plcs IN VARCHAR2, supervisors IN VARCHAR2, classes IN VARCHAR2, status IN VARCHAR2, totalRecord OUT NUMBER)
IS
totalPageSize number;
BEGIN
    SELECT COUNT(*) INTO totalRecord FROM TRACKING.V_ALL_EMPL_DATA E
        LEFT JOIN EMPL_SUPERVISOR S ON E.EMPL_ID = S.EMPLOYEE
        LEFT JOIN EPORTAL.EMPLOYEES EE ON E.EMPL_ID = EE.EMPL_ID
         WHERE (searchKey IS NULL OR searchKey = '' OR (LOWER(E.ANNEX) LIKE lower('%' || searchKey || '%')) OR (LOWER(E.DEP_DESC) LIKE lower('%' || searchKey || '%'))
                OR (LOWER(E.EMPL_ID) LIKE LOWER('%' || searchKey || '%')) OR (LOWER(E.USR_FULLNAME) LIKE LOWER('%' || searchKey || '%')) OR (LOWER(E.PLC_CODEDESC) LIKE lower('%' || searchKey || '%'))OR (LOWER(S.SUP_LAST_NAME || ', ' || S.SUP_FIRST_NAME) LIKE LOWER('%' || searchKey || '%')))
                AND (annexes IS NULL OR E.ANX_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(annexes))))
                AND (departments IS NULL OR E.DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departments))))
                AND (plcs IS NULL OR E.LABORCODE IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(plcs))))
                AND (supervisors IS NULL OR S.SUPERVISOR IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(supervisors))))
                AND (classes IS NULL OR LOWER(E.EMPL_CLASS) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classes))))
                --AND (status IS NULL OR (CASE WHEN EE.EMPL_ID IS NULL THEN CASE WHEN EMPL_STATUS  = 'ACT' THEN 1 ELSE 2 END ELSE EE.STATUS END) IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(status))));
                AND (CASE WHEN EE.EMPL_ID IS NULL THEN CASE WHEN EMPL_STATUS  = 'ACT' THEN 1 ELSE 2 END ELSE EE.STATUS END) IN (1,3); -- Active = 1 and Locked = 3

    IF pagesize = 0 THEN
        totalPageSize:= totalRecord;
    ELSE
        totalPageSize:= pageSize;
    END IF; 
    OPEN cvEmployees FOR
        SELECT E.EMPL_ID, UPPER(E.USR_FULLNAME) AS EMPL_NAME, E.ANX_KEY, E.ANNEX AS ANX_NO, E.ANX_DEP AS ANX_NAME, E.DEP_KEY, E.DEP_DESC AS DEP_NAME,
                E.LABORCODE AS PLC_KEY, E.PLC_CODE, E.LABORDESC AS PLC_NAME, SUPERVISOR AS SPVR_KEY , CASE WHEN S.SUPERVISOR IS NOT NULL THEN S.SUP_LAST_NAME || ', ' || S.SUP_FIRST_NAME ELSE '' END AS SPVR_NAME,
                EMPL_CLASS, CASE WHEN EE.EMPL_ID IS NULL THEN CASE WHEN EMPL_STATUS  = 'ACT' THEN 1 ELSE 2 END ELSE EE.STATUS END AS EMPL_STATUS, CASE WHEN EE.EMPL_ID IS NOT NULL THEN 'Y' ELSE 'N' END AS EMPL_REGISTER
        FROM TRACKING.V_ALL_EMPL_DATA E 
            LEFT JOIN EMPL_SUPERVISOR S ON E.EMPL_ID = S.EMPLOYEE
            LEFT JOIN EPORTAL.EMPLOYEES EE ON E.EMPL_ID = EE.EMPL_ID            
        WHERE (searchKey IS NULL OR searchKey = '' OR (LOWER(E.ANNEX) LIKE lower('%' || searchKey || '%')) OR (LOWER(E.DEP_DESC) LIKE lower('%' || searchKey || '%'))
                OR (LOWER(E.EMPL_ID) LIKE LOWER('%' || searchKey || '%')) OR (LOWER(E.USR_FULLNAME) LIKE LOWER('%' || searchKey || '%')) OR (LOWER(E.PLC_CODEDESC) LIKE lower('%' || searchKey || '%'))OR (LOWER(S.SUP_LAST_NAME || ', ' || S.SUP_FIRST_NAME) LIKE LOWER('%' || searchKey || '%')))
                AND (annexes IS NULL OR E.ANX_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(annexes))))
                AND (departments IS NULL OR E.DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departments))))
                AND (plcs IS NULL OR E.LABORCODE IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(plcs))))
                AND (supervisors IS NULL OR (S.SUPERVISOR IS NOT NULL AND S.SUPERVISOR IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(supervisors)))))
                AND (classes IS NULL OR LOWER(E.EMPL_CLASS) IN (SELECT LOWER(COLUMN_VALUE) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classes))))
                --AND (status IS NULL OR (CASE WHEN EE.EMPL_ID IS NULL THEN CASE WHEN EMPL_STATUS  = 'ACT' THEN 1 ELSE 2 END ELSE EE.STATUS END) IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(status))))                
                AND (CASE WHEN EE.EMPL_ID IS NULL THEN CASE WHEN EMPL_STATUS  = 'ACT' THEN 1 ELSE 2 END ELSE EE.STATUS END) IN (1,3) -- Active = 1 and Locked = 3
        ORDER BY CASE WHEN sortDirection = 'asc' THEN
                     CASE WHEN sortColumn = 'annexno' THEN LOWER(NVL(TRIM(E.ANNEX), ' '))
                          WHEN sortColumn = 'departmentname' THEN LOWER(NVL(TRIM(E.DEP_DESC), ' '))
                          WHEN sortColumn = 'employeeid' THEN LOWER(NVL(TRIM(E.EMPL_ID), ' '))
                          WHEN sortColumn = 'employeename' THEN LOWER(NVL(TRIM(E.USR_FULLNAME), ' '))
                          WHEN sortColumn = 'plcfullname' THEN LOWER(NVL(TRIM(E.PLC_CODEDESC), ' '))
                          WHEN sortColumn = 'supervisorname' THEN LOWER(NVL(TRIM(S.SUP_LAST_NAME || ', ' || S.SUP_FIRST_NAME), ' '))
                          WHEN sortColumn = 'class' THEN LOWER(NVL(TRIM(E.EMPL_CLASS), ' '))
                          WHEN sortColumn = 'statusid' THEN LOWER(TRIM(CASE WHEN EE.EMPL_ID IS NULL THEN CASE WHEN EMPL_STATUS  = 'ACT' THEN 1 ELSE 2 END ELSE EE.STATUS END))
                          ELSE LOWER(TRIM(E.USR_FULLNAME))
                     END
               END ASC,               
               CASE WHEN sortDirection = 'desc' THEN
                     CASE WHEN sortColumn = 'annexno' THEN LOWER(NVL(TRIM(E.ANNEX), ' '))
                          WHEN sortColumn = 'departmentname' THEN LOWER(NVL(TRIM(E.DEP_DESC), ' '))
                          WHEN sortColumn = 'employeeid' THEN LOWER(NVL(TRIM(E.EMPL_ID), ' '))
                          WHEN sortColumn = 'employeename' THEN LOWER(NVL(TRIM(E.USR_FULLNAME), ' '))
                          WHEN sortColumn = 'plcfullname' THEN LOWER(NVL(TRIM(E.PLC_CODEDESC), ' '))
                          WHEN sortColumn = 'supervisorname' THEN LOWER(NVL(TRIM(S.SUP_LAST_NAME || ', ' || S.SUP_FIRST_NAME), ' '))
                          WHEN sortColumn = 'class' THEN LOWER(NVL(TRIM(E.EMPL_CLASS), ' '))
                          WHEN sortColumn = 'statusid' THEN LOWER(TRIM(CASE WHEN EE.EMPL_ID IS NULL THEN CASE WHEN EMPL_STATUS  = 'ACT' THEN 1 ELSE 2 END ELSE EE.STATUS END))
                     END
               END DESC               
         OFFSET (pageindex * totalPageSize) ROWS FETCH NEXT totalPageSize ROWS ONLY;         
END get_Employees;

PROCEDURE get_Employee_By_Id(cvEmployees OUT EmployeesCursor, employeeId IN varchar2)
IS
BEGIN
    OPEN cvEmployees FOR
        SELECT E.EMPL_ID, UPPER(E.USR_FULLNAME) AS EMPL_NAME, E.ANX_KEY, E.ANNEX AS ANX_NO, E.ANX_DEP AS ANX_NAME, E.DEP_KEY, E.DEP_DESC AS DEP_NAME,
                E.PLC_KEY AS PLC_KEY, E.PLC_CODE, E.PLC_CODEDESC AS PLC_NAME, SUPERVISOR AS SPVR_KEY , CASE WHEN S.SUPERVISOR IS NOT NULL THEN S.SUP_LAST_NAME || ', ' || S.SUP_FIRST_NAME ELSE '' END AS SPVR_NAME,
                EMPL_CLASS, CASE WHEN EE.EMPL_ID IS NULL THEN CASE WHEN EMPL_STATUS  = 'ACT' THEN 1 ELSE 2 END ELSE EE.STATUS END AS EMPL_STATUS, CASE WHEN EE.EMPL_ID IS NOT NULL THEN 'Y' ELSE 'N' END AS EMPL_REGISTER, 
                COALESCE(EE.Email, E.EMAIL_ID) AS EMAIL, EE.PHONE_NUMBER AS CONTACT, E.ORIG_HIRE_DT AS ORIGINAL_HIRE_DATE, E.ORG_NAME,
                SECONDARY_EMAIL, NVL(EE.SECONDARY_EMAIL_NOTIFY, 'N') AS SECONDARY_EMAIL_NOTIFY
        FROM TRACKING.V_ALL_EMPL_DATA E 
            LEFT JOIN EMPL_SUPERVISOR S ON E.EMPL_ID = S.EMPLOYEE
            LEFT JOIN EPORTAL.EMPLOYEES EE ON E.EMPL_ID = EE.EMPL_ID            
        WHERE E.EMPL_ID = employeeId;         
END get_Employee_By_Id;

PROCEDURE GET_EMPLOYEE_CURRENT_RECORD(cvEMPLOYEECURRENTRECORD OUT EMPLOYEECURRENTRECORD, employeeid IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER, courseCodes IN VARCHAR2, courseNames IN VARCHAR2,classificationIds IN VARCHAR2,providerIds IN VARCHAR2,annexes IN VARCHAR2, departments IN VARCHAR2, plcs IN VARCHAR2, completionStartDate IN TIMESTAMP,completionEndDate IN TIMESTAMP,expirationStartDate IN TIMESTAMP,expirationEndDate IN TIMESTAMP, frequencyIds IN VARCHAR2,requiredtrainings IN VARCHAR2, totalRecord OUT NUMBER)
IS 
totalPageSize NUMBER;
BEGIN          
     SELECT COUNT(*) INTO totalRecord FROM TRACKING.V_EMP_TRAINING_RECORDS r
     WHERE EMP_KEY = employeeid --AND TRUNC(NVL(CRS_EXPDATE, CRS_COMPDATE)) >= TRUNC(SYSDATE)
            AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE lower('%' || searchKey || '%')) OR (LOWER(CRS_DESC) LIKE LOWER('%' || searchKey || '%')))
            AND (courseCodes IS NULL OR courseCodes = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseCodes))))
            AND (courseNames IS NULL OR courseNames = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseNames))))
            AND (classificationIds IS NULL OR CRS_CLASSIFICATION_ID IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classificationIds))))
            AND (providerIds IS NULL OR PRV_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providerIds))))
            AND (annexes IS NULL OR ANX_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(annexes))))
            AND (departments IS NULL OR DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departments))))
            AND (plcs IS NULL OR PLC_CODE IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(plcs))))
		    AND (completionStartDate IS NULL OR TRUNC(CRS_COMPDATE)>= TRUNC(completionStartDate)) AND (completionEndDate IS NULL OR TRUNC(CRS_COMPDATE) <= TRUNC(completionEndDate))
            AND (expirationStartDate IS NULL OR (CRS_EXPDATE IS NOT NULL AND TRUNC(CRS_EXPDATE) >= TRUNC(expirationStartDate)))
            AND (expirationEndDate IS NULL OR (CRS_EXPDATE IS NOT NULL AND TRUNC(CRS_EXPDATE) <= TRUNC(expirationEndDate))) 
		    AND (requiredtrainings  IS NULL OR R.REQUIRED_TRAINING IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(requiredtrainings))))
            AND (frequencyIds  IS NULL OR FREQUENCY_ID IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(frequencyIds))));

    IF pagesize=0 THEN
        totalPageSize:= totalRecord;
    ELSE
        totalPageSize:= pageSize;
    END IF;     

    OPEN cvEMPLOYEECURRENTRECORD FOR
      SELECT ECR_KEY, EMP_KEY EMPL_ID, CRS_KEY, CRS_CODE, CRS_DESC CRS_DESCRIPTION, CRS_CLASSIFICATION_ID, CRS_CLASSIFICATION, PROVIDER, CRS_LOCATION, NVL(ANX_KEY, ' ') AS ANX_KEY,
            NVL(ANX_NO, ' ') ANX_NO, DEP_KEY, DEP_DESCRIPTION, PLC_CODE, TRUNC(CRS_COMPDATE) CRS_COMPLETIONDATE, CRS_EXPDATE CRS_EXPIRATIONDATE, FIL_KEY, FIL_NAME, FIL_PATH,
            FREQUENCY, FREQUENCY_ID, PRV_KEY, R.REQUIRED_TRAINING REQUIRED_TRAINING, ECR_CREATED AS CREATED_DATE, CRS_ATTACHMENTS, VLL_VALUE_FREQ
            FROM TRACKING.V_EMP_TRAINING_RECORDS r
		WHERE 
            EMP_KEY = employeeid --AND TRUNC(NVL(CRS_EXPIRATIONDATE, CRS_COMPLETIONDATE)) >= TRUNC(SYSDATE)
            AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE lower('%' || searchKey || '%')) OR (LOWER(CRS_DESC) LIKE LOWER('%' || searchKey || '%')))
            AND (courseCodes IS NULL OR courseCodes = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseCodes))))
            AND (courseNames IS NULL OR courseNames = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseNames))))
            AND (classificationIds IS NULL OR CRS_CLASSIFICATION_ID IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classificationIds))))
            AND (providerIds IS NULL OR PRV_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providerIds))))
            AND (annexes IS NULL OR ANX_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(annexes))))
            AND (departments IS NULL OR DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departments))))
            AND (plcs IS NULL OR PLC_CODE IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(plcs))))
		    AND (completionStartDate IS NULL OR TRUNC(CRS_COMPDATE)>= TRUNC(completionStartDate)) AND (completionEndDate IS NULL OR TRUNC(CRS_COMPDATE) <= TRUNC(completionEndDate))
            AND (expirationStartDate IS NULL OR (CRS_EXPDATE IS NOT NULL AND TRUNC(CRS_EXPDATE) >= TRUNC(expirationStartDate)))
            AND (expirationEndDate IS NULL OR (CRS_EXPDATE IS NOT NULL AND TRUNC(CRS_EXPDATE) <= TRUNC(expirationEndDate))) 
		    AND (requiredtrainings  IS NULL OR REQUIRED_TRAINING IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(requiredtrainings)))) 
            AND (frequencyIds  IS NULL OR FREQUENCY_ID IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(frequencyIds))))
            ORDER BY CASE WHEN sortDirection = 'asc' THEN
                     CASE WHEN sortColumn = 'code' THEN LOWER(NVL(TRIM(CRS_CODE), ' '))
                          WHEN sortColumn = 'name' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' '))
                          WHEN sortColumn = 'classification' THEN LOWER(NVL(TRIM(CRS_CLASSIFICATION), ' '))
                          WHEN sortColumn = 'provider' THEN LOWER(NVL(TRIM(PROVIDER), ' '))
                          WHEN sortColumn = 'annexno' THEN LOWER(NVL(TRIM(ANX_NO), ' '))
                          WHEN sortColumn = 'departmentname'THEN LOWER(NVL(TRIM(DEP_DESCRIPTION), ' '))
                          WHEN sortColumn = 'plccode' THEN LOWER(NVL(TRIM(PLC_CODE), ' '))
                          WHEN sortColumn = 'frequency' THEN LOWER(NVL(TRIM(FREQUENCY), ' '))
                          WHEN sortColumn = 'requiredtraining' THEN LOWER(NVL(TRIM(REQUIRED_TRAINING), ' '))
                          ELSE NULL
                     END
               END ASC,
               CASE WHEN sortDirection = 'asc' THEN
                   CASE WHEN sortColumn = 'completiondate' THEN to_timestamp(to_char(CRS_COMPDATE,'YYYY-MM-DD'), 'YYYY-MM-DD') 
                        WHEN sortColumn = 'expirationdate' THEN to_timestamp(nvl(to_char(CRS_EXPDATE,'YYYY-MM-DD'), '0001-01-01'), 'YYYY-MM-DD') 
                   ELSE NULL  
                   END
               END ASC,
               CASE WHEN sortDirection = 'desc' THEN
                     CASE WHEN sortColumn = 'code' THEN LOWER(NVL(TRIM(CRS_CODE), ' '))
                          WHEN sortColumn = 'name' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' '))
                          WHEN sortColumn = 'classification' THEN LOWER(NVL(TRIM(CRS_CLASSIFICATION), ' '))
                          WHEN sortColumn = 'provider' THEN LOWER(NVL(TRIM(PROVIDER), ' '))
                          WHEN sortColumn = 'annexno' THEN LOWER(NVL(TRIM(ANX_NO), ' '))
                          WHEN sortColumn = 'departmentname'THEN LOWER(NVL(TRIM(DEP_DESCRIPTION), ' '))
                          WHEN sortColumn = 'plccode' THEN LOWER(NVL(TRIM(PLC_CODE), ' '))
                          WHEN sortColumn = 'frequency' THEN LOWER(NVL(TRIM(FREQUENCY), ' '))
                          WHEN sortColumn = 'requiredtraining' THEN LOWER(NVL(TRIM(REQUIRED_TRAINING), ' '))
                          ELSE NULL
                     END
                END DESC,
                CASE WHEN sortDirection = 'desc' THEN
                    CASE WHEN sortColumn = 'completiondate' THEN to_timestamp(to_char(CRS_COMPDATE,'YYYY-MM-DD'), 'YYYY-MM-DD') 
                         WHEN sortColumn = 'expirationdate' THEN to_timestamp(nvl(to_char(CRS_EXPDATE,'YYYY-MM-DD'), '0001-01-01'), 'YYYY-MM-DD')  
                    ELSE NULL 
                    END
                END DESC
        OFFSET (pageIndex * totalPageSize) ROWS FETCH NEXT totalPageSize ROWS ONLY;

END GET_EMPLOYEE_CURRENT_RECORD;

PROCEDURE GET_EMPLOYEE_CURRENT_RECORD_FILTER(employeeid IN VARCHAR2, cvEmployeeRecordFilters OUT EMPLOYEECURRENTRECORDFILTER)
IS BEGIN
    OPEN cvEmployeeRecordFilters FOR

        SELECT DISTINCT V.CRS_KEY AS Id,  V.CRS_CODE AS Value,  V.CRS_DESC AS Value2, 'COURSE' AS Type FROM V_EMP_TRAINING_RECORDS V
        WHERE V.EMP_KEY=employeeid AND CRS_CODE IS NOT NULL

        UNION

        SELECT DISTINCT NVL(V.CRS_CLASSIFICATION_ID, VL.VLL_KEY) AS Id,  V.CRS_CLASSIFICATION AS Value,  '' AS Value2, 'CLASSIFICATION' AS Type FROM V_EMP_TRAINING_RECORDS_ARC V
            INNER JOIN VALUELIST VL ON V.CRS_CLASSIFICATION = VL.VLL_TYPE
        WHERE V.EMP_KEY=employeeid AND CRS_CLASSIFICATION IS NOT NULL

        UNION

        SELECT DISTINCT V.PRV_KEY AS Id,  V.PROVIDER AS Value,  '' AS Value2, 'PROVIDER' AS Type FROM V_EMP_TRAINING_RECORDS V
        WHERE V.EMP_KEY=employeeid  AND V.PROVIDER IS NOT NULL

        UNION                 

        SELECT DISTINCT V.ANX_KEY AS Id,  V.ANX_NO AS Value,  '' AS Value2, 'ANNEX' AS Type FROM V_EMP_TRAINING_RECORDS V
        WHERE V.EMP_KEY=employeeid AND ANX_NO IS NOT NULL

        UNION

        SELECT DISTINCT V.DEP_KEY AS Id,  V.DEP_DESCRIPTION AS Value,  '' AS Value2, 'DEPARTMENT' AS Type FROM V_EMP_TRAINING_RECORDS V
        WHERE V.EMP_KEY=employeeid AND DEP_DESCRIPTION IS NOT NULL    

        UNION

        SELECT DISTINCT V.PLC_CODE AS Id,  V.PLC_CODE AS Value,  '' AS Value2, 'PLC' AS Type FROM V_EMP_TRAINING_RECORDS V
        WHERE V.EMP_KEY=employeeid AND v.PLC_CODE IS NOT NULL  

        UNION

        SELECT DISTINCT V.FREQUENCY_ID AS Id,  V.FREQUENCY AS Value,  '' AS Value2, 'FREQUENCY' AS Type FROM V_EMP_TRAINING_RECORDS V
        WHERE V.EMP_KEY=employeeid AND v.FREQUENCY IS NOT NULL; 
END GET_EMPLOYEE_CURRENT_RECORD_FILTER;

PROCEDURE GET_EMPLOYEE_ARCHIVED_RECORD(cvEMPLOYEEARCHIVEDRECORD OUT EMPLOYEEARCHIVEDRECORD, employeeid IN VARCHAR2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER, courseCodes IN VARCHAR2, courseNames IN VARCHAR2,classificationIds IN VARCHAR2,providerIds IN VARCHAR2,annexes IN VARCHAR2, departments IN VARCHAR2, plcs IN VARCHAR2, completionStartDate IN TIMESTAMP,completionEndDate IN TIMESTAMP,expirationStartDate IN TIMESTAMP,expirationEndDate IN TIMESTAMP, frequencyIds IN VARCHAR2,requiredtrainings IN VARCHAR2, totalRecord OUT NUMBER)
IS 
totalPageSize NUMBER;
BEGIN         
     SELECT COUNT(*) INTO totalRecord FROM TRACKING.V_EMP_TRAINING_RECORDS_ARC r
     WHERE EMP_KEY = employeeid
            AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE lower('%' || searchKey || '%')) OR (LOWER(CRS_DESC) LIKE LOWER('%' || searchKey || '%')))
            AND (courseCodes IS NULL OR courseCodes = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseCodes))))
            AND (courseNames IS NULL OR courseNames = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseNames))))
            AND (classificationIds IS NULL OR CRS_CLASSIFICATION_ID IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classificationIds))))
            AND (providerIds IS NULL OR PRV_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providerIds))))
            AND (annexes IS NULL OR ANX_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(annexes))))
            AND (departments IS NULL OR DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departments))))
            AND (plcs IS NULL OR PLC_CODE IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(plcs))))
		    AND (completionStartDate IS NULL OR TRUNC(CRS_COMPDATE)>= TRUNC(completionStartDate)) AND (completionEndDate IS NULL OR TRUNC(CRS_COMPDATE) <= TRUNC(completionEndDate))
            AND (expirationStartDate IS NULL OR (CRS_EXPDATE IS NOT NULL AND TRUNC(CRS_EXPDATE)>= TRUNC(expirationStartDate)))
            AND (expirationEndDate IS NULL OR (CRS_EXPDATE IS NOT NULL AND TRUNC(CRS_EXPDATE) <= TRUNC(expirationEndDate))) 
		    AND (requiredtrainings  IS NULL OR R.REQUIRED_TRAINING IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(requiredtrainings))))
            AND (frequencyIds  IS NULL OR FREQUENCY_ID IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(frequencyIds))));

    IF pagesize=0 THEN
        totalPageSize:= totalRecord;
    ELSE
        totalPageSize:= pageSize;
    END IF;     

    OPEN cvEMPLOYEEARCHIVEDRECORD FOR      
      SELECT ECR_KEY, EMP_KEY EMPL_ID, CRS_KEY, CRS_CODE, CRS_DESC CRS_DESCRIPTION, CRS_CLASSIFICATION_ID, CRS_CLASSIFICATION,  PROVIDER, CRS_LOCATION, NVL(ANX_KEY, ' ') AS ANX_KEY, NVL(ANX_NO, ' ') ANX_NO,
            DEP_KEY, DEP_DESCRIPTION, PLC_CODE, TRUNC(CRS_COMPDATE) CRS_COMPLETIONDATE, CRS_EXPDATE CRS_EXPIRATIONDATE, CRS_EXPDATE Expiration_Date, FIL_KEY, FIL_NAME, FIL_PATH, FREQUENCY, FREQUENCY_ID,
            PRV_KEY, R.REQUIRED_TRAINING REQUIRED_TRAINING, ECR_CREATED AS CREATED_DATE, CRS_ATTACHMENTS, VLL_VALUE_FREQ
            FROM TRACKING.V_EMP_TRAINING_RECORDS_ARC r
		WHERE 
            EMP_KEY = employeeid
            AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE lower('%' || searchKey || '%')) OR (LOWER(CRS_DESC) LIKE LOWER('%' || searchKey || '%')))
            AND (courseCodes IS NULL OR courseCodes = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseCodes))))
            AND (courseNames IS NULL OR courseNames = '' OR LOWER(TRIM(CRS_KEY)) IN (SELECT lower(TRIM(COLUMN_VALUE)) FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(courseNames))))
            AND (classificationIds IS NULL OR CRS_CLASSIFICATION_ID IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(classificationIds))))
            AND (providerIds IS NULL OR PRV_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(providerIds))))
            AND (annexes IS NULL OR ANX_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(annexes))))
            AND (departments IS NULL OR DEP_KEY IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(departments))))
            AND (plcs IS NULL OR PLC_CODE IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(plcs))))
		    AND (completionStartDate IS NULL OR TRUNC(CRS_COMPDATE)>= TRUNC(completionStartDate)) AND (completionEndDate IS NULL OR TRUNC(CRS_COMPDATE) <= TRUNC(completionEndDate))
            AND (expirationStartDate IS NULL OR (CRS_EXPDATE IS NOT NULL AND TRUNC(CRS_EXPDATE)>= TRUNC(expirationStartDate)))
            AND (expirationEndDate IS NULL OR (CRS_EXPDATE IS NOT NULL AND TRUNC(CRS_EXPDATE) <= TRUNC(expirationEndDate))) 
		    AND (requiredtrainings  IS NULL OR REQUIRED_TRAINING IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(requiredtrainings)))) 
            AND (frequencyIds  IS NULL OR FREQUENCY_ID IN (SELECT COLUMN_VALUE FROM TABLE (COMMON_UTILITIES.GET_TABLE_COMMASEPRATEDVALUE(frequencyIds))))
            ORDER BY CASE WHEN sortDirection = 'asc' THEN
                     CASE WHEN sortColumn = 'code' THEN LOWER(NVL(TRIM(CRS_CODE), ' '))
                          WHEN sortColumn = 'name' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' '))
                          WHEN sortColumn = 'classification' THEN LOWER(NVL(TRIM(CRS_CLASSIFICATION), ' '))
                          WHEN sortColumn = 'provider' THEN LOWER(NVL(TRIM(PROVIDER), ' '))
                          WHEN sortColumn = 'annexno' THEN LOWER(NVL(TRIM(ANX_NO), ' '))
                          WHEN sortColumn = 'departmentname'THEN LOWER(NVL(TRIM(DEP_DESCRIPTION), ' '))
                          WHEN sortColumn = 'plccode' THEN LOWER(NVL(TRIM(PLC_CODE), ' '))
                          WHEN sortColumn = 'frequency' THEN LOWER(NVL(TRIM(FREQUENCY), ' '))
                          WHEN sortColumn = 'requiredtraining' THEN LOWER(NVL(TRIM(REQUIRED_TRAINING), ' '))
                          ELSE NULL
                     END
               END ASC,
               CASE WHEN sortDirection = 'asc' THEN
                   CASE WHEN sortColumn = 'completiondate' THEN to_timestamp(to_char(CRS_COMPDATE,'YYYY-MM-DD'), 'YYYY-MM-DD') 
                        WHEN sortColumn = 'expirationdate'  THEN to_timestamp(nvl(to_char(CRS_EXPDATE,'YYYY-MM-DD'), '0001-01-01'), 'YYYY-MM-DD')  
                   ELSE NULL  
                   END
               END ASC,
               CASE WHEN sortDirection = 'desc' THEN
                     CASE WHEN sortColumn = 'code' THEN LOWER(NVL(TRIM(CRS_CODE), ' '))
                          WHEN sortColumn = 'name' THEN LOWER(NVL(TRIM(CRS_DESCRIPTION), ' '))
                          WHEN sortColumn = 'classification' THEN LOWER(NVL(TRIM(CRS_CLASSIFICATION), ' '))
                          WHEN sortColumn = 'provider' THEN LOWER(NVL(TRIM(PROVIDER), ' '))
                          WHEN sortColumn = 'annexno' THEN LOWER(NVL(TRIM(ANX_NO), ' '))
                          WHEN sortColumn = 'departmentname'THEN LOWER(NVL(TRIM(DEP_DESCRIPTION), ' '))
                          WHEN sortColumn = 'plccode' THEN LOWER(NVL(TRIM(PLC_CODE), ' '))
                          WHEN sortColumn = 'frequency' THEN LOWER(NVL(TRIM(FREQUENCY), ' '))
                          WHEN sortColumn = 'requiredtraining' THEN LOWER(NVL(TRIM(REQUIRED_TRAINING), ' '))
                          ELSE NULL
                     END
                END DESC,
                CASE WHEN sortDirection = 'desc' THEN
                    CASE WHEN sortColumn = 'completiondate' THEN to_timestamp(to_char(CRS_COMPDATE,'YYYY-MM-DD'), 'YYYY-MM-DD') 
                         WHEN sortColumn = 'expirationdate' THEN to_timestamp(nvl(to_char(CRS_EXPDATE,'YYYY-MM-DD'), '0001-01-01'), 'YYYY-MM-DD')  
                    ELSE NULL 
                    END
                END DESC
        OFFSET (pageIndex * totalPageSize) ROWS FETCH NEXT totalPageSize ROWS ONLY;

END GET_EMPLOYEE_ARCHIVED_RECORD;

PROCEDURE GET_EMPLOYEE_ARCHIVED_RECORD_FILTER(employeeid IN VARCHAR2, cvEMPLOYEEARCHIVEDRECORD OUT EMPLOYEEARCHIVEDRECORD)
IS BEGIN
    OPEN cvEMPLOYEEARCHIVEDRECORD FOR

        SELECT DISTINCT V.CRS_KEY AS Id,  V.CRS_CODE AS Value,  V.CRS_DESC AS Value2, 'COURSE' AS Type FROM V_EMP_TRAINING_RECORDS_ARC V
        WHERE V.EMP_KEY=employeeid AND V.CRS_CODE IS NOT NULL

        UNION

        SELECT DISTINCT NVL(V.CRS_CLASSIFICATION_ID, VL.VLL_KEY) AS Id,  V.CRS_CLASSIFICATION AS Value,  '' AS Value2, 'CLASSIFICATION' AS Type FROM V_EMP_TRAINING_RECORDS_ARC V
            INNER JOIN VALUELIST VL ON V.CRS_CLASSIFICATION = VL.VLL_TYPE
        WHERE V.EMP_KEY=employeeid AND V.CRS_CLASSIFICATION IS NOT NULL 

        UNION

        SELECT DISTINCT V.PRV_KEY AS Id,  V.PROVIDER AS Value,  '' AS Value2, 'PROVIDER' AS Type FROM V_EMP_TRAINING_RECORDS_ARC V
        WHERE V.EMP_KEY=employeeid AND V.PROVIDER IS NOT NULL 

        UNION                 

        SELECT DISTINCT V.ANX_KEY AS Id,  V.ANX_NO AS Value,  '' AS Value2, 'ANNEX' AS Type FROM V_EMP_TRAINING_RECORDS_ARC V
        WHERE V.EMP_KEY=employeeid AND ANX_NO IS NOT NULL 

        UNION

        SELECT DISTINCT V.DEP_KEY AS Id,  V.DEP_DESCRIPTION AS Value,  '' AS Value2, 'DEPARTMENT' AS Type FROM V_EMP_TRAINING_RECORDS_ARC V
        WHERE V.EMP_KEY=employeeid AND DEP_DESCRIPTION IS NOT NULL 

        UNION

        SELECT DISTINCT V.PLC_CODE AS Id,  V.PLC_CODE AS Value,  '' AS Value2, 'PLC' AS Type FROM V_EMP_TRAINING_RECORDS_ARC V
        WHERE V.EMP_KEY=employeeid AND v.PLC_CODE IS NOT NULL 

        UNION

        SELECT DISTINCT V.FREQUENCY_ID AS Id,  V.FREQUENCY AS Value,  '' AS Value2, 'FREQUENCY' AS Type FROM V_EMP_TRAINING_RECORDS_ARC V
        WHERE V.EMP_KEY=employeeid AND v.FREQUENCY IS NOT NULL;
END GET_EMPLOYEE_ARCHIVED_RECORD_FILTER;

PROCEDURE DELETE_EMP_CURRENT_ARCHIVED_RECORD(recKey IN VARCHAR2, userId IN VARCHAR2)
IS
BEGIN

    IF SUBSTR(recKey,0,3) = 'ECR' THEN 
        INSERT INTO TRACKING.REC_EMP_COURSE_RECORD (ECR_KEY, EMP_KEY, CRS_KEY, CRS_SCHEDDATE, CRS_COMPDATE, CRS_EXPDATE, PLC_KEY,
            ECR_CREATED, ECR_CREATEDBY, ECR_MODIFIED, ECR_MODIFIEDBY, CRS_LOCATION, ANX_KEY, ECR_ACTIVE, DELETED, DELETEDBY) 
        (SELECT ECR_KEY, EMP_KEY, CRS_KEY, CRS_SCHEDDATE, CRS_COMPDATE, CRS_EXPDATE, PLC_KEY,
            ECR_CREATED, ECR_CREATEDBY, ECR_MODIFIED, ECR_MODIFIEDBY, CRS_LOCATION, ANX_KEY, ECR_ACTIVE, SYSDATE, userId
        FROM TRACKING.V_EMP_COURSE_RECORD WHERE ECR_KEY = recKey);  

        DELETE FROM TRACKING.EMP_COURSE_RECORD WHERE ECR_KEY = recKey;

    ELSE
        INSERT INTO TRACKING.REC_EMP_CERT_LICENSE (SELECT ECL_KEY, EMP_KEY, CLC_KEY, ANX_KEY, DEP_KEY, PLC_KEY,
            CLC_COMPDATE, CLC_EXPDATE, ECL_CREATED, ECL_CREATEDBY, ECL_MODIFIED, ECL_MODIFIEDBY, ECL_ACTIVE, SYSDATE, userId
        FROM TRACKING.V_EMP_CERT_LICENSE WHERE ECL_KEY = recKey);                                           

        DELETE FROM TRACKING.EMP_CERT_LICENSE WHERE ECL_KEY = recKey;
    END IF;

    COMMIT;

END DELETE_EMP_CURRENT_ARCHIVED_RECORD;

PROCEDURE GET_EMPLOYEE_CURRENT_RECORD_BYID(cvEMPLOYEECURRENTARCHIVEDRECORD OUT EMPLOYEECURRENTARCHIVEDRECORD, recKey IN varchar2)
IS
employeeId VARCHAR2(512);
employeeName VARCHAR2(512);
BEGIN

    SELECT EMP_KEY INTO employeeId FROM TRACKING.V_EMP_TRAINING_RECORDS WHERE ECR_KEY = recKey;
    SELECT USR_FULLNAME INTO employeeName FROM TRACKING.V_ALL_EMPL_DATA WHERE EMPL_ID = employeeId;

    OPEN cvEMPLOYEECURRENTARCHIVEDRECORD FOR
    SELECT ECR_KEY, EMP_KEY EMPL_ID, CRS_KEY, CRS_CODE, CRS_DESC CRS_DESCRIPTION, CRS_LOCATION, TRUNC(CRS_COMPDATE) CRS_COMPLETIONDATE, crs_expdate CRS_EXPIRATIONDATE, crs_expdate Expiration_Date, FIL_KEY,
        FREQUENCY, FREQUENCY_ID, ECR_CREATED AS CREATED_DATE, employeeName as EMPLOYEE_NAME
    FROM TRACKING.V_EMP_TRAINING_RECORDS r where ECR_KEY = recKey;
END GET_EMPLOYEE_CURRENT_RECORD_BYID;

PROCEDURE GET_EMPLOYEE_ARCHIVED_RECORD_BYID(cvEMPLOYEECURRENTARCHIVEDRECORD OUT EMPLOYEECURRENTARCHIVEDRECORD, recKey IN varchar2)
IS
employeeId VARCHAR2(512);
employeeName VARCHAR2(512);
BEGIN

    SELECT EMP_KEY INTO employeeId FROM TRACKING.V_EMP_TRAINING_RECORDS_ARC WHERE ECR_KEY = recKey;
    SELECT USR_FULLNAME INTO employeeName FROM TRACKING.V_ALL_EMPL_DATA WHERE EMPL_ID = employeeId;

    OPEN cvEMPLOYEECURRENTARCHIVEDRECORD FOR
    SELECT ECR_KEY, EMP_KEY EMPL_ID,  CRS_KEY, CRS_CODE,CRS_DESC CRS_DESCRIPTION, CRS_LOCATION, TRUNC(CRS_COMPDATE) CRS_COMPLETIONDATE, crs_expdate CRS_EXPIRATIONDATE, crs_expdate Expiration_Date, FIL_KEY,
        FREQUENCY ,FREQUENCY_ID,ECR_CREATED AS CREATED_DATE, employeeName as EMPLOYEE_NAME
    FROM TRACKING.V_EMP_TRAINING_RECORDS_ARC r where ECR_KEY = recKey;
END GET_EMPLOYEE_ARCHIVED_RECORD_BYID;

PROCEDURE get_Employee_Training_Schedule(cvEmployees OUT EmployeesCursor, employeeId IN varchar2, searchKey IN VARCHAR2, sortColumn IN VARCHAR2, sortDirection IN VARCHAR2, pageIndex IN NUMBER, pageSize IN NUMBER, totalRecord OUT NUMBER)
IS 
totalPageSize number;
BEGIN
    SELECT COUNT(*) into totalRecord FROM TRACKING.V_EMP_TRN_ROSTER 
    WHERE ROS_STATUS='VLL18' AND EMPL_ID = employeeId --SCHEDULE
          AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE  LOWER('%' || searchKey || '%')) OR (LOWER(CRS_DESC) LIKE  LOWER('%' || searchKey || '%')) 
               OR (LOWER(CRS_CLASSIFICATION) LIKE  LOWER('%' || searchKey || '%')) OR (LOWER(MANDATORY) LIKE  LOWER('%' || searchKey || '%')));

    IF pagesize = 0 THEN
        totalPageSize:= totalRecord;
    ELSE
        totalPageSize:= pageSize;
    END IF; 

    OPEN cvEmployees FOR
    SELECT ROS_KEY, EMPL_ID, CRS_KEY, CRS_DESC AS CRS_FULL_DESC, CRS_CODE,CRS_DESCRIPTION AS CRS_DESC, CRS_CLASSIFICATION_ID, CRS_CLASSIFICATION, CSC_LOCATION, CSC_DATE,to_char(CSC_DATE_TIME, 'MM/DD/YYYY HH24:MI') AS CSC_DATE_TIME, MANDATORY, CSC_KEY
        FROM TRACKING.V_EMP_TRN_ROSTER
    WHERE ROS_STATUS='VLL18' AND EMPL_ID = employeeId
          AND (searchKey IS NULL OR searchKey = '' OR (LOWER(CRS_CODE) LIKE  LOWER('%' || searchKey || '%')) OR (LOWER(CRS_DESC) LIKE  LOWER('%' || searchKey || '%')) 
               OR (LOWER(CRS_CLASSIFICATION) LIKE  LOWER('%' || searchKey || '%')) OR (LOWER(MANDATORY) LIKE  LOWER('%' || searchKey || '%')))
        ORDER BY CSC_DATE_TIME DESC
        /*CASE WHEN sortDirection = 'asc' THEN
            CASE WHEN sortColumn = 'coursecode' THEN LOWER(NVL(TRIM(CRS_CODE), ' '))
                 WHEN sortColumn = 'coursename' THEN LOWER(NVL(TRIM(CRS_DESC), ' '))
                 WHEN sortColumn = 'courseclassification' THEN LOWER(NVL(TRIM(CRS_CLASSIFICATION), ' '))                 
                 WHEN sortColumn = 'requirements' THEN LOWER(NVL(TRIM(MANDATORY), ' '))
                 ELSE ''
            END
        END ASC,
        CASE WHEN sortDirection = 'asc' THEN
                CASE WHEN sortColumn = 'scheduledate' THEN CSC_DATE_TIME 
                   ELSE NULL 
                END
        END ASC,
        CASE WHEN sortDirection = 'desc' THEN
            CASE WHEN sortColumn = 'coursecode' THEN LOWER(NVL(TRIM(CRS_CODE), ' '))
                 WHEN sortColumn = 'coursename' THEN LOWER(NVL(TRIM(CRS_DESC), ' '))
                 WHEN sortColumn = 'courseclassification' THEN LOWER(NVL(TRIM(CRS_CLASSIFICATION), ' '))                 
                 WHEN sortColumn = 'requirements' THEN LOWER(NVL(TRIM(MANDATORY), ' '))
                 ELSE '' 
            END
        END DESC,
        CASE WHEN sortDirection = 'desc' THEN
                CASE WHEN sortColumn = 'scheduledate' THEN CSC_DATE_TIME
                   ELSE NULL 
                END
        END DESC*/
    OFFSET (pageindex * totalPageSize) ROWS FETCH NEXT totalPageSize ROWS ONLY; 

END get_Employee_Training_Schedule;

END Employee_Utilities;