create or replace PACKAGE          Common_Utilities AS
/******************************************************************************
   NAME:       COMMON_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        11/28/2008             1. Created this package.
******************************************************************************/


/****** ANNEX START **********************************************************/
TYPE ANNEXRECORD IS RECORD
(
panxKey DZSP.ANNEX.ANX_KEY%TYPE,
panxNo DZSP.ANNEX.ANX_NO%TYPE,
panxDesc DZSP.ANNEX.ANX_DESCRIPTION%TYPE,
pannex VARCHAR2(200)
);

TYPE ANXCURSOR IS REF CURSOR RETURN ANNEXRECORD;

PROCEDURE GET_ANNEXES(cvANX OUT ANXCURSOR);
/****** ANNEX END** **********************************************************/

/****** DEPARTMENT START *****************************************************/
TYPE DEPRECORD IS RECORD
( --updated source to include ANX_NO
depKey DZSP./*DEPARTMENTS*/V_ANNEX_DEPT.DEP_KEY%TYPE,
depDesc DZSP./*DEPARTMENTS*/V_ANNEX_DEPT.DEP_KEY%TYPE,
anxKey DZSP./*DEPARTMENTS*/V_ANNEX_DEPT.DEP_KEY%TYPE,
anxNo DZSP.V_ANNEX_DEPT.ANX_NO%TYPE -- added col by Jane on 060809
);

TYPE DEPCURSOR IS REF CURSOR RETURN DEPRECORD;

PROCEDURE GET_DEPTS(cvDEP OUT DEPCURSOR);
PROCEDURE GET_DEPTS(annex IN VARCHAR2,cvDEP OUT DEPCURSOR);
/****** DEPARTMENT END *******************************************************/

/***** ANNEX - DEPT START ****************************************************/
TYPE AnxDepRecord IS RECORD
(
anxKey              DZSP.V_ANNEX_DEPT.ANX_KEY%TYPE,
anxNo              DZSP.V_ANNEX_DEPT.ANX_NO%TYPE,
anxDesc              DZSP.V_ANNEX_DEPT.ANX_DESCRIPTION%TYPE,
anxName              DZSP.V_ANNEX_DEPT.ANX_NAME%TYPE,
depKey              DZSP.V_ANNEX_DEPT.DEP_KEY%TYPE,
depDesc              DZSP.V_ANNEX_DEPT.DEP_DESCRIPTION%TYPE,
anxDep              VARCHAR2(350)          
);

TYPE AnxDepCursor IS REF CURSOR RETURN AnxDepRecord;

PROCEDURE get_AnxDep(cvAnxDep OUT AnxDepCursor);
/***** ANNEX - DEPT END ******************************************************/

/***** PREFIX START ****************************************************/
TYPE PREFIXESRecord IS RECORD
(
FPREF   PREFIXES.PREFIX%TYPE,
FDEP   PREFIXES.DEP_KEY%TYPE,
FANX   PREFIXES.ANX_KEY%TYPE      
);

TYPE PREFIXESCursor IS REF CURSOR RETURN PREFIXESRecord;

PROCEDURE get_PREFIXES(cvPREFIXES OUT PREFIXESCursor);
/***** PREFIX END ******************************************************/

/****** PLC START **********************************************************/
TYPE PLCRECORD IS RECORD
(
pPLCKey PLC.PLC_KEY%TYPE,
pPLCCODE  PLC.PLC_CODE%TYPE,
pPLCDesc PLC.PLC_DESCRIPTION%TYPE,
pDESC VARCHAR2(200)
);

TYPE PLCCURSOR IS REF CURSOR RETURN PLCRECORD;

PROCEDURE GET_PLC(cvPLC OUT PLCCURSOR);
/****** PLC END** **********************************************************/

/***** VALUELIST START *******************************************************/
TYPE ValuelistRecord IS RECORD
(
vllKey            VALUELIST.VLL_KEY%TYPE,     
vllListname        VALUELIST.VLL_LISTNAME%TYPE,
vllValue        VALUELIST.VLL_VALUE%TYPE,
vllActive        VALUELIST.VLL_ACTIVE%TYPE,
vllDefault        VALUELIST.VLL_DEFAULT%TYPE,
vllDisplay        VALUELIST.VLL_DISPLAY%TYPE,
vllType            VALUELIST.VLL_TYPE%TYPE,
vllAltValue        VALUELIST.VLL_ALTVALUE%TYPE                    
);

TYPE ValuelistCursor IS REF CURSOR RETURN ValuelistRecord;
PROCEDURE get_Valuelist(cvValuelist OUT ValuelistCursor);
PROCEDURE get_Valuelist(listname IN VARCHAR2, cvValuelist OUT ValuelistCursor);

PROCEDURE add_Valuelist(listname IN VARCHAR2, inValue IN VARCHAR2, defaultValue IN VARCHAR2, 
display IN VARCHAR2, inType IN VARCHAR2, altValue IN VARCHAR2);


/***** VALUELIST END *********************************************************/



/****** TABS START ***********************************************************/
TYPE TabsRecord IS RECORD
(
tabKey            TABS.TAB_KEY%TYPE,
tabText         TABS.TAB_TEXT%TYPE,
tabModule        TABS.TAB_MODULE%TYPE,
tabOrder        TABS.TAB_ORDER%TYPE,
tabPath            TABS.TAB_PATH%TYPE
);

TYPE TabsCursor IS REF CURSOR RETURN TabsRecord;

PROCEDURE get_Tabs(module IN VARCHAR2, cvTabs OUT TabsCursor);
/****** TABS END *************************************************************/


PROCEDURE ADD_NOTIFICATION(puserKey IN VARCHAR2, pmsg IN VARCHAR2, pobjkey IN VARCHAR2, ptype IN VARCHAR2, plocation IN VARCHAR2, pcreatedby IN VARCHAR2, pschedule IN DATE);

------------------------------------------------------------------------------------

TYPE NOTIFICATIONMESSAGESRECORD IS RECORD
(
fvllkey VALUELIST.VLL_KEY%TYPE,
fvllvalue VALUELIST.VLL_VALUE%TYPE,
fvlltype VALUELIST.VLL_TYPE%TYPE
);

TYPE NOTIFICATIONMESSAGESCURSOR IS REF CURSOR RETURN NOTIFICATIONMESSAGESRECORD;

PROCEDURE GET_NOTIFICATIONMESSAGES(pnotificationMessagesCursor OUT NOTIFICATIONMESSAGESCURSOR);

------------------------------------------------------------------------------------

PROCEDURE UPLOAD_FILEATTRIBUTES(pfileName IN VARCHAR2, pfileType IN VARCHAR2, pfileSize IN INTEGER, pfileDesc IN VARCHAR2, pobjKey IN VARCHAR2, pfilePath IN VARCHAR2, puserKey IN VARCHAR2, pfileKey OUT VARCHAR2);

------------------------------------------------------------------------------------

TYPE INVALIDFILEEXTRECORD IS RECORD
(
fbftkey VARCHAR2(50),
fbftname VARCHAR2(50),
fbftdesc VARCHAR2(100)
);

TYPE INVALIDFILEEXTCURSOR IS REF CURSOR RETURN INVALIDFILEEXTRECORD;

PROCEDURE GET_INVALIDFILEEXT(pinvalidFileExtCursor OUT INVALIDFILEEXTCURSOR);

------------------------------------------------------------------------------------

TYPE DOWNLOADFILERECORD IS RECORD
(
ffilkey FILES.FIL_KEY%TYPE,
ffilname FILES.FIL_NAME%TYPE,
ffiltype FILES.FIL_TYPE%TYPE,
ffilsize FILES.FIL_SIZE%TYPE,
ffilpath FILES.FIL_PATH%TYPE
);

TYPE DOWNLOADFILECURSOR IS REF CURSOR RETURN DOWNLOADFILERECORD;

PROCEDURE DOWNLOAD_FILE(pfileKey IN VARCHAR2, pdownloadFileCursor OUT DOWNLOADFILECURSOR);

------------------------------------------------------------------------------------

TYPE FILESRECORD IS RECORD
(
ffilkey FILES.FIL_KEY%TYPE,
ffilname FILES.FIL_NAME%TYPE,
ffiltype FILES.FIL_TYPE%TYPE,
ffilsize FILES.FIL_SIZE%TYPE,
ffilpath FILES.FIL_PATH%TYPE
);

TYPE FILESCURSOR IS REF CURSOR RETURN FILESRECORD;

PROCEDURE GET_FILES(pfilesCursor OUT FILESCURSOR);

PROCEDURE GET_FILES(pCSCKEY IN VARCHAR, pfilesCursor OUT FILESCURSOR);

PROCEDURE get_AnxDep(cvAnxDep OUT AnxDepCursor, usrKey in VARCHAR2);

PROCEDURE DELETE_FILE(pFilKey IN VARCHAR2, pCategory IN VARCHAR2);

----------------------------FUNCTION------------------------------------------------

FUNCTION GET_TABLE_COMMASEPRATEDVALUE(fieldname VARCHAR2) RETURN SYS.ODCIVARCHAR2LIST PIPELINED;


-------------------------------------------------------------------------------


END Common_Utilities;