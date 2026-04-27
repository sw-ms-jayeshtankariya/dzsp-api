
UPDATE EMAILTEMPLATE SET SUBJECT = 'Added To Training Schedule' WHERE TEMPLATENAME = 'Training_Roster_Added';

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('Training_Roster_Removed','Removed From Training Schedule','Dear {EmployeeName},

You do not need to complete following training:

Training: {CourseName}
Date: {ScheduleDate}
Time: {ScheduleTime}
Location: {Location}
Instructor: {Trainer} 

Please remove from your calendar. 

Best regards,
{CompanyName}',2,'{EmployeeName},{CourseName},{ScheduleDate},{ScheduleTime},{Location},{Trainer},{CompanyName}');

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('Training_Roster_Missed','Missed Training Schedule','Dear {EmployeeName},

You have missed following training:

Training: {CourseName}
Date: {ScheduleDate}
Time: {ScheduleTime}
Location: {Location}
Instructor: {Trainer} 

Please contact our support team for further intructions.

Best regards,
{CompanyName}',2,'{EmployeeName},{CourseName},{ScheduleDate},{ScheduleTime},{Location},{Trainer},{CompanyName}');

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('Training_Roster_Attended','Attended Training Schedule','Dear {EmployeeName},

You have attended following training:

Training: {CourseName}
Date: {ScheduleDate}
Time: {ScheduleTime}
Location: {Location}
Instructor: {Trainer} 

Please contact our support team for further intructions.

Best regards,
{CompanyName}',2,'{EmployeeName},{CourseName},{ScheduleDate},{ScheduleTime},{Location},{Trainer},{CompanyName}');


UPDATE EMAILTEMPLATE SET SUBJECT = '{AppName} New Role Assignment', MESSAGE = 'Dear {EmployeeName},

The following roles have been added to your {AppName} account:

{AssignedRoleDetail}

For questions, please contact MIS via {ServiceDeskEmailId}

-----DO NOT REPLY - AUTOMATICALLY GENERATED EMAIL-------', REPLACETAGS = '{EmployeeName},{AppName},{AssignedRoleDetail},{ServiceDeskEmailId}' 

WHERE TEMPLATENAME = 'Role_Assign_Notification';

UPDATE EMAILTEMPLATE SET MESSAGE = 'Dear {EmployeeName},

We wanted to inform you that your role has been successfully updated.

Role Name: {RoleName}

Thank you.

Best regards,
{CompanyName}'

WHERE TEMPLATENAME = 'Role_Update_Notification';


DELETE FROM application_settings WHERE app_key in ('UserAccountDeactivateReminderDays','UserAccountDeactivatedAfterDays');
INSERT INTO application_settings (app_key,app_value) VALUES ('UserAccountDeactivateReminderDays', '7');
INSERT INTO application_settings (app_key,app_value) VALUES ('UserAccountDeactivatedAfterDays', '90');

COMMIT;