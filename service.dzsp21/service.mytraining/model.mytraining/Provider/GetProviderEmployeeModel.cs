using component.common.model;

namespace model.mytraining
{
    public class GetProviderEmployeeRequestModel : GridPaginationRequestModel
    {
        public string ParentId { get; set; }
    }

    public class GetProviderEmployeeResponseModel : GridPaginationResponseModel<ViewProviderEmployeeModel>
    {

    }
}
