using Microsoft.AspNetCore.Http;

namespace component.helper.Interface
{
    public interface IFileStorageHelper
    {
        bool Create(string path, byte[] bytes);
        bool CreateOrAppend(string path, byte[] bytes);
        bool Create(string path, IFormFile file);
        bool CreateOrAppend(string path, IFormFile file);
        bool TransferFile(string sourcePath, string destinationPath, bool deleteSourceFile);
        bool Delete(string path);
        byte[] GetBytes(string path);
    }
}
