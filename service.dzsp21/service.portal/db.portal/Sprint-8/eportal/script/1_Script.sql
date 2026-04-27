
INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) 
VALUES ('Form_Approval_Assignment','Form Approval Assignment','Dear {EmployeeName},

Your group {GroupName} have been assigned to the following approval process:

Form: {FormName}

You will receive requests for approval / rejection for the Form.

Best regards,
{CompanyName}',2,'{EmployeeName},{GroupName},{FormName},{CompanyName}');


COMMIT;
	