using component.common.model;

namespace model.mytraining
{
    public class GetPLCFileRequestModel : GridPaginationRequestModel
    {
        public string ParentId { get; set; }
        public GetPLCFileFilterRequestModel Filters { get; set; }
    }
    public class GetPLCFileFilterRequestModel
    {

    }
    public class GetPLCFileResponseModel : GridPaginationResponseModel<ViewPLCFileModel>
    {
    }

    public class GetPLCFileFilterResponseModel
    {

    }
}
