using access.mytraining.Interface;
using AutoMapper;
using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.helper;
using component.repository;
using db.mytraining.Entity;
using model.mytraining;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AppSetting_Keys = component.common.model.Struct.EPortal.Database.AppSetting.AppSettingKeys;
using Database_Parameter = component.common.model.Struct.DatabaseCommonParam;
using Email_Template = component.common.model.Struct.EPortal.Database.EmailTemplates;
using File_Column = component.common.model.Struct.MyTraining.Database.Files.Columns;
using File_Parameter = component.common.model.Struct.MyTraining.Database.Files.Parameters;
using Schedule_Column = component.common.model.Struct.MyTraining.Database.Schedules.Columns;
using Schedule_Field = component.common.model.Struct.MyTraining.Database.Schedules.Fields;
using Schedule_Filter = component.common.model.Struct.MyTraining.Database.Schedules.Filters;
using Schedule_Parameter = component.common.model.Struct.MyTraining.Database.Schedules.Parameters;
using Schedule_SP = component.common.model.Struct.MyTraining.Database.Schedules.StoredProcedures;
using ValuesList_ListName = component.common.model.Struct.MyTraining.Database.ValueList.ListNames;

namespace access.mytraining.Data
{
    public class ScheduleData : DatabaseHelper, IScheduleData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        private readonly IRosterData _rosterData;
        private readonly IAppSettingData _appSettingData;
        private readonly AppSettings _appSettings;
        public ScheduleData(IOracleRepository oracleRepository, IMapper mapper, IRosterData rosterData, IAppSettingData appSettingData, AppSettings appSettings)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _mapper = mapper;
            _rosterData = rosterData;
            _appSettingData = appSettingData;
            _appSettings = appSettings;
        }

        public async Task<int> AddAsync(AddUpdateScheduleRequestModel model, string createdBy)
        {
            await _oracleRepository.Insert(Schedule_SP.SP_INSERT_SCHEDULE, CommandType.StoredProcedure, GetParameters(model, true, createdBy).ToArray());
            return 1;
        }
        public async Task<int> UpdateAsync(AddUpdateScheduleRequestModel model, string lastModifiedBy)
        {
            await _oracleRepository.Update(Schedule_SP.SP_UPDATE_SCHEDULE, CommandType.StoredProcedure, GetParameters(model, false, lastModifiedBy).ToArray());
            return 1;
        }
        public async Task<GetScheduleFilterResponseModel> GetFilterAsync()
        {
            var response = new GetScheduleFilterResponseModel();
            var parameters = new OracleParameter[1] { new OracleParameter(Schedule_Parameter.SCHEDULE_FILTERS_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) };
            var dtFilters = await Task.FromResult(_oracleRepository.GetDataTable(Schedule_SP.SP_GET_SCHEDULES_FILTERS, CommandType.StoredProcedure, parameters));
            if (dtFilters != null && dtFilters.Rows.Count > 0)
            {
                var lstFilters = GetFilterListFromDataTable(dtFilters);
                response.Providers = lstFilters.Where(filter => filter.Type == ValuesList_ListName.PROVIDER && !string.IsNullOrEmpty(filter.Value.Trim()) && !string.IsNullOrEmpty(filter.Value2.Trim())).Select(filter => new FilterValueModel() { Id = filter.Id, Value = filter.Value, Value2 = $"{filter.Value.Trim()} - {filter.Value2.Trim()}" }).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.Courses = lstFilters.Where(filter => filter.Type == ValuesList_ListName.COURSE && !string.IsNullOrEmpty(filter.Value.Trim()) && !string.IsNullOrEmpty(filter.Value2.Trim())).Select(filter => new FilterValueModel() { Id = filter.Id, Value = filter.Value, Value2 = $"{filter.Value.Trim()} - {filter.Value2.Trim()}" }).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.CourseCodes = lstFilters.Where(filter => filter.Type == ValuesList_ListName.COURSE && !string.IsNullOrEmpty(filter.Value.Trim())).DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                response.CourseNames = lstFilters.Where(filter => filter.Type == ValuesList_ListName.COURSE && !string.IsNullOrEmpty(filter.Value2.Trim())).DistinctBy(filter => filter.Value2).OrderBy(filter => filter.Value2).ToList();
                response.Trainers = lstFilters.Where(filter => filter.Type == ValuesList_ListName.TRAINER && !string.IsNullOrEmpty(filter.Value.Trim())).DistinctBy(filter => filter.Value).OrderBy(filter => filter.Value).ToList();
                response.ProviderFullName = lstFilters.Where(filter => filter.Type == ValuesList_ListName.PROVIDER && !string.IsNullOrEmpty(filter.Value.Trim()) && !string.IsNullOrEmpty(filter.Value2.Trim())).Select(filter => new FilterValueModel() { Id = $"{filter.Value.Trim()} - {filter.Value2.Trim()}", Value = $"{filter.Value.Trim()} - {filter.Value2.Trim()}", Value2 = $"{filter.Value.Trim()}  -  {filter.Value2.Trim()}" }).DistinctBy(filter => filter.Id).OrderBy(filter => filter.Value).ToList();
                response.ScheduleDates = lstFilters.Where(filter => filter.Type == ValuesList_ListName.SCHEDULE_DATE && !string.IsNullOrEmpty(filter.Value.Trim())).DistinctBy(schedule => schedule.Value).OrderBy(filter => filter.Value).ToList();
                response.ScheduleTimes = lstFilters.Where(filter => filter.Type == ValuesList_ListName.SCHEDULE_TIME && !string.IsNullOrEmpty(filter.Value.Trim())).DistinctBy(schedule => schedule.Value).OrderBy(filter => filter.Value).ToList();
                response.Status = lstFilters.Where(filter => filter.Type == ValuesList_ListName.SCHEDULE_STATUS && !string.IsNullOrEmpty(filter.Value.Trim())).OrderBy(filter => filter.Value).ToList();
            }
            return response;
        }

        public async Task<GetScheduleResponseModel> GetAllScheduleAsync(GetScheduleRequestModel model)
        {
            List<Schedule> lstSchedules = new List<Schedule>();
            if (model.Filters == null)
                model.Filters = new GetScheduleFilterRequestModel();
            if (model.Filters.StatusId != null && model.Filters.StatusId.Any())
                model.Filters.Status = (model.Filters.Status != null) ? model.Filters.Status.Concat(model.Filters.StatusId).ToArray() : model.Filters.StatusId;

            if (model.Filters.Capacity != null)
                model.Filters.MinCapacity = model.Filters.MaxCapacity = model.Filters.Capacity.ToString();

            if (model.Filters.AvailableSeats != null)
                model.Filters.MinAvailableSeats = model.Filters.MaxAvailableSeats = model.Filters.AvailableSeats.ToString();
            var totalRecords = 0;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(Schedule_Parameter.SCHEDULE_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter() { ParameterName = Schedule_Parameter.SCHEDULE_COURSE_ID, Value = (!string.IsNullOrEmpty(model.ParentId) ? model.ParentId : string.Empty) },
                new OracleParameter() { ParameterName = Database_Parameter.SEARCH_KEY, Value = Convert.ToString(model.SearchKey) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_COLUMN, Value = GetSortColumn(model.SortColumn, Schedule_Field.SCHEDULED_DATE) },
                new OracleParameter() { ParameterName = Database_Parameter.SORT_DIRECTION, Value = GetSortDirection(model.SortDirection, DatabaseOrderBy.DESC) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_INDEX, Value = GetPageIndex(model.PageIndex) },
                new OracleParameter() { ParameterName = Database_Parameter.PAGE_SIZE, Value = GetPageSize(model.PageSize) },
                new OracleParameter(Database_Parameter.TOTAL_RECORD, OracleDbType.Int32, ParameterDirection.Output),
                new OracleParameter() { ParameterName = Schedule_Filter.PROVIDER_IDS, Value = GetCommaSeparatedValues(model.Filters.Providers) },
                new OracleParameter() { ParameterName = Schedule_Filter.COURSE_IDS, Value = GetCommaSeparatedValues(model.Filters.Courses) },
                new OracleParameter() { ParameterName = Schedule_Filter.STATUS_IDS, Value = GetCommaSeparatedValues(model.Filters.Status) },
                new OracleParameter() { ParameterName = Schedule_Filter.MIN_CAPACITY, Value = (!string.IsNullOrEmpty(model.Filters.MinCapacity) && int.TryParse(model.Filters.MinCapacity, out int minCapacity) ? minCapacity : 0) },
                new OracleParameter() { ParameterName = Schedule_Filter.MAX_CAPACITY, Value = (!string.IsNullOrEmpty(model.Filters.MaxCapacity) && int.TryParse(model.Filters.MaxCapacity, out int maxCapacity) ? maxCapacity : 0) },
                new OracleParameter() { ParameterName = Schedule_Filter.MIN_AVAILABLE_SEATS, Value = (!string.IsNullOrEmpty(model.Filters.MinAvailableSeats) && int.TryParse(model.Filters.MinAvailableSeats, out int minAvailableSeats) ? minAvailableSeats : 0) },
                new OracleParameter() { ParameterName = Schedule_Filter.MAX_AVAILABLE_SEATS, Value = (!string.IsNullOrEmpty(model.Filters.MaxAvailableSeats) && int.TryParse(model.Filters.MaxAvailableSeats, out int maxAvailableSeats) ? maxAvailableSeats : 0) },
                new OracleParameter() { ParameterName = Schedule_Filter.START_DATE, Value = (model.Filters.StartDate != null ? model.Filters.StartDate.Value.Date : null) },
                new OracleParameter() { ParameterName = Schedule_Filter.END_DATE, Value = (model.Filters.EndDate != null ? model.Filters.EndDate.Value.Date : null) },
                new OracleParameter() { ParameterName = Schedule_Filter.SCHEDULED_DATES, Value = GetCommaSeparatedValues(model.Filters.ScheduledDate) } ,
                new OracleParameter() { ParameterName = Schedule_Filter.COURSE_CODES, Value = GetCommaSeparatedValues(model.Filters.CourseCode) },
                new OracleParameter() { ParameterName = Schedule_Filter.COURSE_NAMES, Value = GetCommaSeparatedValues(model.Filters.CourseName) },
                new OracleParameter() { ParameterName = Schedule_Filter.NOTES, Value = (!string.IsNullOrWhiteSpace(model.Filters.Notes) ? model.Filters.Notes : string.Empty) },
                new OracleParameter() { ParameterName = Schedule_Filter.LOCATION, Value = (!string.IsNullOrWhiteSpace(model.Filters.Location) ? model.Filters.Location : string.Empty) },
                new OracleParameter() { ParameterName = Schedule_Filter.TRAINERS, Value = GetCommaSeparatedValues(model.Filters.Trainer) },
                new OracleParameter() { ParameterName = Schedule_Filter.PROVIDERS, Value = GetCommaSeparatedValues(model.Filters.ProviderId) },
            };
            var dtSchedules = await Task.FromResult(_oracleRepository.GetDataTable(Schedule_SP.SP_GET_SCHEDULES, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtSchedules != null && dtSchedules.Rows.Count > 0)
            {
                lstSchedules = GetScheduleListFromDataTable(dtSchedules);
                totalRecords = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)parameters.Find(param => param.ParameterName == Database_Parameter.TOTAL_RECORD).Value).Value);
            }
            return new GetScheduleResponseModel()
            {
                Data = _mapper.Map<List<ViewScheduleModel>>(lstSchedules),
                TotalRecords = totalRecords
            };
        }
        public async Task<Schedule> GetByIdAsync(string scheduleId)
        {
            Schedule schedule = null;
            var parameters = new List<OracleParameter> {
                new OracleParameter(Schedule_Parameter.SCHEDULE_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) ,
                new OracleParameter() { ParameterName = Schedule_Parameter.SCHEDULE_ID, Value = scheduleId }
            };
            var dtSchedule = await Task.FromResult(_oracleRepository.GetDataTable(Schedule_SP.SP_GET_SCHEDULE_BY_ID, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtSchedule != null && dtSchedule.Rows.Count == 1)
            {
                schedule = GetScheduleFromDataRow(dtSchedule.Rows[0]);
                if (schedule != null)
                {
                    schedule.RosterCount = 0;
                    schedule.RosterStatusCount = new List<KeyValuePair<string, int>>();
                    var rosterResponse = await _rosterData.GetAllAsync(new GetRosterRequestModel() { ParentId = schedule.ScheduleId });
                    if (rosterResponse != null && rosterResponse.HasData)
                    {
                        schedule.Rosters = _mapper.Map<List<Roster>>(rosterResponse.Data);
                        schedule.RosterCount = rosterResponse.Data.Count;
                        schedule.RosterStatusCount = rosterResponse.Data.GroupBy(schedule => schedule.Status).Select(group => new KeyValuePair<string, int>(group.Key, group.Count())).ToList();
                    }
                }
            }
            return schedule;
        }
        public async Task<bool> DeleteAsync(string scheduleId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Schedule_Parameter.SCHEDULE_ID, Value = scheduleId },
            };
            await _oracleRepository.Delete(Schedule_SP.SP_DELETE_SCHEDULE, CommandType.StoredProcedure, parameters.ToArray());
            return true;
        }

        public async Task<object> AddUpdateRosterCopyAsync(string scheduleId, RosterCopyRequestModel model)
        {
            object filePath = null;

            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = File_Parameter.SCHEDULE_ID, Value = scheduleId },
                new OracleParameter(){ ParameterName = File_Parameter.FILE_NAME, Value = model.FileName },
                new OracleParameter(){ ParameterName = File_Parameter.FILE_SIZE, Value = model.FileSize },
                new OracleParameter(){ ParameterName = File_Parameter.FILE_TYPE, Value = model.FileType },
                new OracleParameter(){ ParameterName = File_Parameter.FILE_PATH, Value = model.FilePath },
                new OracleParameter(){ ParameterName = File_Parameter.FILE_NEW_PATH, Direction = ParameterDirection.Output, OracleDbType = OracleDbType.Varchar2,  Size = 500  },
            };

            await _oracleRepository.Insert(Schedule_SP.SP_INSERT_ROSTER_COPY, CommandType.StoredProcedure, parameters.ToArray());
            filePath = parameters.Single(parameter => parameter.ParameterName == File_Parameter.FILE_NEW_PATH).Value;
            return filePath;
        }
        public async Task<Files> GetRosterCopyAsync(string scheduleId)
        {
            Files files = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter() { ParameterName = File_Parameter.SCHEDULE_ID, Value = scheduleId },
                new OracleParameter(File_Parameter.FILE_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtFiles = await Task.FromResult(_oracleRepository.GetDataTable(Schedule_SP.SP_GET_ROSTER_COPY, CommandType.StoredProcedure, parameters.ToArray()));

            if (dtFiles != null && dtFiles.Rows.Count == 1)
            {
                var drFile = dtFiles.Rows[0];
                files = new Files()
                {

                    FileId = Convert.ToString(drFile[File_Column.FILE_ID]),
                    FileName = Convert.ToString(drFile[File_Column.FILE_NAME]),
                    FileSize = Convert.ToInt64(drFile[File_Column.FILE_SIZE]),
                    FileType = Convert.ToString(drFile[File_Column.FILE_TYPE]),
                    FilePath = Convert.ToString(drFile[File_Column.FILE_PATH])
                };
            }
            return files;
        }
        public async Task<bool> DeleteRosterCopyAsync(string fileId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = File_Parameter.FILE_ID, Value = fileId },
                new OracleParameter(){ ParameterName = File_Parameter.FILE_CATEGORY, Value = "FILE" }
            };
            await _oracleRepository.Delete(Schedule_SP.SP_DELETE_ROSTER_COPY, CommandType.StoredProcedure, parameters.ToArray());

            return true;
        }

        #region Email Template
        public EmailNotification CreateEmailNotification(EmailTemplateModel emailTemplate, string employeeName, string primaryEmail, string secondaryEmail, string courseName,
            string scheduleDate, string scheduleTime, string location, string trainer, string expiryDate = "", string providerFullName = "", string rosterListUrl = "")
        {
            if (emailTemplate != null && !string.IsNullOrEmpty(primaryEmail))
            {
                if (emailTemplate != null)
                {
                    var companyName = _appSettings.Communications.CompanyName;
                    var serviceDeskEmail = _appSettingData.GetValue(AppSetting_Keys.SERVICE_DESK_EMAILID);

                    EmailNotification emailNotification = EmailNotification.Create(emailTemplate);
                    switch (emailTemplate.TemplateName)
                    {
                        case Email_Template.TRAINING_SESSION_CANCELLATION:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDateTime}", $"{scheduleDate} {scheduleTime}").Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_COMPLETION:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{CompletionDate}", scheduleDate).Replace("{ExpirationDate}", expiryDate).Replace("{Provider}", providerFullName).Replace("{ServiceDeskEmail}", serviceDeskEmail).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.GENERATE_CERTIFICATE_PROCESS_END:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDateTime}", scheduleDate).Replace("{RosterListUrl}", rosterListUrl);
                            break;
                    }

                    emailNotification.ToEmailId = (primaryEmail + (!string.IsNullOrEmpty(secondaryEmail) ? $";{secondaryEmail}" : string.Empty)).TrimEnd(';');
                    return emailNotification;
                }
            }
            return null;
        }
        #endregion

        #region Helper
        private List<OracleParameter> GetParameters(AddUpdateScheduleRequestModel model, bool isInsert, string lastModifiedBy)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Schedule_Parameter.SCHEDULE_DATE, Value = model.ScheduledDate },
                new OracleParameter(){ ParameterName = Schedule_Parameter.SCHEDULE_TIME, Value = ConvertTime(model.ScheduledTime) },
                new OracleParameter(){ ParameterName = Schedule_Parameter.SCHEDULE_LOCATION, Value = model.Location },
                new OracleParameter(){ ParameterName = Schedule_Parameter.SCHEDULE_TRAINERS, Value = model.Trainer },
                new OracleParameter(){ ParameterName = Schedule_Parameter.SCHEDULE_CAPACITY, Value = model.Capacity },
                new OracleParameter(){ ParameterName = Schedule_Parameter.SCHEDULE_STATUS_ID, Value = model.StatusId },
                new OracleParameter(){ ParameterName = Schedule_Parameter.SCHEDULE_NOTES, Value = model.Notes },
                new OracleParameter(){ ParameterName = Schedule_Parameter.SCHEDULE_PROVIDERID, Value = model.ProviderId },
            };

            if (isInsert)
            {
                parameters.Add(new OracleParameter() { ParameterName = Schedule_Parameter.SCHEDULE_COURSE_ID, Value = model.CourseId });
            }
            else
            {
                parameters.Add(new OracleParameter() { ParameterName = Schedule_Parameter.SCHEDULE_ID, Value = model.ScheduleId });
            }

            return parameters;
        }
        private List<Schedule> GetScheduleListFromDataTable(DataTable dtSchedule)
        {
            if (dtSchedule == null || dtSchedule.Rows.Count == 0)
                return null;

            return (from DataRow drSchedule in dtSchedule.Rows.Cast<DataRow>() select GetScheduleFromDataRow(drSchedule)).ToList();
        }
        private Schedule GetScheduleFromDataRow(DataRow drSchedule)
        {
            if (drSchedule == null)
                return null;

            Schedule Schedule = new Schedule()
            {
                ScheduleId = Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_ID]),
                CourseId = Convert.ToString(drSchedule[Schedule_Column.COURSE_ID]),
                CourseName = Convert.ToString(drSchedule[Schedule_Column.COURSE_NAME]).Trim(),
                CourseCode = Convert.ToString(drSchedule[Schedule_Column.COURSE_CODE]).Trim(),
                Notes = Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_NOTES]).Trim(),
                Location = Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_LOCATION]).Trim(),
                ScheduledDate = Convert.ToDateTime(drSchedule[Schedule_Column.SCHEDULE_DATE]),
                ScheduledTime = ConvertTime(Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_TIME]).Trim()),
                Capacity = drSchedule[Schedule_Column.SCHEDULE_CAPACITY] != DBNull.Value ? Convert.ToInt32(drSchedule[Schedule_Column.SCHEDULE_CAPACITY]) : 0,
                AvailableSeats = drSchedule[Schedule_Column.SCHEDULE_AVAILABLE_SEATS] != DBNull.Value ? Convert.ToInt32(drSchedule[Schedule_Column.SCHEDULE_AVAILABLE_SEATS]) : 0,
                ProviderId = Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_PROVIDER_ID]),
                ProviderCode = Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_PROVIDER_CODE]).Trim(),
                ProviderName = Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_PROVIDER_NAME]).Trim(),
                Trainer = Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_TRAINERS]).Trim(),
                StatusId = Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_STATUS_ID]),
                Status = Convert.ToString(drSchedule[Schedule_Column.SCHEDULE_STATUS]),
                FileId = Convert.ToString(drSchedule[Schedule_Column.FILE_ID]),
                CourseAttachment = Convert.ToString(drSchedule[Schedule_Column.COURSE_ATTACHMENTS]),
                DisableGenerateCertificate = "Y"
            };

            return Schedule;
        }
        private TimeOnly ConvertTime(string scheduledTime)
        {
            if (string.IsNullOrEmpty(scheduledTime))
                scheduledTime = "0000";
            if (scheduledTime.Length < 4)
                scheduledTime = scheduledTime.PadLeft(4, '0');
            if (scheduledTime.Contains(":"))
                scheduledTime = scheduledTime.Replace(":", "");

            int hour = Convert.ToInt16(scheduledTime.Substring(0, 2)), minute = Convert.ToInt16(scheduledTime.Substring(2, 2));

            return new TimeOnly(hour, minute);
        }
        private string ConvertTime(TimeOnly scheduledTime)
        {
            return $"{scheduledTime.Hour.ToString().PadLeft(2, '0')}{scheduledTime.Minute.ToString().PadLeft(2, '0')}";
        }
        private IQueryable<Schedule> GetScheduleFilteredResult(IQueryable<Schedule> result, GetScheduleRequestModel model)
        {
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.SearchKey))
                {
                    var searchKey = model.SearchKey.ToLower();
                    result = result.Where(column => (column.CourseCode != null && column.CourseCode.ToLower().Contains(searchKey))
                        || (column.CourseName != null && column.CourseName.ToLower().Contains(searchKey))
                        || (column.ProviderCode != null && column.ProviderCode.ToLower().Contains(searchKey))
                        || (column.ProviderName != null && column.ProviderName.ToLower().Contains(searchKey))
                        || (column.ProviderFullName != null && column.ProviderFullName.ToLower().Contains(searchKey))
                        );
                }
                if (model.Filters != null)
                {
                    if (model.Filters.Providers?.Length > 0)
                    {
                        result = result.Where(column => column.ProviderId != null && model.Filters.Providers.Any(value => value.ToLower() == column.ProviderId.ToLower() || value.ToLower() == column.ProviderFullName.ToLower()));
                    }
                    if (model.Filters.Courses?.Length > 0)
                    {
                        result = result.Where(column => column.CourseId != null && model.Filters.Courses.Any(value => value.ToLower() == column.CourseId.ToLower()));
                    }
                    if (model.Filters.Status?.Length > 0)
                    {
                        result = result.Where(column => column.StatusId != null && model.Filters.Status.Any(value => value.ToLower() == column.StatusId.ToLower()));
                    }
                    if (!string.IsNullOrEmpty(model.Filters.MinCapacity) && int.TryParse(model.Filters.MinCapacity, out int minCapacity))
                    {
                        result = result.Where(column => column.Capacity >= minCapacity);
                    }
                    if (!string.IsNullOrEmpty(model.Filters.MaxCapacity) && int.TryParse(model.Filters.MaxCapacity, out int maxCapacity))
                    {
                        result = result.Where(column => column.Capacity <= maxCapacity);
                    }
                    if (!string.IsNullOrEmpty(model.Filters.MinAvailableSeats) && int.TryParse(model.Filters.MinAvailableSeats, out int minAvailableSeats))
                    {
                        result = result.Where(column => column.AvailableSeats >= minAvailableSeats);
                    }
                    if (!string.IsNullOrEmpty(model.Filters.MaxAvailableSeats) && int.TryParse(model.Filters.MaxAvailableSeats, out int maxAvailableSeats))
                    {
                        result = result.Where(column => column.AvailableSeats <= maxAvailableSeats);
                    }
                    if (model.Filters.StartDate != null)
                    {
                        result = result.Where(column => column.ScheduledDate.Date >= model.Filters.StartDate.Value.Date);
                    }
                    if (model.Filters.EndDate != null)
                    {
                        result = result.Where(column => column.ScheduledDate.Date <= model.Filters.EndDate.Value.Date);
                    }
                    if (model.Filters.CourseCode?.Length > 0)
                    {
                        result = result.Where(column => column.CourseCode != null && model.Filters.CourseCode.Any(value => value.ToLower() == column.CourseCode.ToLower()));
                    }
                    if (model.Filters.CourseName?.Length > 0)
                    {
                        result = result.Where(column => column.CourseName != null && model.Filters.CourseName.Any(value => value.ToLower() == column.CourseName.ToLower()));
                    }
                    if (!string.IsNullOrWhiteSpace(model.Filters.Notes))
                    {
                        result = result.Where(column => !string.IsNullOrWhiteSpace(column.Notes) && column.Notes.ToLower().Contains(model.Filters.Notes.ToLower()));
                    }
                    if (!string.IsNullOrWhiteSpace(model.Filters.Location))
                    {
                        result = result.Where(column => !string.IsNullOrWhiteSpace(column.Location) && column.Location.ToLower().Contains(model.Filters.Location.ToLower()));
                    }
                    if (model.Filters.AvailableSeats != null)
                    {
                        result = result.Where(column => column.AvailableSeats == model.Filters.AvailableSeats);
                    }
                    if (model.Filters.Capacity != null)
                    {
                        result = result.Where(column => column.Capacity == model.Filters.Capacity);
                    }
                    if (model.Filters.Trainer?.Length > 0)
                    {
                        result = result.Where(column => column.Trainer != null && model.Filters.Trainer.Any(value => value.ToLower() == column.Trainer.ToLower()));
                    }
                    if (model.Filters.ScheduledDate?.Length > 0)
                    {
                        result = result.Where(column => model.Filters.ScheduledDate.Any(value => value == column.ScheduledDate.FormatDate()));
                    }
                }
            }
            return result;
        }
        private IQueryable<Schedule> GetScheduleSortedResult(IQueryable<Schedule> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.DESC;

                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                if (sortColumn == Schedule_Field.COURSE_CODE.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.CourseCode) : result.OrderByDescending(column => column.CourseCode));
                else if (sortColumn == Schedule_Field.SCHEDULED_PROVIDER_CODE.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.ProviderCode) : result.OrderByDescending(column => column.ProviderCode));
                else if (sortColumn == Schedule_Field.SCHEDULED_PROVIDER_NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.ProviderName) : result.OrderByDescending(column => column.ProviderName));
                else if (sortColumn == Schedule_Field.SCHEDULED_PROVIDER_FULL_NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.ProviderFullName) : result.OrderByDescending(column => column.ProviderFullName));
                else if (sortColumn == Schedule_Field.SCHEDULED_TIME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.ScheduledTime) : result.OrderByDescending(column => column.ScheduledTime));
                else
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.ScheduledDate) : result.OrderByDescending(column => column.ScheduledDate));
            }
            return result;
        }
        #endregion    
    }
}
