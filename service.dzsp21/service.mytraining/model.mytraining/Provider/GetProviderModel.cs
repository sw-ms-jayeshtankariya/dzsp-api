using component.common.model;

using System.Collections.Generic;

namespace model.mytraining
{
    public class GetProviderRequestModel : GridPaginationRequestModel
    {
        public GetProviderFilterRequestModel Filters { get; set; }
    }
    public class GetProviderFilterRequestModel
    {
        public string[] Codes { get; set; }
        public string[] Names { get; set; }
        public string[] Locations { get; set; }
        public string[] Contacts { get; set; }
        public string[] Phones { get; set; }
        public string[] Emails { get; set; }
        public string[] Types { get; set; }
    }
    public class GetProviderResponseModel : GridPaginationResponseModel<ViewProviderModel>
    {

    }

    public class GetProviderFilterResponseModel
    {
        public List<FilterValueModel> Codes { get; set; }
        public List<FilterValueModel> Names { get; set; }
        public List<FilterValueModel> Locations { get; set; }
        public List<FilterValueModel> Contacts { get; set; }
        public List<FilterValueModel> Phones { get; set; }
        public List<FilterValueModel> Emails { get; set; }
        public List<FilterValueModel> Types { get; set; }
    }
}
