using System;

namespace component.common.model
{
    public class PKICertificateInfo
    {
        public string Thumbprint { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string IssuerName { get; set; }
    }
}
