using component.common.model;
namespace model.portal
{
    public class GetRoleModuleRequestModel : GridPaginationRequestModel
    {
        //public GetRoleFilterRequestModel Filters { get; set; }
    }
    public class GetRoleModuleFilterRequestModel
    {
        //public int[] Status { get; set; }
        //public int[] AppIds { get; set; }
    }

    public class GetRoleModuleResponseModel : GridPaginationResponseModel<ViewRoleModuleModel>
    {

    }
}
