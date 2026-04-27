sqlplus / as sysdba

CREATE TABLE Testerr (
  Test_ID VARCHAR2(50) NOT NULL,   
  Test_Name VARCHAR2(12) NOT NULL,
  CONSTRAINT testid_pk PRIMARY KEY (Test_ID)  

);

ALTER TABLE EPORTAL.Testerr 
ADD TESTING_DT  TIMESTAMP(3); 

CREATE SEQUENCE  "EPORTAL"."Testerr_SEQ"  MINVALUE 1 MAXVALUE 999999999 INCREMENT BY 1 START WITH 1 NOCACHE  NOORDER  NOCYCLE  NOKEEP  NOSCALE  GLOBAL ;


CREATE OR REPLACE EDITIONABLE TRIGGER EPORTAL.TESTING_KEY 
BEFORE INSERT
ON EPORTAL.Testerr 
REFERENCING NEW AS New OLD AS Old
FOR EACH ROW
DECLARE
NEXTVAL INTEGER;

BEGIN
   SELECT "EPORTAL"."Testerr_SEQ" .NEXTVAL INTO NEXTVAL FROM dual;
   :NEW.Test_ID := 'TEST'||NEXTVAL;
END ;

ALTER TRIGGER EPORTAL.TESTING_KEY ENABLE;


INSERT INTO EPORTAL.Testerr (Test_Name) VALUES ('test1');



 CREATE OR REPLACE FORCE EDITIONABLE VIEW "EPORTAL"."V_Testing" ("Test_ID", "Test_Name", "TEST_DT") AS 
 SELECT Test_ID,
        Test_Name,
        TEST_DT
     FROM EPORTAL.Testerr; 


create or replace PACKAGE   TESTING_UTILITIES AS


/****** Get GET_APPLICATION START **********************************************************/

TYPE APPRECORD IS RECORD
(
testid  EPORTAL.Testerr.Test_ID%TYPE, 
testname  EPORTAL.Testerr.Test_Name%TYPE
);

TYPE APPCURSOR IS REF CURSOR RETURN APPRECORD;
PROCEDURE GET_APPLICATION(cvAPP OUT APPCURSOR);
/****** Get GET_APPLICATION END **********************************************************/

END TESTING_UTILITIES;





create or replace PACKAGE BODY   TESTING_UTILITIES AS
/******************************************************************************
   NAME:       TESTING_UTILITIES
   PURPOSE:

   REVISIONS:
   Ver        Date        Author           Description
   ---------  ----------  ---------------  ------------------------------------
   1.0        07/10/2023                1. Created this package body.
******************************************************************************/


PROCEDURE GET_APPLICATION(cvAPP OUT APPCURSOR)
IS 
BEGIN
 OPEN cvAPP FOR

       select Test_ID,Test_Name from EPORTAL.Testerr;
       

END GET_APPLICATION;


END TESTING_UTILITIES;


DROP SEQUENCE  "EPORTAL"."Testerr_SEQ"

DROP TABLE  EPORTAL.Testerr;



COMMIT;