using model.mytraining;

using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IFileData
    {
        Task<ValidFileInfo> ValidFiles(string category);
        Task<bool> DeleteAsync(string fileId, string fileCategory);
    }
}
