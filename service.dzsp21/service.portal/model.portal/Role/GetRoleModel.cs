using component.common.model;
namespace model.portal
{
    public class GetRoleRequestModel : GridPaginationRequestModel
    {
        public GetRoleFilterRequestModel Filters { get; set; }
    }
    public class GetRoleFilterRequestModel
    {
        public int[] Status { get; set; }
        public int[] AppIds { get; set; }
    }

    public class GetRoleResponseModel : GridPaginationResponseModel<ViewRoleModel>
    {

    }
}
