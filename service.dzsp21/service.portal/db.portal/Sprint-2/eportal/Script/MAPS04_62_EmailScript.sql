SET DEFINE OFF;

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Account_Activation','Welcome to DZSP21 Portal',
   'Your account DZSP 21 ePortal has been successfully created!
Please log in to your ePortal account every {AccountActiveDays} days to keep it active.

To access DZSP 21 ePortal, copy and paste this address on a web browser (Edge or Chrome):
{EportalWebSiteAddress}

CONFIDENTIALITY NOTICE: The information and data herein provided may be DZSP 21 Proprietary and confidential. It is intended for OFFICIAL USE. Any dissemination, distribution or copying of the information and data for any 
other purpose, without the written consent of DZSP 21 LLC, is strictly prohibited. If you have received this information and data in error, please reply email to sender or email {SystemContractEmailId} immediately.',1, '{AccountActiveDays},{EportalWebSiteAddress},{SystemContractEmailId}');

   
	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Password_Reset_Successful','DZSP21 PORTAL: Password Updated','Your password has been successfully updated. If this was not you, please forward this email to MIS at {ServiceDeskEmailId}',1,'{ServiceDeskEmailId}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Profile_Update_Sucessful','DZSP21 PORTAL: Profile Updated','Your profile has been successfully updated. If this was not you, please forward this email to MIS at {ServiceDeskEmailId}',1,'{ServiceDeskEmailId}');
	
	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Change_Password_Successful','DZSP21 PORTAL: Password Updated','Your password has been successfully updated. If this was not you, please forward this email to MIS at {ServiceDeskEmailId}',1,'{ServiceDeskEmailId}');


	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('173_Days_No_Logon','DZSP21 PORTAL: Your account will be deactivated in 7 Days',
   'Please log onto ePortal before your account is deactived.

Portal: {EportalWebSiteAddress}',1,'{EportalWebSiteAddress}');


	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('180_Days_No_Logon','DZSP21 PORTAL: Your account has been deactivated',
   'You may re-register for the Portal to reactivate your account.

Portal: {EportalWebSiteAddress}',1, '{EportalWebSiteAddress}');
	
	
	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Required_Training_expiring','DZSP21 Required Training - {MyTrainingCourseName} Expires on {MyTrainingCourseExpiryDate}',
   'You are receiving this notification because {EmployeeName} ''s {MyTrainingCourseName} will expire on {MyTrainingCourseExpiryDate}, which is {MyTrainingCourseExpiringDays} days from today. Please check with your training representative or supervisor on how this requirement can be renewed.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2, '{MyTrainingCourseName},{MyTrainingCourseExpiryDate},{EmployeeName},{MyTrainingCourseExpiringDays}');
	
	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Required_Training_expired','DZSP21 Required Training - {MyTrainingCourseName} is Expired',
   'You are receiving this notification because {EmployeeName} ''s {MyTrainingCourseName} is expired. Please check with your training representative or supervisor on how this requirement can be renewed.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2, '{MyTrainingCourseName},{EmployeeName}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Required_Training_missing','DZSP21 Required Training - {MyTrainingCourseName} Missing',
   'You are receiving this notification because {EmployeeName} has not taken {MyTrainingCourseName}, which is a PLC requirement. Please check with your training representative or supervisor on how this requirement can be met.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{MyTrainingCourseName},{EmployeeName}');
	
	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Required_Cyber_Awareness_Cert_expiring_expired','DZSP21 Required Training - {CyberAwarenessCertName} is Expired',
   'You are receiving this notification because {EmployeeName} ''s {CyberAwarenessCertName} will expire on will expire on {CourseExpiryDate}, which is {CourseExpiringDays} days from today.  

For DZSP 21 & ONE-NET USERS, to renew your Cyber Awareness certificate, please go to {CyberCertLink}
If this certificate has already been renewed and for other questions, please contact MIS at {ServiceDeskContactNo} or via email at {ServiceDeskEmailId} to ensure that your records are up to date on the Tracking Application.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.-----',2,'{CyberAwarenessCertName},{EmployeeName},{CourseExpiryDate},{CourseExpiringDays},{CyberCertLink},{ServiceDeskContactNo},{ServiceDeskEmailId}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Required_Cyber_Awareness_Cert_missing','DZSP21 Required Training - {CyberAwarenessCertName} Missing',
   'You are receiving this notification because {EmployeeName} ''s {CyberAwarenessCertName} is missing and employee''s network account will be disabled if not completed.  

For DZSP 21 & ONE-NET USERS, to renew your Cyber Awareness certificate, please go to {CyberCertLink}
If this certificate has already been renewed and for other questions, please contact MIS at {ServiceDeskContactNo} or via email at {ServiceDeskEmailId} to ensure that your records are up to date on the Tracking Application.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.-----',2,'{CyberAwarenessCertName},{EmployeeName},{CyberCertLink},{ServiceDeskContactNo},{ServiceDeskEmailId}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Employee_Training_Record_updated','DZSP21 myTraining - Employee Training Updated',
   'This is to confirm training record for {EmployeeName}, Empl ID {EmployeeId} has been updated.  Please review updated information:
Training: {MyTrainingCourseName}
Completion: {CompletionDate}
Expiration: {CourseExpiryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{EmployeeName},{EmployeeId},{MyTrainingCourseName},{CompletionDate},{CourseExpiryDate},{MyTrainingTrackingLink}');


	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Employee_Training_Record_added','DZSP21 myTraining - Employee Training Added',
   'This is to confirm a new training record has been uploaded for {EmployeeName}, Empl ID {EmployeeId}.  Please review new training record:
Training: {MyTrainingCourseName}  
Completion: {CourseCompletionDate} 
Expiration: {CourseEx,piryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{EmployeeName},{EmployeeId},{MyTrainingCourseName},{CompletionDate},{CourseExpiryDate},{MyTrainingTrackingLink}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Added_Training_Requirement_to_employee','DZSP21 myTraining - New Training Requirment',
   'Employee, {EmployeeName}, Empl ID {EmployeeId}, has a new training requirement.  Please review information below:
Training: {MyTrainingCourseName}  
Frequency: {CourceFrequency}

Please take this training and upload the record as soon as possible.  Kindly coordinate with your supervisor for assistance in meeting this requirement.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{EmployeeName},{EmployeeId},{CourceFrequency}');


	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Add_Employee_record_Training_Records','Employee Training Record is added',
   'This is to confirm a new training record has been uploaded for {EmployeeName}, Empl ID {EmployeeId}.  Please review new training record:
Training: {MyTrainingCourseName}  
Completion: {CompletionDate} 
Expiration: {CourseExpiryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{EmployeeName},{EmployeeId},{MyTrainingCourseName},{CompletionDate},{CourseExpiryDate},{MyTrainingTrackingLink}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Update_Employee_record_in_Training_Records','DZSP21 myTraining - Employee Training Updated',
   'This is to confirm training record for {EmployeeName}, Empl ID {EmployeeId} has been updated.  Please review updated information:
Training: {MyTrainingCourseName}
Completion: {CompletionDate}
Expiration: {CourseExpiryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{EmployeeName},{EmployeeId},{MyTrainingCourseName},{CompletionDate},{CourseExpiryDate},{MyTrainingTrackingLink}');


	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Employee_completed_training','Employee Training Record is added',
   'This is to confirm a new training record has been uploaded for {EmployeeName}, Empl ID {EmployeeId}.  Please review new training record:
Training: {MyTrainingCourseName}  
Completion: {CourseCompletionDate} 
Expiration: {CourseExpiryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{EmployeeName},{EmployeeId},{MyTrainingCourseName},{CompletionDate},{CourseExpiryDate},{MyTrainingTrackingLink}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Upcoming_Trainings','DZSP 21 myTraining - Upcoming Trainings',
   'Upcoming Trainings scheduled in myTraining app:
{MyTrainingSchedule}


Schedules are subject to change. Please visit {MyTrainingTrackingLink} for more information.


------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{MyTrainingSchedule},{MyTrainingTrackingLink}');

	
	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Employee_Added_to_roster','DZSP 21 myTraining - Added to {MyTrainingCourseName}',
   '{EmployeeName}, Empl ID {EmployeeId} has been added to roster and is scheduled to attend training below:
Training: {MyTrainingCourseName} 
Date: {MyTrainingRosterDate}
Time: {MyTrainingRosterTime}
Location: {MyTrainingRosterLocation}
Provider: {MyTrainingProviderName}

Please add to your calendar.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{EmployeeName},{EmployeeId},{MyTrainingCourseName},{MyTrainingRosterDate},{MyTrainingRosterTime},{MyTrainingRosterLocation},{MyTrainingProviderName}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Employee_Removed_from_roster','DZSP 21 myTraining - Removed from {MyTrainingCourseName}',
   '{EmployeeName}, Empl ID {EmployeeId} has been removed from roster:
Training: {MyTrainingCourseName} 
Date: {MyTrainingRosterDate}
Time: {MyTrainingRosterTime}
Location: {MyTrainingRosterLocation}
Provider: {MyTrainingProviderName}

Please remove from your calendar.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{EmployeeName},{EmployeeId},{MyTrainingCourseName},{MyTrainingRosterDate},{MyTrainingRosterTime},{MyTrainingRosterLocation},{MyTrainingProviderName}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Training_Reminder','DZSP 21 myTraining - Reminder to Attend {MyTrainingCourseName}',
   'Hafa adai!
This is reminder for {EmployeeName}, Empl ID {EmployeeId}. Scheduled training will be held in {ScheduleRemiderDays} days:
Training: {MyTrainingCourseName}  
Date: {MyTrainingDate}
Time: {MyTrainingTime}
Location: {MyTrainingLocation}
Provider: {MyTrainingProviderName}


------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{MyTrainingCourseName},{EmployeeName},{EmployeeId},{ScheduleRemiderDays},{MyTrainingCourseName},{MyTrainingDate},{MyTrainingTime},{MyTrainingLocation},{MyTrainingProviderName}');


	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Non_DZSP_Attendees_updated_to_attended','DZSP 21 myTraining - {MyTrainingCourseName} Completion',
   'Hafa adai!

{EmployeeName} has successfully completed {MyTrainingCourseName}
Completion: {CompletionDate}  
Expiration: NA (or date is not ONCE frequency)
Provider: {MyTrainingProviderName}
Training Completion certificate attached.

Please contact {ServiceDeskEmailId} for questions.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- 
(Attach generic certificate of completion)',2,'{EmployeeName},{MyTrainingCourseName},{CompletionDate},{MyTrainingProviderName},{ServiceDeskEmailId}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('DZSP_Attendees_updated_to_attended','DZSP 21 myTraining - {MyTrainingCourseName} Completion',
   'Hafa adai!

{EmployeeName} has successfully completed {MyTrainingCourseName} and it has been added to training records.
Completion: {CompletionDate} 
Expiration: NA (or date is not ONCE frequency)
Provider: {MyTrainingProviderName}
Training Completion certificate has been also uploaded to your records.

{TrainingRecordLink}

Please contact {ServiceDeskEmailId} for questions.',2,'{EmployeeName},{MyTrainingCourseName},{TrainingRecordLink},{CompletionDate},{MyTrainingProviderName},{ServiceDeskEmailId}');

	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Scheduled_Training_cancelled','DZSP 21 myTraining - {MyTrainingCourseName} Cancelled',
   'Training has been cancelled:
Training: {MyTrainingCourseName} 
Date: {MyTrainingDate}
Time: {MyTrainingTime}
Location: {MyTrainingLocation}
Provider: {MyTrainingProviderName}

Please remove from your calendar.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{MyTrainingCourseName},{MyTrainingDate},{MyTrainingTime},{MyTrainingLocation},{MyTrainingProviderName}');

	
	INSERT INTO EMAILTEMPLATE (TEMPLATENAME, SUBJECT, MESSAGE, APPLICATIONTYPE, REPLACETAGS) VALUES ('Add_Employee_to_provider','DZSP 21 myTraining - Assigned as Training Provider',
   'Hello {ProviderName},

You have been assigned as provider for {ProviderName} trainings.  You can schedule trainings, add attendees to rosters and add training records for {ProviderName} Trainings in myTraining app.

{ProviderLoginLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ',2,'{ProviderName},{ProviderLoginLink}');

	COMMIT;