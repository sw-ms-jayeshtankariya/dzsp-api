using System;
using System.Collections.Generic;

namespace component.common.model
{
    public class GetUserRequestModel : GridPaginationRequestModel
    {
        public GetUserFilterRequestModel Filters { get; set; }
    }


    public class GetUserFilterRequestModel
    {
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string[] FirstNames { get; set; }

        public string[] LastNames { get; set; }

        public string[] PrimaryEmails { get; set; }

        public string[] Annexes { get; set; }

        public string[] Departments { get; set; }

        public string[] JobPositions { get; set; }

        public string[] SupervisorNames { get; set; }

        public string[] Status { get; set; }
    }

    public class GetUserResponseModel : GridPaginationResponseModel<ViewUserModel>
    {

    }

    public class GetUserFilterResponseModel
    {
        public List<FilterValueModel> FirstNames { get; set; }
        public List<FilterValueModel> LastNames { get; set; }
        public List<FilterValueModel> PrimaryEmails { get; set; }
        public List<FilterValueModel> JobPositions { get; set; }
        public List<FilterValueModel> SupervisorNames { get; set; }
        public List<FilterValueModel> Status { get; set; }
        public List<FilterValueModel> Annexes { get; set; }
        public List<FilterValueModel> Departments { get; set; }
    }

}
