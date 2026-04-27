
using component.common.model;
using Microsoft.AspNetCore.Mvc;
/// <summary>
/// Custom Atuh.
/// </summary>
public class CustomAuthorizeAttribute : TypeFilterAttribute
{
    public string ActionName { get; set; }
    public CustomAuthorizeAttribute() : base(typeof(AuthorizeActionFilter))
    {
        Arguments = new object[] { new PermisssionModel[] { } };
    }
    public CustomAuthorizeAttribute(int applicationId, int moduleId, int isView = 0, int isAdd = 0, int isEdit = 0, int isDelete = 0, bool isAdmin = false) : base(typeof(AuthorizeActionFilter))
    {
        Arguments = new object[] { new PermisssionModel[] { new PermisssionModel() { AppId = applicationId, ModuleId = moduleId, IsView = isView, IsAdd = isAdd, IsEdit = isEdit, IsDelete = isDelete, IsAdmin = isAdmin } } };
    }
    public CustomAuthorizeAttribute(int applicationId, int[] moduleId, int isView = 0, int isAdd = 0, int isEdit = 0, int isDelete = 0, bool isAdmin = false) : base(typeof(AuthorizeActionFilter))
    {
        var data = new PermisssionModel[moduleId.Length];
        for (int iModule = 0; iModule < moduleId.Length; iModule++)
        {
            data[iModule] = new PermisssionModel() { AppId = applicationId, ModuleId = moduleId[iModule], IsView = isView, IsAdd = isAdd, IsEdit = isEdit, IsDelete = isDelete, IsAdmin = isAdmin };
        }
        Arguments = new object[] { data };
    }
    public CustomAuthorizeAttribute(PermisssionModel[] applicationModuleAccess) : base(typeof(AuthorizeActionFilter))
    {
        Arguments = new object[] { applicationModuleAccess };
    }
}
