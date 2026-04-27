using access.mytraining.Interface;

using AutoMapper;

using component.authentication;
using component.common.model;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.sessiontoken;

using engine.mytraining.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;
using static component.helper.EnumHelper;
using Users_Field = component.common.model.Struct.EPortal.Database.Users.Field;

namespace engine.mytraining
{
    public class UserEngine : ValidationHelper, IUserEngine
    {
        #region Properties
        private readonly IUserData _userData;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly UserApplicationAccess _userApplicationAccess;
        #endregion

        public UserEngine(IUserData userData, ISessionTokenHandler sessionTokenHandler, ITokenService tokenService, IMapper mapper, UserApplicationAccess userApplicationAccess)
        {
            _userData = userData;
            _sessionTokenHandler = sessionTokenHandler;
            _tokenService = tokenService;
            _mapper = mapper;
            _userApplicationAccess = userApplicationAccess;
        }

        public async Task<AuthenticationResult> AuthenticateAsync()
        {
            var user = await _userData.GetByIdAsync(_sessionTokenHandler.SessionToken.EmployeeId);
            if (user != null)
            {
                var userModel = _mapper.Map<UserModel>(user);
                List<ApplicationModel> applications = null;
                if (_userApplicationAccess.HasValue(user.EmployeeId))
                    applications = _userApplicationAccess.GetValue(user.EmployeeId);
                else
                {
                    applications = await _userData.GetUserRoleApplicationModels(user.EmployeeId);
                    _userApplicationAccess.Add(userModel.EmployeeId, applications);
                }
                if (applications.Exists(application => application.AppId == (int)ApplicationEnum.MyTraining))
                {
                    userModel.IsPKILogin = _sessionTokenHandler.SessionToken.IsPKILogin;
                    return await Task.FromResult(_tokenService.GenerateToken(userModel, applications));
                }
            }
            throw new UnauthorizedCustomException(CommonException.UNAUTHORIZED, CommonException.UNAUTHORIZED);
        }

        public async Task<bool> LogoutAsync(LogoutModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Users_Field.EMPLOYEE_ID, model.EmployeeId);
            _validateRequiredField(Users_Field.EMPLOYEE_NAME, model.EmployeeName);

            _userApplicationAccess.Remove(model.EmployeeId);
            return await Task.FromResult(true);
        }

        public async Task<GetUserResponseModel> GetAllAsync(GetUserRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            return await _userData.GetAllAsync(model);
        }
        public async Task<ViewUserModel> GetAsync(string employeeId)
        {
            _validateRequiredField(Users_Field.EMPLOYEE_ID, employeeId);

            var user = await _userData.GetByIdAsync(employeeId);
            if (user == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Users_Field.EMPLOYEE_ID);

            //GetEmployeeRoleResponseModel data = await _employeeRoleData.GetEmployeeRoleByEmployeeIdRoleId(employeeId: employeeId);
            //user.Roles = (data != null && data.EmployeeRoles.Any()) ? _mapper.Map<List<EmployeeRole>>(data.EmployeeRoles) : null;

            return _mapper.Map<ViewUserModel>(user);
        }
    }
}
