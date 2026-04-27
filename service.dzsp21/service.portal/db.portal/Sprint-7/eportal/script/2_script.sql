UPDATE application_settings SET app_value = '60' WHERE app_key = 'UserAccountDeactivatedAfterDays';

UPDATE Emailtemplate SET SUBJECT ='DZSP21 PORTAL: Your account will be inactivated in 7 Days.', MESSAGE = 'Your account is about to get inactivated if you do not log in in next 7 days.' WHERE TEMPLATENAME =  '173_Days_No_Logon';

-- ::TO-DO:: Please modify app_value domain name based on environment
INSERT INTO application_settings (app_key,app_value) VALUES ('RosterListUrl', 'http://192.168.6.59:2022/trainingschedule/rosters/{ScheduleId}');

COMMIT;
