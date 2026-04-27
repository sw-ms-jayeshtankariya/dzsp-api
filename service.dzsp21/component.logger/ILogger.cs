using System.Threading.Tasks;

namespace component.logger
{
    public interface ILogger
    {
        Task LogError(string error);
        Task LogInformation(string error);
        Task LogTrace(string error);

    }
}
