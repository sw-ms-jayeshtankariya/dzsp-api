using component.common.model.Struct;

using Microsoft.AspNetCore.Http;

using System;
using System.IO;
using System.Linq;


namespace component.sessiontoken
{
    public class SessionTokenHandler : ISessionTokenHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public SessionTokenInfo SessionToken { get; }

        public SessionTokenHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            SessionToken = _getCurrentSessionToken();
        }

        private SessionTokenInfo _getCurrentSessionToken()
        {
            SessionTokenInfo sessionTokenInfo = null;
            if (_httpContextAccessor.HttpContext != null
                && _httpContextAccessor.HttpContext.User != null
                && _httpContextAccessor.HttpContext.User.Identity != null
                && ((System.Security.Claims.ClaimsIdentity)_httpContextAccessor.HttpContext.User.Identity).Claims != null)
            {
                var claims = ((System.Security.Claims.ClaimsIdentity)_httpContextAccessor.HttpContext.User.Identity).Claims.ToList();
                if (claims != null && claims.Count > 0)
                {
                    sessionTokenInfo = new SessionTokenInfo();
                    sessionTokenInfo.EmployeeId = claims.FirstOrDefault(c => c.Type == ClaimType.EmployeeId)?.Value;
                    sessionTokenInfo.FirstName = claims.FirstOrDefault(c => c.Type == ClaimType.FirstName)?.Value;
                    sessionTokenInfo.LastName = claims.FirstOrDefault(c => c.Type == ClaimType.LastName)?.Value;
                    sessionTokenInfo.PrimaryEmail = claims.FirstOrDefault(c => c.Type == ClaimType.PrimaryEmail)?.Value;
                    sessionTokenInfo.SecondaryEmail = claims.FirstOrDefault(c => c.Type == ClaimType.SecondaryEmail)?.Value;
                    sessionTokenInfo.Claims = claims.Where(c => c.Type == ClaimType.Claim).Select(r => r.Value);
                }
            }
            return sessionTokenInfo;
        }

        public bool HasClaim(string claim)
        {
            return ((System.Security.Claims.ClaimsIdentity)_httpContextAccessor.HttpContext.User.Identity).HasClaim(ClaimType.Claim, claim);
        }

        //public T Get<T>(string key)
        //{
        //    return (T)Convert.ChangeType(_httpContextAccessor.HttpContext.Session.Keys.FirstOrDefault(key), typeof(T));
        //}

        //public void Set<T>(string key, T value)
        //{
        //    _httpContextAccessor.HttpContext.Session.Set(key, ObjectToByteArray(value));
        //}

        //public bool Exists(string key)
        //{
        //    return _httpContextAccessor.HttpContext.Session.Keys.FirstOrDefault(key) != null;
        //}

        private static byte[] ObjectToByteArray(Object obj)
        {
            if (obj == null)
                return null;
            System.Xml.Serialization.XmlSerializer bf = new System.Xml.Serialization.XmlSerializer(obj.GetType());
            MemoryStream ms = new MemoryStream();
            bf.Serialize(ms, obj);
            return ms.ToArray();
        }
    }
}
