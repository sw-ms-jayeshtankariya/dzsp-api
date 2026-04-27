SET DEFINE OFF;

UPDATE EMAILTEMPLATE SET MESSAGE = 'Your account DZSP 21 ePortal has been successfully created!
Please log in to your ePortal account every {AccountActiveDays} days to keep it active.

To access DZSP 21 ePortal, copy and paste this address on a web browser (Edge or Chrome):
{EportalWebSiteAddress}

CONFIDENTIALITY NOTICE: The information and data herein provided may be DZSP 21 Proprietary and confidential. It is intended for OFFICIAL USE. Any dissemination, distribution or copying of the information and data for any 
other purpose, without the written consent of DZSP 21 LLC, is strictly prohibited. If you have received this information and data in error, please reply email to sender or email {SystemContractEmailId} immediately.' WHERE  TEMPLATENAME = 'Account_Activation';

   
UPDATE EMAILTEMPLATE  SET MESSAGE = 'Your password has been successfully updated. If this was not you, please forward this email to MIS at {ServiceDeskEmailId}' WHERE  TEMPLATENAME = 'Password_Reset_Successful';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'Your profile has been successfully updated. If this was not you, please forward this email to MIS at {ServiceDeskEmailId}' WHERE  TEMPLATENAME = 'Profile_Update_Sucessful';
	
UPDATE EMAILTEMPLATE  SET MESSAGE = 'Your password has been successfully updated. If this was not you, please forward this email to MIS at  {ServiceDeskEmailId}' WHERE  TEMPLATENAME = 'Change_Password_Successful';


UPDATE EMAILTEMPLATE  SET MESSAGE = 'Please log onto ePortal before your account is deactived.

Portal: {EportalWebSiteAddress}' WHERE TEMPLATENAME = '173_Days_No_Logon';


UPDATE EMAILTEMPLATE  SET MESSAGE = 'You may re-register for the Portal to reactivate your account.

Portal: {EportalWebSiteAddress}' WHERE  TEMPLATENAME = '180_Days_No_Logon';
	
	
UPDATE EMAILTEMPLATE  SET MESSAGE = 'You are receiving this notification because {EmployeeName} ''s {MyTrainingCourseName} will expire on {MyTrainingCourseExpiryDate}, which is {MyTrainingCourseExpiringDays} days from today. Please check with your training representative or supervisor on how this requirement can be renewed.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Required_Training_expiring';
	
UPDATE EMAILTEMPLATE  SET MESSAGE = 'You are receiving this notification because {EmployeeName} ''s {MyTrainingCourseName} is expired. Please check with your training representative or supervisor on how this requirement can be renewed.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Required_Training_expired';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'You are receiving this notification because {EmployeeName} has not taken {MyTrainingCourseName}, which is a PLC requirement. Please check with your training representative or supervisor on how this requirement can be met.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Required_Training_missing';
	
UPDATE EMAILTEMPLATE  SET MESSAGE = 'You are receiving this notification because {EmployeeName} ''s {CyberAwarenessCertName} will expire on will expire on {CourseExpiryDate}, which is {CourseExpiringDays} days from today.  

For DZSP 21 & ONE-NET USERS, to renew your Cyber Awareness certificate, please go to {CyberCertLink}
If this certificate has already been renewed and for other questions, please contact MIS at {ServiceDeskContactNo} or via email at {ServiceDeskEmailId} to ensure that your records are up to date on the Tracking Application.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.-----' WHERE  TEMPLATENAME = 'Required_Cyber_Awareness_Cert_expiring_expired';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'You are receiving this notification because {EmployeeName} ''s {CyberAwarenessCertName} is missing and employee''s network account will be disabled if not completed.  

For DZSP 21 & ONE-NET USERS, to renew your Cyber Awareness certificate, please go to {CyberCertLink}
If this certificate has already been renewed and for other questions, please contact MIS at {ServiceDeskContactNo} or via email at {ServiceDeskEmailId} to ensure that your records are up to date on the Tracking Application.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.-----' WHERE  TEMPLATENAME = 'Required_Cyber_Awareness_Cert_missing';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'This is to confirm training record for {EmployeeName}, Empl ID {EmployeeId} has been updated.  Please review updated information:
Training: {MyTrainingCourseName}
Completion: {CompletionDate}
Expiration: {CourseExpiryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Employee_Training_Record_updated';


UPDATE EMAILTEMPLATE  SET MESSAGE = 'This is to confirm a new training record has been uploaded for {EmployeeName}, Empl ID {EmployeeId}.  Please review new training record:
Training: {MyTrainingCourseName}  
Completion: {CourseCompletionDate} 
Expiration: {CourseEx,piryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Employee_Training_Record_added';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'Employee, {EmployeeName}, Empl ID {EmployeeId}, has a new training requirement.  Please review information below:
Training: {MyTrainingCourseName}  
Frequency: {CourceFrequency}

Please take this training and upload the record as soon as possible.  Kindly coordinate with your supervisor for assistance in meeting this requirement.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Added_Training_Requirement_to_employee';


UPDATE EMAILTEMPLATE  SET MESSAGE = 'This is to confirm a new training record has been uploaded for {EmployeeName}, Empl ID {EmployeeId}.  Please review new training record:
Training: {MyTrainingCourseName}  
Completion: {CompletionDate} 
Expiration: {CourseExpiryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Add_Employee_record_Training_Records';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'This is to confirm training record for {EmployeeName}, Empl ID {EmployeeId} has been updated.  Please review updated information:
Training: {MyTrainingCourseName}
Completion: {CompletionDate}
Expiration: {CourseExpiryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Update_Employee_record_in_Training_Records';


UPDATE EMAILTEMPLATE  SET MESSAGE = 'This is to confirm a new training record has been uploaded for {EmployeeName}, Empl ID {EmployeeId}.  Please review new training record:
Training: {MyTrainingCourseName}  
Completion: {CourseCompletionDate} 
Expiration: {CourseExpiryDate} 

You can review it in myTraining by pasting the following in Edge or Chrome web browser:
{MyTrainingTrackingLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Employee_completed_training';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'Upcoming Trainings scheduled in myTraining app:
{MyTrainingSchedule}


Schedules are subject to change. Please visit {MyTrainingTrackingLink} for more information.


------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Upcoming_Trainings' ;

	
UPDATE EMAILTEMPLATE  SET MESSAGE = '{EmployeeName}, Empl ID {EmployeeId} has been added to roster and is scheduled to attend training below:
Training: {MyTrainingCourseName} 
Date: {MyTrainingRosterDate}
Time: {MyTrainingRosterTime}
Location: {MyTrainingRosterLocation}
Provider: {MyTrainingProviderName}

Please add to your calendar.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Employee_Added_to_roster';

UPDATE EMAILTEMPLATE  SET MESSAGE = '{EmployeeName}, Empl ID {EmployeeId} has been removed from roster:
Training: {MyTrainingCourseName} 
Date: {MyTrainingRosterDate}
Time: {MyTrainingRosterTime}
Location: {MyTrainingRosterLocation}
Provider: {MyTrainingProviderName}

Please remove from your calendar.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Employee_Removed_from_roster';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'Hafa adai!
This is reminder for {EmployeeName}, Empl ID {EmployeeId}. Scheduled training will be held in {ScheduleRemiderDays} days:
Training: {MyTrainingCourseName}  
Date: {MyTrainingDate}
Time: {MyTrainingTime}
Location: {MyTrainingLocation}
Provider: {MyTrainingProviderName}


------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Training_Reminder';


UPDATE EMAILTEMPLATE  SET MESSAGE = 'Hafa adai!

{EmployeeName} has successfully completed {MyTrainingCourseName}
Completion: {CompletionDate}  
Expiration: NA (or date is not ONCE frequency)
Provider: {MyTrainingProviderName}
Training Completion certificate attached.

Please contact {ServiceDeskEmailId} for questions.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- 
(Attach generic certificate of completion)' WHERE  TEMPLATENAME = 'Non_DZSP_Attendees_updated_to_attended';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'Hafa adai!

{EmployeeName} has successfully completed {MyTrainingCourseName} and it has been added to training records.
Completion: {CompletionDate} 
Expiration: NA (or date is not ONCE frequency)
Provider: {MyTrainingProviderName}
Training Completion certificate has been also uploaded to your records.

{TrainingRecordLink}

Please contact {ServiceDeskEmailId} for questions.' WHERE  TEMPLATENAME = 'DZSP_Attendees_updated_to_attended';

UPDATE EMAILTEMPLATE  SET MESSAGE = 'Training has been cancelled:
Training: {MyTrainingCourseName} 
Date: {MyTrainingDate}
Time: {MyTrainingTime}
Location: {MyTrainingLocation}
Provider: {MyTrainingProviderName}

Please remove from your calendar.

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Scheduled_Training_cancelled';

	
UPDATE EMAILTEMPLATE  SET MESSAGE = 'Hello {ProviderName},

You have been assigned as provider for {ProviderName} trainings.  You can schedule trainings, add attendees to rosters and add training records for {ProviderName} Trainings in myTraining app.

{ProviderLoginLink}

------AUTOMATICALLY GENERATED EMAIL. PLEASE DO NOT REPLY.----- ' WHERE  TEMPLATENAME = 'Add_Employee_to_provider';

	COMMIT;