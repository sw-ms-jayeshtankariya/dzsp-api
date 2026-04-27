using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace component.common.model
{
    public class EmployeeRoleRequestModel
    {
        [JsonPropertyName("roleId")]
        public int ROLE_ID { get; set; }
        [JsonPropertyName("assignDate")]
        public DateTime ASSIGN_DT { get; set; }
        [JsonPropertyName("expiryDate")]
        public DateTime? EXPIRE_DT { get; set; }
        [JsonPropertyName("departments")]
        public List<string> DEP_KEYS { get; set; }
        [JsonPropertyName("action")]
        public int ACTION { get; set; }
    }
    public class GetEmployeeRole
    {
        [JsonPropertyName("empRoleId")]
        public string EMPROLE_ID { get; set; }
        [JsonPropertyName("emplId")]
        public string EMPL_ID { get; set; }
        [JsonPropertyName("roleId")]
        public int ROLE_ID { get; set; }
        [JsonPropertyName("roleName")]
        public string ROLE_NAME { get; set; }
        [JsonPropertyName("appId")]
        public int APP_ID { get; set; }
        [JsonPropertyName("appName")]
        public string APP_NAME { get; set; }
        [JsonPropertyName("modifiedDate")]
        public DateTime? MODIFIED { get; set; }
        [JsonPropertyName("modifiedBy")]
        public string MODIFIEDBY { get; set; }
        [JsonPropertyName("assignDate")]
        public DateTime? ASSIGN_DT { get; set; }
        [JsonPropertyName("expiryDate")]
        public DateTime? EXPIRE_DT { get; set; }
        [JsonPropertyName("status")]
        public int STATUS { get; set; }
        [JsonPropertyName("departments")]
        public List<string> DEP_KEYS { get; set; }
    }
    public class GetEmployeeRoleResponseModel
    {
        public List<GetEmployeeRole> EmployeeRoles { get; set; }
    }
}
