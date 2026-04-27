namespace component.sessiontoken
{
    public interface ISessionTokenHandler
    {
        SessionTokenInfo SessionToken { get; }
        bool HasClaim(string claim);
        //T Get<T>(string key);
        //void Set<T>(string key, T value);
        //bool Exists(string key);
    }
}