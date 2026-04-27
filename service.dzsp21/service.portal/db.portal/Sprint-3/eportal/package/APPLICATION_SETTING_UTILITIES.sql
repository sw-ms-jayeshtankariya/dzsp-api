create or replace PACKAGE   APPLICATION_SETTING_UTILITIES AS
/******************************************************************************
   NAME:       APPLICATION_SETTING_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/26/2023                   1. Created this package.
******************************************************************************/
/****** Get APPLICATIO SETTING START **********************************************************/
TYPE APPSETTINGRECORD IS RECORD
(
appKey EPORTAL.APPLICATION_SETTINGS.APP_KEY%TYPE,
appValue EPORTAL.APPLICATION_SETTINGS.APP_VALUE%TYPE

);

TYPE APPSETTINGCURSOR IS REF CURSOR RETURN APPSETTINGRECORD;

PROCEDURE GET_APPLICATIONSETTINGS(cvAppSetting OUT APPSETTINGCURSOR);
/******  Get APPLICATIO SETTING  END** **********************************************************/


END APPLICATION_SETTING_UTILITIES;