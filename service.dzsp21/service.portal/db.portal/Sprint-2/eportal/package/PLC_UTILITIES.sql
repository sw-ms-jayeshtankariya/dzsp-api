create or replace PACKAGE   PLC_UTILITIES AS
/******************************************************************************
   NAME:       PLC_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/21/2023                   1. Created this package.
******************************************************************************/
/****** PLC START **********************************************************/
TYPE PLCRECORD IS RECORD
(
plcKey         EPORTAL.V_PLC.PLC_KEY%TYPE,
plcCode         EPORTAL.V_PLC.PLC_CODE%TYPE,
plcDesc        EPORTAL. V_PLC.PLC_DESCRIPTION%TYPE,
jobDesc        EPORTAL. V_PLC.JOB_DESCRIPTION%TYPE,
anxKey        EPORTAL. V_PLC.ANX_KEY%TYPE,
anxNo         EPORTAL.V_PLC.ANX_NO%TYPE,
anxDesc        EPORTAL. V_PLC.ANX_DESCRIPTION%TYPE,
depKey         EPORTAL.V_PLC.DEP_KEY%TYPE,
depDesc        EPORTAL. V_PLC.DEP_DESCRIPTION%TYPE
);

TYPE PLCCURSOR IS REF CURSOR RETURN PLCRECORD;

PROCEDURE GET_PLC(cvPLC OUT PLCCURSOR);

PROCEDURE GET_PLC_BY_DEPT(dept in varchar2,cvPLC OUT PLCCURSOR);
/****** PLC END** **********************************************************/

END PLC_UTILITIES;