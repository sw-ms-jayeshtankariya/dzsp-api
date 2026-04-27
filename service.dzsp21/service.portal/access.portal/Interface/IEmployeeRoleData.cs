using component.common.model;
using component.common.model.EPortal.Entity;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IEmployeeRoleData
    {
        Task<GetEmployeeRoleResponseModel> GetAutoAssignEmployeeRole();
        Task<GetEmployeeRoleResponseModel> GetEmployeeRoleByEmployeeIdRoleId(int? roleId = null, string employeeId = null);
        Task<int> DeleteEmployeeRoleByRoleId(int roleId);
        Task<int> UpsertRoleModuleAsync(List<EmployeeRole> employeeRoles);
    }
}
