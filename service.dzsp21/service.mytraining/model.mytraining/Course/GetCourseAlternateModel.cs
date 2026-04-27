using component.common.model;

namespace model.mytraining
{
    public class GetCourseAlternateRequestModel : GridPaginationRequestModel
    {
        public string CourseId { get; set; }
    }

    public class GetCourseAlternateResponseModel : GridPaginationResponseModel<ViewCourseAlternateModel>
    {

    }
}
