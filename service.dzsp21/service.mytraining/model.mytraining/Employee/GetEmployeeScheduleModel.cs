using component.common.model;

namespace model.mytraining
{
    public class GetEmployeeScheduleRequestModel : GridPaginationRequestModel
    {
        public string ParentId { get; set; }
    }

    public class GetEmployeeScheduleResponseModel : GridPaginationResponseModel<ViewEmployeeScheduleModel>
    {
    }
}
