SET DEFINE OFF;

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES
('Role_Assign_Notification','New Role Assignment','Dear {EmployeeName},

Congratulations! you have been assigned a new role(s) with its effective date:

{AssignedRoleDetail}

Congratulations on this new responsibility. If you have any questions or need further information, please feel free to reach out.

Thank you.

Best regards,
{CompanyName}',1,'{EmployeeName},{AssignedRoleDetail},{CompanyName}');

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES
('Role_Revoke_Notification','Role Revocation Notification','Dear {EmployeeName},

Your role(s) has been revoked with its revocation date.

{RevokedRoleDetail}

If you have any questions or need further clarification, please don''t hesitate to contact us.

Thank you for your understanding.

Best regards,
{CompanyName}',1,'{EmployeeName},{RoleName},{RevokedRoleDetail},{CompanyName}');

Delete from EMAILTEMPLATE Where TemplateName = 'Scheduled_Training_cancelled';

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES
('Training_Session_Cancellation','Training Session Cancellation','Dear {EmployeeName},

Unfortunately, the {CourseName} {ScheduleDateTime} session has been cancelled. We apologize for any inconvenience caused.

Best regards,
{CompanyName}',2,'{EmployeeName},{CourseName},{ScheduleDateTime},{CompanyName}');

Delete from EMAILTEMPLATE Where TemplateName = 'Employee_Added_to_roster';

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES
('Training_Roster_Added','Training Roster Added','Dear {EmployeeName},

You need to complete following training: 

Training: {CourseName}
Date: {ScheduleDate}
Time: {ScheduleTime}
Location: {Location}
Instructor: {Trainer} 

Please add to your calendar. 

Best regards,
{CompanyName}',2,'{EmployeeName},{CourseName},{ScheduleDate},{ScheduleTime},{Location},{Trainer},{CompanyName}');

COMMIT;