using component.common.model;

namespace model.mytraining
{
    public class GetRosterEmployeeRequestModel
    {
        public string ScheduleId { get; set; }
        public string Annex { get; set; }
        public string Department { get; set; }
    }

    public class GetRosterEmployeeResponseModel : GridPaginationResponseModel<ViewRosterEmployeeModel>
    {
    }
}
