create or replace TRIGGER "TRACKING"."PROVIDERS_UPD" 
BEFORE UPDATE
ON TRACKING.PROVIDERS
REFERENCING NEW AS NEW OLD AS OLD
FOR EACH ROW
DECLARE
tmpVar NUMBER;
/******************************************************************************
   NAME:       PROVIDERS_UPD
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        11/19/2008  DUENAS, LISA     1. Created this trigger.
******************************************************************************/
BEGIN
   :NEW.PRV_MODIFIED := SYSDATE;
   --:NEW.PRV_MODIFIEDBY := USER;
END PROVIDERS_UPD;



