using System.Collections.Generic;

namespace model.portal
{
    public class GetApplicationResponseModel
    {
        public List<GetApplicationModel> Data { get; set; }
    }
    public class GetApplicationModel
    {
        public int AppId { get; set; }
        public string AppName { get; set; }
    }

}
