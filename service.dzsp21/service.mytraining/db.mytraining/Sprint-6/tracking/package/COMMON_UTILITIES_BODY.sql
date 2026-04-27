create or replace PACKAGE BODY          Common_Utilities AS
/******************************************************************************
   NAME:       COMMON_UTILITES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        11/28/2008             1. Created this package body.
******************************************************************************/

/****** ANNEX START **********************************************************/
PROCEDURE GET_ANNEXES(cvANX OUT ANXCURSOR)
IS BEGIN
   OPEN cvANX FOR
           SELECT A.ANX_KEY,
               A.ANX_NO,
               A.ANX_DESCRIPTION,
               A.ANX_NO || ' - ' || ANX_DESCRIPTION AS ANNEX
        FROM DZSP.ANNEX A 
        WHERE A.ANX_KEY <> 'ANX11' and a.anx_active ='Y'
        ORDER BY A.ANX_NO;
END GET_ANNEXES;
/****** ANNEX END** **********************************************************/

/****** DEPARTMENT START *****************************************************/

PROCEDURE GET_DEPTS(cvDEP OUT DEPCURSOR)
IS BEGIN
   OPEN cvDEP FOR
           SELECT A.DEP_KEY,
               A.DEP_DESCRIPTION,
               A.ANX_KEY,
               A.ANX_NO
          FROM DZSP.V_ANNEX_DEPT A
         ORDER BY  A.DEP_DESCRIPTION;
END GET_DEPTS;

PROCEDURE GET_DEPTS(annex IN VARCHAR2, cvDEP OUT DEPCURSOR)
IS BEGIN
   OPEN cvDEP FOR
           SELECT A.DEP_KEY,
               A.DEP_DESCRIPTION,
               A.ANX_KEY,
               A.ANX_NO
        FROM DZSP.V_ANNEX_DEPT A 
        WHERE A.ANX_KEY = annex
        ORDER BY  A.DEP_DESCRIPTION;
END GET_DEPTS;
/****** DEPARTMENT END *******************************************************/

/***** ANNEX - DEPT START ****************************************************/
PROCEDURE get_AnxDep(cvAnxDep OUT AnxDepCursor)
IS BEGIN
   OPEN cvAnxDep FOR
           SELECT ANX_KEY,
               ANX_NO,
               ANX_DESCRIPTION,
               ANX_NAME,
               DEP_KEY,
               DEP_DESCRIPTION,
               ANX_NO || ' / ' || DEP_DESCRIPTION AS ANX_DEP
        FROM   DZSP.V_ANNEX_DEPT
        ORDER  BY ANX_NO, DEP_DESCRIPTION;
END get_AnxDep;

PROCEDURE get_AnxDep(cvAnxDep OUT AnxDepCursor, usrKey in VARCHAR2)
IS 
GRP VARCHAR2(50);
USRCT INT;
BEGIN

SELECT COUNT(*) INTO USRCT FROM TRACKING_ACCTS.USER_GROUP WHERE USR_KEY =USRKEY;

IF USRCT =0 THEN
SELECT GRP_KEY INTO GRP FROM TRACKING_ACCTS.GROUPS WHERE GRP_NAME ='EMPLOYEE';
ELSE
SELECT GRP_KEY INTO GRP FROM TRACKING_ACCTS.USER_GROUP WHERE USR_KEY =USRKEY;
END IF;

   OPEN cvAnxDep FOR
              SELECT ANX_KEY,
               ANX_NO,
               ANX_DESCRIPTION,
               ANX_NAME,
               DEP_KEY,
               DEP_DESCRIPTION,
               ANX_NO || ' / ' || DEP_DESCRIPTION AS ANX_DEP
        FROM   DZSP.V_ANNEX_DEPT
        WHERE DEP_KEY IN (SELECT DISTINCT DEP_KEY FROM TRACKING_ACCTS.V_GROUP_RIGHTS WHERE GRP_KEY = GRP and RIGHTS IN ('WRITE','ADMIN'))
        ORDER  BY ANX_NO, DEP_DESCRIPTION;

        
END get_AnxDep;
/***** ANNEX - DEPT END ******************************************************/

/***** PREFIXES START ****************************************************/
PROCEDURE get_PREFIXES(cvPREFIXES OUT PREFIXESCursor)
IS BEGIN
   OPEN cvPREFIXES FOR
           SELECT PREFIX,
           DEP_KEY,
           ANX_KEY
           FROM tracking.PREFIXES
           ORDER BY PREFIX;
END get_PREFIXES;
/***** PREFIXES END ******************************************************/


/****** PLC START **********************************************************/
PROCEDURE GET_PLC(cvPLC OUT PLCCURSOR)
IS BEGIN
   OPEN cvPLC FOR
        SELECT A.PLC_KEY,
               A.PLC_CODE,
               A.PLC_DESCRIPTION,
               A.PLC_CODE || ' - ' || '(' ||UPPER(B.DEP_DESCRIPTION) || ') ' ||PLC_DESCRIPTION AS DESCRIPTION
        FROM tracking.PLC A, DZSP.DEPARTMENTS B 
        WHERE A.DEP_KEY = B.DEP_KEY
        ORDER BY DESCRIPTION;
END GET_PLC;
/****** PLC END** **********************************************************/

/***** VALUELIST START *******************************************************/
PROCEDURE get_Valuelist(cvValuelist OUT ValuelistCursor)
IS BEGIN
   OPEN cvValuelist FOR
           SELECT VLL_KEY,
               VLL_LISTNAME,
               VLL_VALUE,
               VLL_ACTIVE,
               VLL_DEFAULT,
               VLL_DISPLAY,
               VLL_TYPE,
               VLL_ALTVALUE
        FROM tracking.VALUELIST        
        ORDER BY VLL_VALUE;
END get_Valuelist;
PROCEDURE get_Valuelist(listname IN VARCHAR2, cvValuelist OUT ValuelistCursor)
IS BEGIN
   OPEN cvValuelist FOR
           SELECT VLL_KEY,
               VLL_LISTNAME,
               VLL_VALUE,
               VLL_ACTIVE,
               VLL_DEFAULT,
               VLL_DISPLAY,
               VLL_TYPE,
               VLL_ALTVALUE
        FROM tracking.VALUELIST
        WHERE VLL_LISTNAME = listname
        ORDER BY VLL_VALUE;
END get_Valuelist;

PROCEDURE add_Valuelist(listname IN VARCHAR2, inValue IN VARCHAR2, defaultValue IN VARCHAR2, 
display IN VARCHAR2, inType IN VARCHAR2, altValue IN VARCHAR2)
IS BEGIN
    INSERT INTO tracking.VALUELIST
    (vll_listname, vll_value, vll_active, vll_default, vll_display, vll_type, vll_altvalue) VALUES
    (listname, inValue, 'Y', defaultValue, display, inType, altValue);
END add_Valuelist;
/***** VALUELIST END *********************************************************/

/****** TABS START ***********************************************************/
PROCEDURE get_Tabs(module IN VARCHAR2, cvTabs OUT TabsCursor)
IS BEGIN
   OPEN cvTabs FOR
           SELECT TAB_KEY,
               TAB_TEXT,
               TAB_MODULE,
               TAB_ORDER,
               TAB_PATH
        FROM   tracking.TABS       
        WHERE TAB_MODULE = module
        ORDER BY TAB_ORDER;
END;             
/****** TABS END *************************************************************/

PROCEDURE ADD_NOTIFICATION(puserKey IN VARCHAR2, pmsg IN VARCHAR2, pobjkey IN VARCHAR2, ptype IN VARCHAR2, plocation IN VARCHAR2, pcreatedby IN VARCHAR2, pschedule IN DATE)
IS BEGIN
   INSERT INTO tracking.NOTIFICATIONS (EMPL_ID, NOT_MESSAGE, OBJ_KEY, NOT_TYPE, NOT_LOCATION, NOT_CREATEDBY, NOT_SCHEDULE)
                      VALUES (puserKey, pmsg, pobjkey, ptype, plocation, pcreatedby, pschedule);
   
END ADD_NOTIFICATION;        

------------------------------------------------------------------------------

PROCEDURE GET_NOTIFICATIONMESSAGES(pnotificationMessagesCursor OUT NOTIFICATIONMESSAGESCURSOR)
IS BEGIN
   OPEN pnotificationMessagesCursor FOR
   SELECT VLL_KEY, VLL_VALUE, VLL_TYPE FROM tracking.VALUELIST WHERE UPPER(VLL_LISTNAME) = 'NOTIFYMSG';
   
END GET_NOTIFICATIONMESSAGES;

------------------------------------------------------------------------------
        
PROCEDURE UPLOAD_FILEATTRIBUTES(pfileName IN VARCHAR2, pfileType IN VARCHAR2, pfileSize IN INTEGER, pfileDesc IN VARCHAR2, pobjKey IN VARCHAR2, pfilePath IN VARCHAR2, puserKey IN VARCHAR2, pfileKey OUT VARCHAR2)
IS 
objtype varchar2(5);
BEGIN
objtype := substr(pobjkey, 0,3);
if objtype <>'PLC' then 
   INSERT INTO tracking.FILES (FIL_NAME, FIL_TYPE, FIL_SIZE, FIL_DESCRIPTION, OBJ_KEY, FIL_PATH, FIL_CREATEDBY)
              VALUES (pfileName, pfileType, pfileSize, pfileDesc, pobjKey, pfilePath, puserKey)
           RETURNING FIL_KEY INTO pfileKey;
else 
    insert into TRACKING.JOB_DESCRIPTIONS(JOB_NAME, JOB_TYPE, JOB_SIZE, JOB_DESCRIPTION, JOB_CREATEDBY, JOB_MODIFIEDBY, PLC_KEY, JOB_PATH, JOB_CATEGORY)
        VALUES(pfileName, pfileType,pfileSize, 'NA',puserKey, puserKey, pobjKey,pfilepath , null)
        returning job_path into pfileKey;
        
        end if;
        commit;   
END UPLOAD_FILEATTRIBUTES;

------------------------------------------------------------------------------
        
PROCEDURE GET_INVALIDFILEEXT(pinvalidFileExtCursor OUT INVALIDFILEEXTCURSOR)
IS BEGIN 
   OPEN pinvalidFileExtCursor FOR
   SELECT BFT_KEY, BFT_NAME, BFT_DESCRIPTION FROM DZSP.BLOCKED_FILE_TYPES;
 
END GET_INVALIDFILEEXT;
        
------------------------------------------------------------------------------

PROCEDURE DOWNLOAD_FILE(pfileKey IN VARCHAR2, pdownloadFileCursor OUT DOWNLOADFILECURSOR)
IS BEGIN
   OPEN pdownloadFileCursor FOR
   SELECT FIL_KEY, FIL_NAME, FIL_TYPE, FIL_SIZE, FIL_PATH FROM tracking.FILES WHERE FIL_KEY = pfileKey;
   
END DOWNLOAD_FILE;

------------------------------------------------------------------------------

PROCEDURE GET_FILES(pfilesCursor OUT FILESCURSOR)
IS
BEGIN
OPEN pfilesCursor FOR
     SELECT FIL_KEY, FIL_NAME, FIL_TYPE, FIL_SIZE, FIL_PATH 
       FROM tracking.FILES;
     
END get_Files;

PROCEDURE GET_FILES(pCSCKEY IN VARCHAR, pfilesCursor OUT FILESCURSOR)
IS
BEGIN
OPEN pfilesCursor FOR
     SELECT FIL_KEY, FIL_NAME, FIL_TYPE, FIL_SIZE, FIL_PATH 
       FROM tracking.FILES WHERE OBJ_KEY = pCSCKEY;
     
END get_Files;
------------------------------------------------------------------------------
PROCEDURE DELETE_FILE(pFilKey IN VARCHAR2, pCategory IN VARCHAR2)
IS BEGIN
IF pCategory = 'MAT' THEN 
    DELETE FROM TRACKING.MATERIALS WHERE MAT_KEY = pFILKEY;
    COMMIT;    
ELSIF PCATEGORY = 'JOB' THEN 
    DELETE FROM TRACKING.JOB_DESCRIPTIONS WHERE JOB_KEY = PFILKEY;
    COMMIT;    
ELSIF PCATEGORY = 'FILE' THEN 
    DELETE FROM TRACKING.FILES WHERE FIL_KEY = PFILKEY;
    COMMIT;    
END IF;
           
END;

-----------------------FUNCTION----------------------------------------

FUNCTION GET_TABLE_COMMASEPRATEDVALUE(fieldname VARCHAR2) RETURN SYS.ODCIVARCHAR2LIST PIPELINED AS
BEGIN
 FOR rec IN (
    SELECT REGEXP_SUBSTR(fieldname, '[^,]+', 1, LEVEL) AS substring
    FROM DUAL
    CONNECT BY LEVEL <= LENGTH(fieldname) - LENGTH(REPLACE(fieldname, ',')) + 1
  )
  LOOP
    PIPE ROW (rec.substring);
  END LOOP;
END;

-------------------------------------------------------------   


END Common_Utilities;