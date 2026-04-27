DELETE FROM application_settings;
Commit;

INSERT INTO application_settings (app_key,app_value) VALUES ('MaxUploadChunkBytes', '5242880');
INSERT INTO application_settings (app_key,app_value) VALUES ('UserAccountDeactivateReminderDays', '7');
INSERT INTO application_settings (app_key,app_value) VALUES ('UserAccountDeactivatedAfterDays', '60');
INSERT INTO application_settings (app_key,app_value) VALUES ('MaxUploadSizeBytes', '4294967296');
INSERT INTO application_settings (app_key,app_value) VALUES ('ValidFileTypes', '.pdf,.mp4,.doc,.docx,.ppt,.pptx');
INSERT INTO application_settings (app_key,app_value) VALUES ('MaxLoginAttempt', '3');
INSERT INTO application_settings (app_key,app_value) VALUES ('LoginLockPeriod', '30');
INSERT INTO application_settings (app_key,app_value) VALUES ('MaxRegistrationFailedAttempt', '5');
INSERT INTO application_settings (app_key,app_value) VALUES ('RegistrationUnlockTime', '120');
INSERT INTO application_settings (app_key,app_value) VALUES ('ResetLoginActiveDay', '1440');
INSERT INTO application_settings (app_key,app_value) VALUES ('EportalWebSiteAddress', '');	
INSERT INTO application_settings (app_key,app_value) VALUES ('SystemContractEmailId', 'dzsp21contracts@dzsp21.com');
INSERT INTO application_settings (app_key,app_value) VALUES ('ServiceDeskEmailId', 'servicedesk@dzsp21.com');
INSERT INTO application_settings (app_key,app_value) VALUES ('ServiceDeskContactNo', '339-3999');
INSERT INTO application_settings (app_key,app_value) VALUES ('MaxPasswordHistory', '24');
INSERT INTO application_settings (app_key,app_value) VALUES ('PasswordExpireDays', '60');
INSERT INTO application_settings (app_key,app_value) VALUES ('PasswordExpireReminderDays', '7');
-- ::TO-DO:: Please modify app_value domain name based on environment
INSERT INTO application_settings (app_key,app_value) VALUES ('RosterListUrl', 'http://192.168.6.59:2022/trainingschedule/rosters/{ScheduleId}');
INSERT INTO application_settings (app_key,app_value) VALUES ('MaterialFilePath', 'Tracking/Materials');
INSERT INTO application_settings (app_key,app_value) VALUES ('ValidFileTypesForJobFile', '.pdf,.doc,.docx');
INSERT INTO application_settings (app_key,app_value) VALUES ('MaxUploadSizeBytesForJobFile', '14680064');
INSERT INTO application_settings (app_key,app_value) VALUES ('BaseDirectoryPath', 'C:/');
INSERT INTO application_settings (app_key,app_value) VALUES ('TempUploadFilePath', 'C:/Temp');
INSERT INTO application_settings (app_key,app_value) VALUES ('RosterFilePath', 'Tracking/Rosters');
INSERT INTO application_settings (app_key,app_value) VALUES ('CourseCertificateFilePath', 'Tracking/Employees/TrainingCrs');
INSERT INTO application_settings (app_key,app_value) VALUES ('LicenseCertificateFilePath', 'Tracking/Employees/TrainingCerts');
INSERT INTO application_settings (app_key,app_value) VALUES ('JobDescriptionFilePath', 'Tracking/JobDescriptions');
Commit;

INSERT INTO EPORTAL.USER_SETTING(USER_ID, TABLE_KEY, SETTINGS) VALUES('-1', 'PLCCourses', '{"columns": [],"options": {"Size": 30}}');
INSERT INTO EPORTAL.USER_SETTING(USER_ID, TABLE_KEY, SETTINGS) VALUES('-1', 'PortalAppForms', '{"columns": [],"options": {"Size": 30}}');
INSERT INTO EPORTAL.USER_SETTING(USER_ID, TABLE_KEY, SETTINGS) VALUES('-1', 'EmployeesMyTraining', '{"columns": [],"options": {"Size": 30}}');
Commit;
