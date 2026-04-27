using component.common.model;
using component.sessiontoken;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

using System.Linq;
using System.Threading.Tasks;

/// <summary>
/// Authorize Action Filter
/// </summary>
public class AuthorizeActionFilter : IAsyncAuthorizationFilter
{
    private readonly ISessionTokenHandler _sessionTokenHandler;
    private readonly PermisssionModel[] _applicationPermisssionModel;
    private readonly UserApplicationAccess _userApplicationAccess;

    /// <summary>
    /// Authorize filter
    /// </summary>
    /// <param name="sessionTokenHandler"></param>      
    public AuthorizeActionFilter(ISessionTokenHandler sessionTokenHandler, UserApplicationAccess userApplicationAccess, PermisssionModel[] applicationPermisssionModel)
    {
        _sessionTokenHandler = sessionTokenHandler;
        _applicationPermisssionModel = applicationPermisssionModel;
        _userApplicationAccess = userApplicationAccess;
    }

    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var descriptor = context?.ActionDescriptor as ControllerActionDescriptor;

        if (descriptor == null)
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        if (descriptor.MethodInfo.CustomAttributes.FirstOrDefault(x => x.AttributeType.FullName.Contains("AllowAnonymousAttribute")) != null)
        {
            return Task.CompletedTask;
        }

        if (string.IsNullOrEmpty(_sessionTokenHandler?.SessionToken?.EmployeeId))
        {
            context.Result = new UnauthorizedResult();
        }

        if (_applicationPermisssionModel != null && _applicationPermisssionModel.Length > 0)
        {
            var employeeId = _sessionTokenHandler.SessionToken.EmployeeId;
            if (_userApplicationAccess == null || !_userApplicationAccess.HasValue(employeeId))
            {
                context.Result = new UnauthorizedResult();
            }
            else
            {
                var _userApplicationModuleAccess = _userApplicationAccess.GetValue(employeeId);
                var success = false;
                for (int iApplicationAccess = 0; iApplicationAccess < _applicationPermisssionModel.Length; iApplicationAccess++)
                {
                    if (_userApplicationModuleAccess.Exists(application => application.AppId == _applicationPermisssionModel[iApplicationAccess].AppId))
                    {
                        var permissionModel = _applicationPermisssionModel[iApplicationAccess];

                        var userApplicationAccess = _userApplicationModuleAccess.Single(application => application.AppId == permissionModel.AppId);
                        var userApplicationModules = userApplicationAccess.Modules;
                        if (permissionModel.IsAdmin)
                        {
                            if (userApplicationAccess.IsAdmin)
                            {
                                success = true;
                            }
                            else
                            {
                                break;
                            }
                        }
                        else if (userApplicationModules != null)
                        {
                            if (userApplicationModules.Exists(module => module.ModuleId == permissionModel.ModuleId
                            && ((permissionModel.IsView == 1 && (module.IsView == 1 || module.IsAdd == 1 || module.IsEdit == 1 || module.IsDelete == 1))
                                || (permissionModel.IsAdd == 1 && module.IsAdd == 1)
                                || (permissionModel.IsEdit == 1 && module.IsEdit == 1)
                                || (permissionModel.IsDelete == 1 && module.IsDelete == 1))))
                            {
                                success = true;
                            }
                            if (success)
                                break;
                        }
                        if (success)
                            break;
                    }
                    if (success)
                        break;
                }
                if (!success)
                {
                    context.Result = new UnauthorizedResult();
                }
            }
        }
        return Task.CompletedTask;
    }
}