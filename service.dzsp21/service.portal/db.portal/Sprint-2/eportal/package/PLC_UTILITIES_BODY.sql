create or replace PACKAGE BODY  PLC_UTILITIES AS
/******************************************************************************
   NAME:       PLC_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/21/2023                1. Created this package body.
******************************************************************************/

/****** GET ALL PLC  START **********************************************************/
PROCEDURE GET_PLC(cvPLC OUT PLCCURSOR)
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
        FROM EPORTAL.V_PLC A
        ORDER BY A.ANX_NO, A.DEP_DESCRIPTION, A.PLC_DESCRIPTION;
END GET_PLC;
/******GET ALL PLC **********************************************************/

/****** ANNEX END** **********************************************************/

/******GET ALL PLC BY DEPT  START **********************************************************/
PROCEDURE GET_PLC_BY_DEPT(dept in varchar2,cvPLC OUT PLCCURSOR)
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
        FROM EPORTAL.V_PLC A
        WHERE  A.DEP_KEY = dept and nvl(a.PLC_ARCHIVE,'N') <> 'Y'
        ORDER BY A.ANX_NO, A.DEP_DESCRIPTION, A.PLC_DESCRIPTION;
END GET_PLC_BY_DEPT;

/******GET ALL PLC BY DEPT  END **********************************************************/

END PLC_UTILITIES;