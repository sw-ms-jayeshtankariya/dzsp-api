using component.common.model;
namespace model.portal
{
    public class GetGroupApproverRequestModel : GridPaginationRequestModel
    {
        public GetGroupApproverFilterRequestModel Filters { get; set; }
    }
    public class GetGroupApproverFilterRequestModel
    {
        public string[] GroupTypes { get; set; }
    }

    public class GetGroupApproverResponseModel : GridPaginationResponseModel<ViewGroupApproverModel>
    {

    }
}
