using component.common.model;

namespace model.mytraining
{
    public class GetCoursePLCRequestModel : GridPaginationRequestModel
    {
        public string CourseId { get; set; }
    }

    public class GetCoursePLCResponseModel : GridPaginationResponseModel<ViewCoursePLCModel>
    {

    }
}
