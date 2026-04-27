using access.portal.Interface;

using component.common.model;
using component.schedular;

using engine.portal.Interface;

using model.portal;

using static component.common.model.Struct.CronJobs;
using static component.helper.EnumHelper;
using AppSetting_Keys = component.common.model.Struct.EPortal.Database.AppSetting.AppSettingKeys;

namespace host.portal.cronjobs
{
    public class DisableUserAccountJob : CronJobService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly AppSettings _appSettings;
        private readonly ILogger<DisableUserAccountJob> _logger;
        private readonly IAppSettingData _appSettingData;

        public DisableUserAccountJob(AppSettings appSettings, IServiceProvider serviceProvider, ILogger<DisableUserAccountJob> logger, IAppSettingData appSettingData) : base(appSettings.CronJobs.DisableUserAccountExpression, TimeZoneInfo.Local)
        {
            _appSettings = appSettings;
            _serviceProvider = serviceProvider;
            _logger = logger;
            _appSettingData = appSettingData;
        }
        public override Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("DisableUserAccountJob StartAsync");
            return base.StartAsync(cancellationToken);
        }
        /// <summary>
        /// Execute Job for Sending mail
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DoWork(CancellationToken cancellationToken)
        {
            var result = false;
            string currentJobName = JobName.DISABLE_USER_ACCOUNT_JOB;
            string exceptionString = string.Empty;
            DateTime? startDate = DateTime.Now.AddDays(-1);

            using (var scope = _serviceProvider.CreateScope())
            {
                var _userEngine = scope.ServiceProvider.GetService<IUserEngine>();
                var _jobHistoryEngine = scope.ServiceProvider.GetService<IJobHistoryEngine>();
                var _jobStatusEngine = scope.ServiceProvider.GetService<IJobStatusEngine>();

                if (_userEngine != null && _jobHistoryEngine != null && _jobStatusEngine != null)
                {
                    var jobStatus = await _jobStatusEngine.GetJobByNameAsync(currentJobName);
                    JobStatus newJobStatus = jobStatus;
                    if (jobStatus != null && jobStatus.Is_Processing)
                        return;

                    try
                    {
                        int userAccountDeactivateReminderDays = int.Parse(_appSettingData.GetValue(AppSetting_Keys.USER_ACCOUNT_DEACTIVATE_REMINDER_DAYS));
                        int userAccountDeactivatedAfterDays = int.Parse(_appSettingData.GetValue(AppSetting_Keys.USER_ACCOUNT_DEACTIVATED_AFTER_DAYS));

                        int reminderDays = userAccountDeactivatedAfterDays - userAccountDeactivateReminderDays;

                        if (jobStatus == null)
                        {
                            jobStatus = new JobStatus
                            {
                                Last_Execution_Date = DateTime.Now,
                                Job_Name = currentJobName,
                                Is_Processing = true,
                            };

                            jobStatus.Id = await _jobStatusEngine.AddAsync(jobStatus);
                            newJobStatus = jobStatus;
                        }
                        else
                        {
                            startDate = jobStatus.Last_Execution_Date;
                            newJobStatus = new JobStatus
                            {
                                Last_Execution_Date = DateTime.Now,
                                Job_Name = currentJobName,
                                Id = jobStatus.Id,
                                Is_Processing = true,
                            };
                            await _jobStatusEngine.UpdateAsync(newJobStatus);
                        }

                        _ = await _userEngine.DisableUserAccountNotification(reminderDays, userAccountDeactivatedAfterDays, (int)AccountStatus.InActive);
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        exceptionString = ex.Message;
                        _logger.LogError("DisableUserAccountJob DoWork Exception :- " + ex.Message);
                    }
                    finally
                    {
                        JobHistory addJobHistory = new JobHistory()
                        {
                            Execution_Date = DateTime.Now,
                            Job_Name = currentJobName,
                            Job_Status = result ? "Succeeded" : "Failed",
                            Error_Description = string.IsNullOrWhiteSpace(exceptionString) ? null : exceptionString
                        };

                        if (!result)
                        {
                            newJobStatus.Last_Execution_Date = startDate;
                            if (string.IsNullOrWhiteSpace(exceptionString))
                                exceptionString = "Something went wrong";
                            addJobHistory.Error_Description = exceptionString;
                        }

                        await _jobHistoryEngine.AddAsync(addJobHistory);
                        newJobStatus.Is_Processing = false;
                        await _jobStatusEngine.UpdateAsync(newJobStatus);
                    }
                }
                else
                {
                    return;
                }
            }
        }
        public override Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogError("DisableUserAccountJob StopAsync");
            return base.StopAsync(cancellationToken);
        }
    }
}
