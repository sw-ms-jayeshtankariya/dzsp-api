using System.Collections.Generic;

namespace model.mytraining
{
    public class RosterRequestModel
    {
        public string ScheduleId { get; set; }
        public List<RosterRequest> Rosters { get; set; }
        public string StatusId { get; set; }
        public string Status { get; set; }
    }

    public class RosterRequest
    {
        public string RosterId { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string PrimaryEmail { get; set; }
        public string SecondaryEmail { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class AddUpdateRosterRequestModel : RosterRequestModel
    {

    }
    public class DeleteRosterRequestModel : RosterRequestModel
    {

    }
    public class RosterResponseModel
    {
        public bool Success { get; set; }
    }
}
