create or replace PACKAGE BODY         APPLICATION_SETTING_UTILITIES AS
/******************************************************************************
   NAME:       APPLICATION_SETTING_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                1. Created this package body.
******************************************************************************/

/****** Get APPLICATIO SETTING START **********************************************************/
PROCEDURE GET_APPLICATIONSETTINGS(cvAppSetting OUT APPSETTINGCURSOR)
IS BEGIN
   OPEN cvAppSetting FOR
           SELECT APP_KEY,
            APP_VALUE
        FROM APPLICATION_SETTINGS ; 

END GET_APPLICATIONSETTINGS;
/****** Get APPLICATIO SETTING END **********************************************************/




END APPLICATION_SETTING_UTILITIES;