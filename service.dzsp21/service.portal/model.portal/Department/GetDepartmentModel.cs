using component.common.model;

namespace model.portal
{
    public class GetDepartmentRequestModel : GridPaginationRequestModel
    {
        public GetDepartmentFilterRequestModel Filters { get; set; }
    }
    public class GetDepartmentFilterRequestModel
    {
        public string[] Annex { get; set; }
    }
    public class GetDepartmentResponseModel : GridPaginationResponseModel<ViewDepartmentModel>
    {
    }
}
