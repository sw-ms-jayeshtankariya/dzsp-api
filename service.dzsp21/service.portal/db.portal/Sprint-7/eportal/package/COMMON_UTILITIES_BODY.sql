create or replace PACKAGE BODY   COMMON_UTILITIES AS
/******************************************************************************
   NAME:       EMPLOYEE_ROLE_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                1. Created this package body.
******************************************************************************/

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




END COMMON_UTILITIES;