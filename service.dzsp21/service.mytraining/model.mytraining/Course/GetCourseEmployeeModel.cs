using component.common.model;

namespace model.mytraining
{
    public class GetCourseEmployeeRequestModel : GridPaginationRequestModel
    {
        public string ParentId { get; set; }
        public GetCourseEmployeeFilterRequestModel Filters { get; set; }
    }
    public class GetCourseEmployeeFilterRequestModel
    {

    }
    public class GetCourseEmployeeResponseModel : GridPaginationResponseModel<ViewCourseEmployeeModel>
    {

    }

    public class GetCourseEmployeeFilterResponseModel
    {

    }
}
