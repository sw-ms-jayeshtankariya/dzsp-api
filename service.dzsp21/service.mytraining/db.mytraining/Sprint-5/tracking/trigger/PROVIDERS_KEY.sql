create or replace TRIGGER "TRACKING"."PROVIDERS_KEY" 
BEFORE INSERT
ON TRACKING.PROVIDERS
REFERENCING NEW AS NEW OLD AS OLD
FOR EACH ROW
DECLARE
NEXTVAL INTEGER;
/******************************************************************************
   NAME:
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        11/19/2008  DUENAS, LISA     1. Created this trigger.
******************************************************************************/
BEGIN
 SELECT PROVIDERS_SEQ.NEXTVAL INTO NEXTVAL FROM DUAL;
 :NEW.PRV_KEY := 'PRV'||NEXTVAL;
 :NEW.PRV_CREATED := SYSDATE;
 --:NEW.PRV_CREATEDBY := USER;
 :NEW.PRV_MODIFIED := SYSDATE;
 --:NEW.PRV_MODIFIEDBY := USER;
END ;



