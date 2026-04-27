insert into pswd_history(empl_id,password,change_dt)
select empl_id,password,registration_dt from employees where empl_id not in (select empl_id from pswd_history);
commit;

/*================================================================================================ */
INSERT INTO application_settings (app_key,app_value) VALUES ('MaxPasswordHistory', '24');
INSERT INTO application_settings (app_key,app_value) VALUES ('PasswordExpireDays', '60');
INSERT INTO application_settings (app_key,app_value) VALUES ('PasswordExpireReminderDays', '7');
COMMIT;

INSERT INTO MODULES (ID,MODULE_NAME,APP_ID,IS_EDITABLE,IS_DEPARTMENT_BASE) VALUES (1,'User Management',1,0,0);
INSERT INTO MODULES (ID,MODULE_NAME,APP_ID,IS_EDITABLE,IS_DEPARTMENT_BASE) VALUES (2,'Role Management',1,1,0);
INSERT INTO MODULES (ID,MODULE_NAME,APP_ID,IS_EDITABLE,IS_DEPARTMENT_BASE) VALUES (3,'Form Engine',1,1,0);
INSERT INTO MODULES (ID,MODULE_NAME,APP_ID,IS_EDITABLE,IS_DEPARTMENT_BASE) VALUES (4,'Audit Logs',1,1,0);
COMMIT;


INSERT INTO MODULES (ID,MODULE_NAME,APP_ID,IS_EDITABLE,IS_DEPARTMENT_BASE) VALUES (5,'Provider Management',2,1,0);
INSERT INTO MODULES (ID,MODULE_NAME,APP_ID,IS_EDITABLE,IS_DEPARTMENT_BASE) VALUES (6,'Course Management',2,1,0);
INSERT INTO MODULES (ID,MODULE_NAME,APP_ID,IS_EDITABLE,IS_DEPARTMENT_BASE) VALUES (7,'Schedule Management',2,1,0);
INSERT INTO MODULES (ID,MODULE_NAME,APP_ID,IS_EDITABLE,IS_DEPARTMENT_BASE) VALUES (8,'Roster Management',2,1,1);
commit;

