using System;
using System.Collections.Generic;

namespace component.common.model
{
    public class AuthenticationResult
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresOn { get; set; }
        public List<ApplicationModel> Applications { get; set; }
    }
}
