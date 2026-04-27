INSERT INTO ROLE (ROLE_NAME,APP_ID,ROLE_DESCRIPTION,STATUS,IS_DEFAULT,CREATED_BY,MODIFIED_BY) VALUES ('ADMIN',1,'',1,1,'DEFAULT','DEFAULT');
INSERT INTO ROLE (ROLE_NAME,APP_ID,ROLE_DESCRIPTION,STATUS,IS_DEFAULT,CREATED_BY,MODIFIED_BY) VALUES ('EMPLOYEE',1,'',1,1,'DEFAULT','DEFAULT');
COMMIT;

INSERT INTO ROLE (ROLE_NAME,APP_ID,ROLE_DESCRIPTION,STATUS,IS_DEFAULT,CREATED_BY,MODIFIED_BY) VALUES ('ADMIN',2,'',1,1,'DEFAULT','DEFAULT');
INSERT INTO ROLE (ROLE_NAME,APP_ID,ROLE_DESCRIPTION,STATUS,IS_DEFAULT,CREATED_BY,MODIFIED_BY) VALUES ('EMPLOYEE',2,'',1,1,'DEFAULT','DEFAULT');
COMMIT;

truncate table application_Settings;
commit;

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

UPDATE APPLICATION SET APP_NAME = 'MY TRAINING' WHERE APP_ID = 2;

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES
('Training_Schedule_Status_Update_Notification','Training Schedule Status Update Needed', 'You are receiving this notification because {CourseName} training scheduled date is passed and it''s status is still ''Schedule''. Please manage attended rosters and update the training schedule status accordingly.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.-----',2,'{CourseName}');

COMMIT;



