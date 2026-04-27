using component.common.model;

namespace model.portal
{
    public class GetPLCRequestModel : GridPaginationRequestModel
    {
        public GetPLCFilterRequestModel Filters { get; set; }
    }
    public class GetPLCFilterRequestModel
    {
        public string[] Departments { get; set; }
    }
    public class GetPLCResponseModel : GridPaginationResponseModel<ViewPLCModel>
    {

    }
}
