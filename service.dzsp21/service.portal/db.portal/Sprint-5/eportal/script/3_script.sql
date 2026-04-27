	
	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES
	('Role_Update_Notification','Role Update Notification','Dear {EmployeeName},
We wanted to inform you that your role has been successfully updated.
Role Name: {RoleName}
Thank you.

Best regards,
{SenderName}
{CompanyName}',1,'{EmployeeName},{RoleName},{SenderName},{CompanyName}');

COMMIT;