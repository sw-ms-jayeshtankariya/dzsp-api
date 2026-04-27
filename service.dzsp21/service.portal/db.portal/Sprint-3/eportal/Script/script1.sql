ALTER TABLE EPORTAL.EMPLOYEES 
MODIFY ORIG_HIRE_DT  TIMESTAMP(3); 

        
 ALTER TABLE EPORTAL.EMPLOYEES 
MODIFY REGISTRATION_DT  TIMESTAMP(3); 

        
 ALTER TABLE EPORTAL.EMPLOYEES 
MODIFY TERMINATION_DT  TIMESTAMP(3); 

        
 ALTER TABLE EPORTAL.EMPLOYEES 
MODIFY BIRTH_DT  TIMESTAMP(3); 

        
 ALTER TABLE EPORTAL.EMPLOYEES 
MODIFY LAST_LOGON  TIMESTAMP(3); 

        
 ALTER TABLE EPORTAL.EMPLOYEES 
MODIFY FAILED_LOGIN_DT  TIMESTAMP(3); 

 ALTER TABLE EPORTAL.EmailTemplate 
ADD REPLACETAGS VARCHAR2(4000) NULL; 


INSERT INTO APPLICATION (APP_ID,APP_NAME) VALUES ('1','EPORTAL');
INSERT INTO APPLICATION (APP_ID,APP_NAME) VALUES ('2','TRAININIG');
COMMIT;

INSERT INTO ROLE (ROLE_ID,ROLE_NAME,APP_ID) VALUES (1,'ADMIN',1);
INSERT INTO ROLE (ROLE_ID,ROLE_NAME,APP_ID) VALUES (2,'EMPLOYEE',1);
COMMIT;


-----upload file------
INSERT INTO application_settings (app_key,app_value) VALUES ('MaxUploadSizeBytes', '4294967296');
INSERT INTO application_settings (app_key,app_value) VALUES ('ValidFileTypes', '.pdf,.mp4,.doc,.docx,.ppt,.pptx');

-----account poicy-------
INSERT INTO application_settings (app_key,app_value) VALUES ('MaxLoginAttempt', '3');
INSERT INTO application_settings (app_key,app_value) VALUES ('LoginLockPeriod', '30');
INSERT INTO application_settings (app_key,app_value) VALUES ('MaxRegistrationFailedAttempt', '5');
INSERT INTO application_settings (app_key,app_value) VALUES ('RegistrationUnlockTime', '120');
INSERT INTO application_settings (app_key,app_value) VALUES ('ResetLoginActiveDay', '1440');
INSERT INTO application_settings (app_key,app_value) VALUES ('UserAccountDeactivateReminderDays', '173');
INSERT INTO application_settings (app_key,app_value) VALUES ('UserAccountDeactivatedAfterDays', '180');

INSERT INTO application_settings (app_key,app_value) VALUES ('EportalWebSiteAddress', '');
INSERT INTO application_settings (app_key,app_value) VALUES ('SystemContractEmailId', 'dzsp21contracts@dzsp21.com');
INSERT INTO application_settings (app_key,app_value) VALUES ('ServiceDeskEmailId', 'servicedesk@dzsp21.com');
INSERT INTO application_settings (app_key,app_value) VALUES ('ServiceDeskContactNo', '339-3999');


INSERT INTO application_settings (app_key,app_value) VALUES ('DefaultEmployeeRole', 'EMPLOYEE');
INSERT INTO application_settings (app_key,app_value) VALUES ('DefaultApplication', 'EPORTAL');


COMMIT;
