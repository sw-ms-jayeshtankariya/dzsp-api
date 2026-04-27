using System.Text.Json.Serialization;

namespace component.common.model
{
    public class UserSettingModel
    {
        [JsonPropertyName("userId")]
        public string USER_ID { get; set; }
        [JsonPropertyName("tableKey")]
        public string TABLE_KEY { get; set; }
        [JsonPropertyName("settings")]
        public string SETTINGS { get; set; }
    }

    public class GetUserSettingRequest
    {
        public string KeyName { get; set; }
    }
}
