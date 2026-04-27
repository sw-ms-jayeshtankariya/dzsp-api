create or replace PACKAGE   COMMON_UTILITIES AS
/******************************************************************************
   NAME:       COMMON_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/26/2023                   1. Created this package.
******************************************************************************/

FUNCTION GET_TABLE_COMMASEPRATEDVALUE(fieldname VARCHAR2) RETURN SYS.ODCIVARCHAR2LIST PIPELINED;


END COMMON_UTILITIES;