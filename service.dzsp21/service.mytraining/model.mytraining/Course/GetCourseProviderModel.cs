using component.common.model;

namespace model.mytraining
{
    public class GetCourseProviderRequestModel : GridPaginationRequestModel
    {
        public string CourseId { get; set; }
    }

    public class GetCourseProviderResponseModel : GridPaginationResponseModel<ViewCourseProviderModel>
    {

    }
}
