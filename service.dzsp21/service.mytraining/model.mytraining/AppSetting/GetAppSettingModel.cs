using component.common.model;

using System.Linq;

namespace model.mytraining
{
    public class GetAppSettingRequestModel
    {

    }

    public class GetAppSettingResponseModel : GridPaginationResponseModel<ViewAppSettingModel>
    {
        public bool Exists(string keyName)
        {
            return Data != null && Data.Exists(x => x.KeyName == keyName);
        }
        public string GetValue(string keyName)
        {
            if (Data != null && Data.Exists(x => x.KeyName == keyName))
            {
                return Data.Where(x => x.KeyName == keyName).Select(x => x.KeyValue).First();
            }
            return "";
        }
    }
}
