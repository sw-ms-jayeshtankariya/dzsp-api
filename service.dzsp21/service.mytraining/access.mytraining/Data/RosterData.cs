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
using Course_Column = component.common.model.Struct.MyTraining.Database.Courses.Columns;
using Email_Template = component.common.model.Struct.EPortal.Database.EmailTemplates;
using Files_Column = component.common.model.Struct.MyTraining.Database.Files.Columns;
using Roster_Column = component.common.model.Struct.MyTraining.Database.Rosters.Columns;
using Roster_Field = component.common.model.Struct.MyTraining.Database.Rosters.Fields;
using Roster_Parameter = component.common.model.Struct.MyTraining.Database.Rosters.Parameters;
using Roster_SP = component.common.model.Struct.MyTraining.Database.Rosters.StoredProcedures;
using Schedule_Column = component.common.model.Struct.MyTraining.Database.Schedules.Columns;
using ValuesList_ListName = component.common.model.Struct.MyTraining.Database.ValueList.ListNames;

namespace access.mytraining.Data
{
    public class RosterData : DatabaseHelper, IRosterData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        private readonly IValueListData _valueListData;
        private readonly IAppSettingData _appSettingData;
        private readonly AppSettings _appSettings;
        public RosterData(IOracleRepository oracleRepository, IMapper mapper, IValueListData valueListData, IAppSettingData appSettingData, AppSettings appSettings)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.MY_TRAINING_CONNECTION);
            _mapper = mapper;
            _valueListData = valueListData;
            _appSettingData = appSettingData;
            _appSettings = appSettings;
        }

        #region Roster
        public async Task<int> AddAsync(string scheduleId, string employeeId, string employeeName, string employeeEmail, string employeePhone, string statusId, string createdBy)
        {
            var parameters = new OracleParameter[7]
            {
                    new OracleParameter() { ParameterName = Roster_Parameter.EMPLOYEE_ID, Value = employeeId },
                    new OracleParameter() { ParameterName = Roster_Parameter.STATUS_ID, Value = statusId },
                    new OracleParameter() { ParameterName = Roster_Parameter.SCHEDULE_ID, Value = scheduleId },
                    new OracleParameter() { ParameterName = Roster_Parameter.EMPLOYEE_NAME, Value = (employeeId == "-" ? employeeName : string.Empty) },
                    new OracleParameter() { ParameterName = Roster_Parameter.EMPLOYEE_EMAIL, Value = (employeeId == "-" ? employeeEmail : string.Empty)},
                    new OracleParameter() { ParameterName = Roster_Parameter.EMPLOYEE_PHONE, Value = (employeeId == "-" ? employeePhone : string.Empty)},
                    new OracleParameter() { ParameterName = Roster_Parameter.INSERTED_BY, Value = createdBy }
            };

            await _oracleRepository.Insert(Roster_SP.SP_INSERT_ROSTER, CommandType.StoredProcedure, parameters);
            return 1;
        }
        public async Task<int> UpdateStatusAsync(string rosterId, string statusId)
        {
            var parameters = new OracleParameter[2]
            {
                new OracleParameter() { ParameterName = Roster_Parameter.ROSTER_ID, Value = rosterId },
                new OracleParameter() { ParameterName = Roster_Parameter.STATUS_ID, Value = statusId },
            };
            await _oracleRepository.Update(Roster_SP.SP_UPDATE_ROSTER_STATUS, CommandType.StoredProcedure, parameters);
            return 1;
        }
        public async Task<GetRosterFilterResponseModel> GetFilterAsync(string scheduleId)
        {
            var response = new GetRosterFilterResponseModel();

            List<Task> lstTask = new List<Task> {
                Task.Run(async () =>
                {
                    var rosterResponse = await GetAllAsync(new GetRosterRequestModel(){ ParentId = scheduleId });
                    if (rosterResponse != null && rosterResponse.Data != null && rosterResponse.Data.Any())
                    {
                        response.Annex = rosterResponse.Data.Where(roster => !string.IsNullOrEmpty(roster.AnnexName.Trim())).Select(roster => new FilterValueModel() { Id = roster.AnnexId, Value = roster.AnnexName.Trim() }).DistinctBy(roster => roster.Id).OrderBy(filter => filter.Value).ToList();
                        response.Department = rosterResponse.Data.Where(roster => !string.IsNullOrEmpty(roster.DepartmentName.Trim())).Select(roster => new FilterValueModel() { Id = roster.DepartmentId, Value = roster.DepartmentName.Trim() }).DistinctBy(roster => roster.Id).OrderBy(filter => filter.Value).ToList();
                        response.PLC = rosterResponse.Data.Where(roster => !string.IsNullOrEmpty(roster.PLCName.Trim())).Select(roster => new FilterValueModel() { Id = roster.PLCId, Value = roster.PLCName.Trim() }).DistinctBy(roster => roster.Id).OrderBy(filter => filter.Value).ToList();
                    }
                }),
                Task.Run(async () =>
                {
                    var lstStatus= await _valueListData.GetAllByListNameAsync(ValuesList_ListName.ROSTER_STATUS);
                    if (lstStatus != null && lstStatus.Any())
                    response.Status = lstStatus.Select(frequency => new FilterValueModel() { Id = frequency.Id, Value = frequency.Type }).OrderBy(filter => filter.Value).ToList();
                })
            };
            await Task.WhenAll(lstTask);
            return response;
        }
        public async Task<GetRosterResponseModel> GetAllAsync(GetRosterRequestModel model)
        {
            List<Roster> lstRosters = new List<Roster>();
            var count = 0;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Roster_Parameter.SCHEDULE_ID, Value = model.ParentId },
                new OracleParameter(Roster_Parameter.ROSTER_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtRosters = await Task.FromResult(_oracleRepository.GetDataTable(Roster_SP.SP_GET_ROSTERS, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtRosters != null && dtRosters.Rows.Count > 0)
            {
                lstRosters = GetRosterListFromDataTable(dtRosters);
                count = lstRosters.Count;
                if (model != null)
                {
                    var result = GetRosterFilteredResult(lstRosters.AsQueryable(), model);
                    if (result != null)
                    {
                        count = result.Count();
                        result = GetRosterSortedResult(result, model.SortColumn, model.SortDirection);
                        result = GetPaginationResult<Roster>(result, model.PageIndex, model.PageSize);
                        lstRosters = result.ToList();
                    }
                }
            }
            return new GetRosterResponseModel()
            {
                Data = _mapper.Map<List<ViewRosterModel>>(lstRosters),
                TotalRecords = count
            };
        }
        public async Task<Roster> GetByIdAsync(string rosterId)
        {
            Roster Roster = null;
            var parameters = new List<OracleParameter> {
                new OracleParameter(Roster_Parameter.ROSTER_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) ,
                new OracleParameter() { ParameterName = Roster_Parameter.ROSTER_ID, Value = rosterId}
            };
            var dtRoster = await Task.FromResult(_oracleRepository.GetDataTable(Roster_SP.SP_GET_ROSTER, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtRoster != null && dtRoster.Rows.Count == 1)
            {
                Roster = GetRosterFromDataRow(dtRoster.Rows[0]);
            }
            return Roster;
        }
        public async Task<Roster> GetByEmailAsync(string scheduleId, string email)
        {
            Roster Roster = null;
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = Roster_Parameter.SCHEDULE_ID, Value = scheduleId},
                new OracleParameter() { ParameterName = Roster_Parameter.EMPLOYEE_EMAIL, Value = email},
                new OracleParameter(Roster_Parameter.ROSTER_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output) ,
            };
            var dtRoster = await Task.FromResult(_oracleRepository.GetDataTable(Roster_SP.SP_GET_ROSTER, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtRoster != null && dtRoster.Rows.Count == 1)
            {
                Roster = GetRosterFromDataRow(dtRoster.Rows[0]);
            }
            return Roster;
        }
        public async Task<bool> DeleteAsync(string rosterId, string scheduleId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Roster_Parameter.ROSTER_ID, Value = rosterId },
                new OracleParameter(){ ParameterName = Roster_Parameter.SCHEDULE_ID, Value = scheduleId },
            };
            await _oracleRepository.Delete(Roster_SP.SP_DELETE_ROSTER, CommandType.StoredProcedure, parameters.ToArray());
            return true;
        }
        public async Task<int> GetCount(string scheduleId)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Roster_Parameter.SCHEDULE_ID, Value = scheduleId },
                new OracleParameter(Roster_Parameter.ROSTER_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtRosters = await Task.FromResult(_oracleRepository.GetDataTable(Roster_SP.SP_GET_ROSTERS, CommandType.StoredProcedure, parameters.ToArray()));
            return dtRosters != null ? dtRosters.Rows.Count : 0;
        }
        public async Task<GetRosterEmployeeResponseModel> GetAllEmployeeAsync(GetRosterEmployeeRequestModel model)
        {
            var count = 0;
            var data = new List<ViewRosterEmployeeModel>();
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = Roster_Parameter.SCHEDULE_ID, Value = model.ScheduleId },
                new OracleParameter(){ ParameterName = Roster_Parameter.ANNEX_KEY, Value = !string.IsNullOrEmpty(model.Annex) ? model.Annex : string.Empty },
                new OracleParameter(){ ParameterName = Roster_Parameter.DEP_KEY, Value = !string.IsNullOrEmpty(model.Department) ? model.Department : string.Empty },
                new OracleParameter(Roster_Parameter.EMPLOYEE_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output)
            };

            var dtEmployeesForRoster = await Task.FromResult(_oracleRepository.GetDataTable(Roster_SP.SP_GET_EMPLOYEE_FOR_ROSTER, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtEmployeesForRoster != null && dtEmployeesForRoster.Rows.Count > 0)
            {
                count = dtEmployeesForRoster.Rows.Count;
                for (int iEmployeeRow = 0; iEmployeeRow < dtEmployeesForRoster.Rows.Count; iEmployeeRow++)
                {
                    var drEmployeeForRoster = dtEmployeesForRoster.Rows[iEmployeeRow];
                    var employeeId = Convert.ToString(drEmployeeForRoster[Roster_Column.EMPLOYEE_ID]);
                    if (!data.Exists(empl => empl.EmployeeId == employeeId))
                    {
                        data.Add(new ViewRosterEmployeeModel()
                        {
                            EmployeeId = employeeId,
                            EmployeeName = Convert.ToString(drEmployeeForRoster[Roster_Column.EMPLOYEE_NAME]).Trim(),
                            PrimaryEmail = Convert.ToString(drEmployeeForRoster[Roster_Column.EMPLOYEE_EMAIL]).Trim(),
                            SecondaryEmail = Convert.ToString(drEmployeeForRoster[Roster_Column.EMPLOYEE_SECOND_EMAIL]).Trim(),
                            PhoneNumber = Convert.ToString(drEmployeeForRoster[Roster_Column.EMPLOYEE_PHONE]).Trim(),
                        });
                    }
                }
            }
            return new GetRosterEmployeeResponseModel()
            {
                Data = data,
                TotalRecords = count
            };
        }
        public async Task<int> UpdateEmailNotifyAsync(string rosterIds, string status)
        {
            var parameters = new OracleParameter[2]
            {
                new OracleParameter() { ParameterName = Roster_Parameter.ROSTER_ID, Value = rosterIds },
                new OracleParameter() { ParameterName = Roster_Parameter.NOTIFY_EMAIL, Value = status },
            };
            await _oracleRepository.Update(Roster_SP.SP_UPDATE_ROSTER_EMAIL_NOTIFY, CommandType.StoredProcedure, parameters);
            return 1;
        }
        private List<Roster> GetRosterListFromDataTable(DataTable dtRoster)
        {
            if (dtRoster == null || dtRoster.Rows.Count == 0)
                return null;

            return (from DataRow drRoster in dtRoster.Rows.Cast<DataRow>() select GetRosterFromDataRow(drRoster)).ToList();
        }
        private Roster GetRosterFromDataRow(DataRow drRoster)
        {
            if (drRoster == null)
                return null;

            var roster = new Roster()
            {
                RosterId = Convert.ToString(drRoster[Roster_Column.ROSTER_ID]),
                ScheduleId = Convert.ToString(drRoster[Roster_Column.SCHEDULE_ID]),
                EmployeeId = Convert.ToString(drRoster[Roster_Column.EMPLOYEE_ID]),
                EmployeeName = Convert.ToString(drRoster[Roster_Column.EMPLOYEE_NAME]),
                PrimaryEmail = Convert.ToString(drRoster[Roster_Column.EMPLOYEE_EMAIL]),
                SecondaryEmail = drRoster.Table.Columns.Contains(Roster_Column.EMPLOYEE_SECOND_EMAIL) ? Convert.ToString(drRoster[Roster_Column.EMPLOYEE_SECOND_EMAIL]) : string.Empty,
                PhoneNumber = Convert.ToString(drRoster[Roster_Column.EMPLOYEE_PHONE]),
                PLCId = Convert.ToString(drRoster[Roster_Column.PLC_ID]),
                PLCCode = Convert.ToString(drRoster[Roster_Column.PLC_CODE]),
                PLCName = Convert.ToString(drRoster[Roster_Column.PLC_NAME]),
                AnnexId = Convert.ToString(drRoster[Roster_Column.ANNEX_ID]),
                AnnexNo = Convert.ToString(drRoster[Roster_Column.ANNEX_NO]),
                AnnexName = !string.IsNullOrEmpty(Convert.ToString(drRoster[Roster_Column.ANNEX_ID])) ? $"{Convert.ToString(drRoster[Roster_Column.ANNEX_NO])} - {Convert.ToString(drRoster[Roster_Column.ANNEX_NAME])}" : string.Empty,
                DepartmentId = Convert.ToString(drRoster[Roster_Column.DEPARTMENT_ID]),
                DepartmentName = !string.IsNullOrEmpty(Convert.ToString(drRoster[Roster_Column.DEPARTMENT_ID])) ? $"{Convert.ToString(drRoster[Roster_Column.ANNEX_NO])} - {Convert.ToString(drRoster[Roster_Column.DEPARTMENT_NAME])}" : string.Empty,
                StatusId = Convert.ToString(drRoster[Roster_Column.STATUS_ID]),
                Status = Convert.ToString(drRoster[Roster_Column.STATUS]),
                RosterDate = Convert.ToDateTime(drRoster[Roster_Column.ROSTER_DATE]),
                CourseEmployeeId = Convert.ToString(drRoster[Roster_Column.COURSE_EMPLOYEE_ID]),
                CourseId = Convert.ToString(drRoster[Schedule_Column.COURSE_ID]),
                Attachment = Convert.ToString(drRoster[Course_Column.COURSE_ATTACHMENT]),
                Classification = Convert.ToString(drRoster[Course_Column.COURSE_CLASSIFICATION]),
                Location = Convert.ToString(drRoster[Schedule_Column.SCHEDULE_LOCATION]),
                ExpiryDate = drRoster[Roster_Column.COURSE_EXPIRY_DATE] != System.DBNull.Value ? Convert.ToDateTime(drRoster[Roster_Column.COURSE_EXPIRY_DATE]) : null,
                FileId = Convert.ToString(drRoster[Files_Column.FILE_ID]),
                FileName = Convert.ToString(drRoster[Files_Column.FILE_NAME]),
                FilePath = Convert.ToString(drRoster[Files_Column.FILE_PATH]),
                NotifyEmail = drRoster.Table.Columns.Contains(Roster_Column.NOTIFY_EMAIL) && !string.IsNullOrEmpty(Convert.ToString(drRoster[Roster_Column.NOTIFY_EMAIL])) ? Convert.ToString(drRoster[Roster_Column.NOTIFY_EMAIL]) : "N",
            };

            return roster;
        }
        private IQueryable<Roster> GetRosterFilteredResult(IQueryable<Roster> result, GetRosterRequestModel model)
        {
            if (model != null)
            {
                if (!string.IsNullOrEmpty(model.SearchKey))
                {
                    var searchKey = model.SearchKey.ToLower();
                    result = result.Where(column => (column.EmployeeName != null && column.EmployeeName.ToLower().Contains(searchKey))
                        || (column.PrimaryEmail != null && column.PrimaryEmail.ToLower().Contains(searchKey))
                        || (column.PhoneNumber != null && column.PhoneNumber.ToLower().Contains(searchKey)));
                }
                if (model.Filters != null)
                {
                    if (model.Filters.Annex?.Length > 0)
                    {
                        result = result.Where(column => column.AnnexId != null && model.Filters.Annex.Any(value => value.ToLower() == column.AnnexId.ToLower()));
                    }
                    if (model.Filters.Department?.Length > 0)
                    {
                        result = result.Where(column => column.DepartmentId != null && model.Filters.Department.Any(value => value.ToLower() == column.DepartmentId.ToLower()));
                    }
                    if (model.Filters.PLC?.Length > 0)
                    {
                        result = result.Where(column => column.PLCId != null && model.Filters.PLC.Any(value => value.ToLower() == column.PLCId.ToLower()));
                    }
                }
            }
            return result;
        }
        private IQueryable<Roster> GetRosterSortedResult(IQueryable<Roster> result, string sortColumn, string sortDirection)
        {
            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                if (!(sortDirection.ToLower() == DatabaseOrderBy.ASC.ToLower() || sortDirection == DatabaseOrderBy.DESC.ToLower()))
                    sortDirection = DatabaseOrderBy.ASC;

                sortColumn = sortColumn.ToLower();
                sortDirection = sortDirection.ToLower();
                var databaseOrderByASC = DatabaseOrderBy.ASC.ToLower();

                if (sortColumn == Roster_Field.ANNEX_NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.AnnexName) : result.OrderByDescending(column => column.AnnexName));
                else if (sortColumn == Roster_Field.DEPARTMENT_NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.DepartmentName) : result.OrderByDescending(column => column.DepartmentName));
                else if (sortColumn == Roster_Field.EMPLOYEE_ID.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.EmployeeId) : result.OrderByDescending(column => column.EmployeeId));
                else if (sortColumn == Roster_Field.EMPLOYEE_PHONE.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.PhoneNumber) : result.OrderByDescending(column => column.PhoneNumber));
                else if (sortColumn == Roster_Field.EMPLOYEE_EMAIL.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.PrimaryEmail) : result.OrderByDescending(column => column.PrimaryEmail));
                else if (sortColumn == Roster_Field.PLC_NAME.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.PLCName) : result.OrderByDescending(column => column.PLCName));
                else if (sortColumn == Roster_Field.STATUS.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.Status) : result.OrderByDescending(column => column.Status));
                else if (sortColumn == Roster_Field.ROSTER_DATE.ToLower())
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.RosterDate) : result.OrderByDescending(column => column.RosterDate));
                else
                    result = (sortDirection == databaseOrderByASC ? result.OrderBy(column => column.EmployeeName) : result.OrderByDescending(column => column.EmployeeName));
            }
            return result;
        }
        #endregion

        #region Email Template
        public EmailNotification CreateEmailNotification(EmailTemplateModel emailTemplate, string employeeName, string primaryEmail, string secondaryEmail, string courseName, string scheduleDate, string scheduleTime, string location, string trainer)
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
                        case Email_Template.TRAINING_ROSTER_ADDED:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ScheduleTime}", scheduleTime).Replace("{Location}", location).Replace("{Trainer}", trainer).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_ATTENDED:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ScheduleTime}", scheduleTime).Replace("{Location}", location).Replace("{Trainer}", trainer).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_MISSED:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ScheduleTime}", scheduleTime).Replace("{Location}", location).Replace("{Trainer}", trainer).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_REMOVED:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ScheduleTime}", scheduleTime).Replace("{Location}", location).Replace("{Trainer}", trainer).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_GENERATE_CERTIFICATE:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ServiceDeskEmail}", serviceDeskEmail).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_UPLOAD_CERTIFICATE:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ServiceDeskEmail}", serviceDeskEmail).Replace("{CompanyName}", companyName);
                            break;
                        case Email_Template.TRAINING_ROSTER_UPLOAD_ACKNOWLEDGEMENT:
                            emailNotification.Message = emailNotification.Message.Replace("{EmployeeName}", employeeName).Replace("{CourseName}", courseName).Replace("{ScheduleDate}", scheduleDate).Replace("{ServiceDeskEmail}", serviceDeskEmail).Replace("{CompanyName}", companyName);
                            break;
                    }

                    emailNotification.ToEmailId = (primaryEmail + (!string.IsNullOrEmpty(secondaryEmail) ? $";{secondaryEmail}" : string.Empty)).TrimEnd(';');
                    return emailNotification;
                }
            }
            return null;
        }
        #endregion
    }
}
