using component.common.model;

using System.Collections.Generic;

namespace component.sessiontoken
{
    public class SessionTokenInfo : UserModel
    {
        public IEnumerable<string> Claims { get; set; }
    }
}
