UPDATE USER_SETTING
SET SETTINGS = '{"columns": [],"options": {"Size": 30}}'
WHERE TABLE_KEY = 'Roles';

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('RoleRevoke_On_UserTermination','Role Revocation for Terminated Employee','Dear {AdminName},

As {EmployeeName} has been terminated, so that their role has been revoked and all necessary access has been disabled.

{RevokedRoleDetail}

The changes are affected from {TerminationDate}.

Best regards,
{CompanyName}',1,'{EmployeeName},{AdminName},{CompanyName},{RevokedRoleDetail},{TerminationDate}');


INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('Training_Roster_Generate_Certificate','Training Completion','{EmployeeName} has successfully completed {CourseName} Course.
Completion: {CompletionDate} 
Expiration: {ExpirationDate}
Provider: {Provider}
Training Completion certificate attached. 

Please contact {ServiceDeskEmail} for questions. 

Best regards,
{CompanyName}',2,'{EmployeeName},{CourseName},{CompletionDate},{ExpirationDate},{Provider},{CompanyName}');


INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('Training_Roster_Upload_Certificate','Training Completion','{EmployeeName} has successfully completed {CourseName} Course.
Completion: {CompletionDate} 
Expiration: {ExpirationDate}
Provider: {Provider}

Please contact {ServiceDeskEmail} for questions. 

Best regards,
{CompanyName}',2,'{EmployeeName},{CourseName},{CompletionDate},{ExpirationDate},{Provider},{CompanyName}');

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('Training_Roster_Upload_Acknowledgement','Training Completion','{EmployeeName} has successfully completed {CourseName} Course.
Completion: {CompletionDate} 
Expiration: {ExpirationDate}
Provider: {Provider}

Please contact {ServiceDeskEmail} for questions. 

Best regards,
{CompanyName}',2,'{EmployeeName},{CourseName},{CompletionDate},{ExpirationDate},{Provider},{CompanyName}');

INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('Training_Completion','Training Completion','{EmployeeName} has successfully completed {CourseName} Course.
Completion: {CompletionDate} 
Expiration: {ExpirationDate}
Provider: {Provider}

Please contact {ServiceDeskEmail} for questions. 

Best regards,
{CompanyName}',2,'{EmployeeName},{CourseName},{CompletionDate},{ExpirationDate},{Provider},{CompanyName}');


INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('Generate_Certificate_Process_End','DZSP21 myTraining Certificate Generation Complete - {CourseName}','Dear {EmployeeName},

Certificates for {CourseName} scheduled on {ScheduleDateTime} have been completed and are now available in the roster and employee records for internal employees.

You may copy and paste this link to a web browser to access the roster: {RosterListUrl}

– – – SYSTEM GENERATED EMAIL. DO NOT REPLY. – – –',2,'{EmployeeName},{CourseName},{ScheduleDateTime}{RosterListUrl}');

COMMIT;