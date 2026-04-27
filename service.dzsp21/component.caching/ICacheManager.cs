namespace component.caching
{
    public interface ICacheManager
    {
        T Get<T>(string key);
        bool Add<T>(string key, T value);
        bool Flush();
    }
}