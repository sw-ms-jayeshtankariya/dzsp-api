using component.common.model;
using System.Collections.Generic;

namespace model.mytraining
{
    public class GetEmployeeRequestModel : GridPaginationRequestModel
    {
        public string ParentId { get; set; }
        public GetEmployeeFilterRequestModel Filters { get; set; }
    }
    public class GetEmployeeFilterRequestModel
    {
        public string[] Annexes { get; set; }
        public string[] Departments { get; set; }
        public string[] PLCs { get; set; }
        public string[] Supervisors { get; set; }
        public string[] Classes { get; set; }
        public string[] Status { get; set; }
        public string[] CurrentUserDepartments { get; set; }
    }
    public class GetEmployeeResponseModel : GridPaginationResponseModel<ViewEmployeeModel>
    {
    }

    public class GetEmployeeFilterResponseModel
    {
        public List<FilterValueModel> Annexes { get; set; }
        public List<FilterValueModel> Departments { get; set; }
        public List<FilterValueModel> PLCs { get; set; }
        public List<FilterValueModel> Supervisors { get; set; }
        public List<FilterValueModel> Classes { get; set; }
    }

    public class GetEmployeeFilterModel
    {
        public string DepartmentKeys { get; set; }
    }
}
