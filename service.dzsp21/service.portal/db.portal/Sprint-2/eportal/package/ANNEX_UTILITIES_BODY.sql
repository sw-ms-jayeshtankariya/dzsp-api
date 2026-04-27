create or replace PACKAGE BODY         ANNEX_UTILITIES AS
/******************************************************************************
   NAME:       ANNEX_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                1. Created this package body.
******************************************************************************/

/****** ANNEX START **********************************************************/
PROCEDURE GET_ANNEXES(cvANX OUT ANXCURSOR)
IS BEGIN
   OPEN cvANX FOR
           SELECT A.ANX_KEY,
               A.ANX_NO,
               A.ANX_DESCRIPTION,
               A.ANX_NO || ' - ' || A.ANX_DESCRIPTION AS ANNEXS
        FROM ANNEX A 
        WHERE A.ANX_KEY <> 'ANX11' 
        /*and A.ANX_ACTIVE ='Y'*/
        ORDER BY A.ANX_NO;
END GET_ANNEXES;
/****** ANNEX END** **********************************************************/


/****** ANNEX END** **********************************************************/

/****** ANNEXDEPT START **********************************************************/
PROCEDURE GET_ANXDEPT(cvAnxDep OUT AnxDepCursor)
IS BEGIN
   OPEN cvAnxDep FOR
   SELECT AD.ANX_KEY,
          AD.ANX_NO,
          A.ANX_DESCRIPTION,
          DEP_KEY,
          AD.ANX_NO || ' - ' || DEP_DESCRIPTION AS DEP_DESCRIPTION,
         DEP_DESCRIPTION AS ANX_DEP
   FROM EPORTAL.ANNEX_DEPARTMENT AD
   INNER JOIN ANNEX A ON AD.ANX_KEY = A.ANX_KEY
   ORDER BY ANX_NO, DEP_DESCRIPTION;
END GET_ANXDEPT;

/****** ANNEXDEPT END **********************************************************/

END ANNEX_UTILITIES;