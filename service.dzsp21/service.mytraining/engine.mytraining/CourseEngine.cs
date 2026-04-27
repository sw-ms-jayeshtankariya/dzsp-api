using access.mytraining.Interface;
using AutoMapper;
using component.common.model;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.sessiontoken;
using engine.mytraining.Interface;
using model.mytraining;
using System;
using System.IO;
using System.Threading.Tasks;
using static component.helper.EnumHelper;
using Course_Actions = component.common.model.Struct.EPortal.Database.AuditLogs.CourseActions;
using Course_Field = component.common.model.Struct.MyTraining.Database.Courses.Fields;
using Course_Status = component.common.model.Struct.MyTraining.Database.Courses.Status;

namespace engine.mytraining
{
    public class CourseEngine : ValidationHelper, ICourseEngine
    {
        #region Properties
        private readonly ICourseData _courseData;
        private readonly IAuditLogData _auditLogData;
        private readonly IMaterialEngine _materialEngine;
        private readonly IMapper _mapper;
        private readonly ISessionTokenHandler _sessionTokenHandler;

        #endregion

        public CourseEngine(ICourseData courseData, IAuditLogData auditLogData, IMaterialEngine materialEngine, IMapper mapper, ISessionTokenHandler sessionTokenHandler)
        {
            _courseData = courseData;
            _auditLogData = auditLogData;
            _materialEngine = materialEngine;
            _mapper = mapper;
            _sessionTokenHandler = sessionTokenHandler;
        }

        public async Task<AddUpdateCourseResponseModel> AddAsync(AddUpdateCourseRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateModel(model);

            var createdBy = _sessionTokenHandler.SessionToken.EmployeeId;
            var archive = "N";

            var success = false;

            var courseId = await _courseData.AddAsync(model, createdBy, archive);
            if (courseId != null)
            {
                var course = await _courseData.GetByIdAsync(Convert.ToString(courseId), false);
                if (course != null)
                {
                    success = true;

                    model.Id = Convert.ToString(courseId);
                    var courseName = $"{course.Code} - {course.Name}";

                    if (model.AcknowledgementForm != null)
                    {
                        model.AcknowledgementForm.CourseId = model.Id;
                        model.AcknowledgementForm.CourseName = courseName;

                        model.AcknowledgementForm = await AddTrainingMaterial(model.AcknowledgementForm, false);

                        await _courseData.UpdateAsync(model, createdBy, archive, false, null);
                    }

                    if (model.TrainingMaterials == null)
                        model.TrainingMaterials = new AddMaterialRequestModel[0];

                    if (model.TrainingMaterials != null && model.TrainingMaterials.Length > 0)
                    {
                        for (int iTrainingMaterial = 0; iTrainingMaterial < model.TrainingMaterials.Length; iTrainingMaterial++)
                        {
                            if (string.IsNullOrEmpty(model.TrainingMaterials[iTrainingMaterial].FileId))
                            {
                                model.TrainingMaterials[iTrainingMaterial].CourseId = model.Id;
                                model.TrainingMaterials[iTrainingMaterial].CourseName = courseName;
                                await AddTrainingMaterial(model.TrainingMaterials[iTrainingMaterial], false);
                            }
                        }
                    }

                    await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Course_Actions.CREATE, _sessionTokenHandler.SessionToken.FirstName, model.Name)));
                }
            }
            return new AddUpdateCourseResponseModel()
            {
                Success = success,
                CourseId = (success ? Convert.ToString(courseId) : string.Empty)
            };
        }
        public async Task<AddUpdateCourseResponseModel> UpdateAsync(AddUpdateCourseRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            _validateRequiredField(Course_Field.ID, model.Id);
            _validateModel(model);

            var course = await _courseData.GetByIdAsync(model.Id, false);
            if (course == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Course_Field.ID);

            var isScheduleStatusExist = course.ScheduleStatusCount != null && course.ScheduleStatusCount.Exists(schedule => schedule.Key.ToLower() == Course_Status.SCHEDULE.ToLower() && schedule.Value > 0);

            if (course.Status == "N" && model.Status == "Y" && isScheduleStatusExist)
                throw new BadRequestCustomException(CommonException.INVALID_REQUEST, Course_Field.STATUS);

            if ((model.AcknowledgementForm == null && !string.IsNullOrEmpty(course.AcknowledgementFormId))
                || (model.AcknowledgementForm != null && !string.IsNullOrEmpty(course.AcknowledgementFormId) && model.AcknowledgementForm.FileId != course.AcknowledgementFormId))
            {
                await _materialEngine.DeleteAsync(course.AcknowledgementFormId, $"{course.Code} - {course.Name}", false);
            }

            if (model.AcknowledgementForm != null)
            {
                model.AcknowledgementForm.CourseId = model.Id;
                model.AcknowledgementForm.CourseName = $"{course.Code} - {course.Name}";

                model.AcknowledgementForm = await AddTrainingMaterial(model.AcknowledgementForm, false);
            }

            var createdBy = _sessionTokenHandler.SessionToken.EmployeeId;
            var archive = model.Status;

            var count = await _courseData.UpdateAsync(model, createdBy, archive, true, course);
            if (count > 0)
            {
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Course_Actions.UPDATE, _sessionTokenHandler.SessionToken.FirstName, model.Name)));
            }

            return new AddUpdateCourseResponseModel()
            {
                Success = true,
                CourseId = model.Id
            };
        }

        public async Task<ViewCourseModel> GetAsync(string courseId)
        {
            _validateRequiredField(Course_Field.ID, courseId);

            var course = await _courseData.GetByIdAsync(courseId, true);
            if (course == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Course_Field.ID);

            var result = _mapper.Map<ViewCourseModel>(course);

            if (!string.IsNullOrEmpty(course.AcknowledgementFormId))
            {
                try
                {
                    var material = await _materialEngine.GetAsync(course.AcknowledgementFormId);
                    if (material != null)
                    {
                        result.AcknowledgementForm = new FileInfoModel()
                        {
                            FileId = material.FileId,
                            FileName = material.FileName,
                            UniqueName = Path.GetFileName(material.FilePath)
                        };
                    }
                }
                catch { }
            }

            return result;
        }

        public async Task<GetCourseResponseModel> GetAllAsync(GetCourseRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            if (!string.IsNullOrEmpty(model.ProviderId))
                return await _courseData.GetAllCoursesByProviderAsync(model);

            return await _courseData.GetAllCoursesAsync(model);
        }

        public async Task<GetCourseFilterResponseModel> GetFilterAsync()
        {
            return await _courseData.GetFilterAsync();
        }

        public async Task<GetCourseProviderResponseModel> GetAllProviderAsync(GetCourseProviderRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Course_Field.ID, model.CourseId);

            return await _courseData.GetAllProviderAsync(model);
        }

        public async Task<GetCourseEmployeeResponseModel> GetAllCourseEmployeeAsync(GetCourseEmployeeRequestModel model)
        {
            return await _courseData.GetAllCourseEmployeeAsync(model);
        }
        #region Helpers
        private async Task<AddMaterialRequestModel> AddTrainingMaterial(AddMaterialRequestModel model, bool createLog)
        {
            if (model != null && string.IsNullOrEmpty(model.FileId))
            {
                var materialResponse = await _materialEngine.AddAsync(model, createLog);
                if (materialResponse != null && materialResponse.Success && !string.IsNullOrEmpty(materialResponse.MaterialId))
                {
                    model.FileId = materialResponse.MaterialId;
                }
            }
            return model;
        }
        public void _validateModel(AddUpdateCourseRequestModel model)
        {
            _validateRequiredField(Course_Field.CODE, model.Code);
            _validateRequiredField(Course_Field.NAME, model.Name);
            _validateRequiredField(Course_Field.FREQUENCY, model.Frequency);
            _validateRequiredField(Course_Field.CLASSIFICATION, model.Classification);
            //Acknowledgement Form
            _validateRequiredField(Course_Field.PROVIDERS, model.Providers);
            _validateRequiredField(Course_Field.PROVIDER, model.Provider);
            //_validateRequiredField(Course_Field.DETAILS, model.Details);
            //_validateRequiredField(Course_Field.DEPARTMENT, model.Department);
            //_validateRequiredField(Course_Field.JOB_POSITIONS, model.JobPositions);
            //_validateRequiredField(Course_Field.ALTERNATE_COURSES, model.AlternateCourses);
            _validateRequiredField(Course_Field.TYPE, model.Type);
            _validateRequiredField(Course_Field.STATUS, model.Status);
        }
        private AddAuditLogModel GetAuditLogRequestModel(string message, string emplName = "")
        {
            return new AddAuditLogModel()
            {
                EmplName = string.IsNullOrEmpty(emplName) ? (_sessionTokenHandler?.SessionToken?.FirstName ?? "-") : emplName,
                AppId = Convert.ToInt32(ApplicationEnum.MyTraining),
                ModuleId = Convert.ToInt32(ModuleEnum.CourseManagement),
                Activity = message
            };
        }
        #endregion
    }
}
