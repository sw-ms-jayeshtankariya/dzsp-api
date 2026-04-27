using component.helper.Interface;

using Microsoft.AspNetCore.Http;

using System.IO;

namespace component.helper
{
    public class FileStorageHelper : IFileStorageHelper
    {
        public FileStorageHelper()
        {

        }

        public bool Create(string path, byte[] bytes)
        {
            bool result = false;
            if (!string.IsNullOrEmpty(path) && !string.IsNullOrEmpty(path) && bytes != null && bytes.Length > 0)
            {
                if (!Directory.Exists(Path.GetDirectoryName(path)))
                    Directory.CreateDirectory(Path.GetDirectoryName(path));

                if (File.Exists(path))
                    File.Delete(path);

                File.WriteAllBytes(path, bytes);
                result = true;
            }
            return result;
        }
        public bool CreateOrAppend(string path, byte[] bytes)
        {
            bool result = false;
            if (!string.IsNullOrEmpty(path) && !string.IsNullOrEmpty(path) && bytes != null && bytes.Length > 0)
            {
                if (!File.Exists(path))
                {
                    if (!Directory.Exists(Path.GetDirectoryName(path)))
                        Directory.CreateDirectory(Path.GetDirectoryName(path));

                    File.WriteAllBytesAsync(path, bytes);
                }
                else
                {
                    using (var stream = new FileStream(path, FileMode.Append))
                    {
                        stream.Write(bytes, 0, bytes.Length);
                    }
                }
                result = true;
            }
            return result;
        }
        public bool Create(string path, IFormFile file)
        {
            bool result = false;
            if (!string.IsNullOrEmpty(path) && !string.IsNullOrEmpty(path) && file != null && file.Length > 0)
            {
                if (!Directory.Exists(Path.GetDirectoryName(path)))
                    Directory.CreateDirectory(Path.GetDirectoryName(path));

                if (File.Exists(path))
                    File.Delete(path);

                using (Stream fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                result = true;
            }
            return result;
        }
        public bool CreateOrAppend(string path, IFormFile file)
        {
            bool result = false;
            if (!string.IsNullOrEmpty(path) && !string.IsNullOrEmpty(path) && file != null && file.Length > 0)
            {
                var fileMode = FileMode.Append;
                if (!File.Exists(path))
                {
                    if (!Directory.Exists(Path.GetDirectoryName(path)))
                        Directory.CreateDirectory(Path.GetDirectoryName(path));
                    fileMode = FileMode.Create;
                }

                using (Stream fileStream = new FileStream(path, fileMode))
                {
                    file.CopyTo(fileStream);
                }
                result = true;
            }
            return result;
        }
        public bool TransferFile(string sourcePath, string destinationPath, bool deleteSourceFile)
        {
            bool result = false;
            if (File.Exists(sourcePath))
            {
                if (File.Exists(destinationPath))
                    File.Delete(destinationPath);
                else if (!Directory.Exists(Path.GetDirectoryName(destinationPath)))
                    Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));

                File.Move(sourcePath, destinationPath);

                result = true;
            }
            return result;
        }
        public bool Delete(string path)
        {
            bool result = false;

            if (File.Exists(path))
            {
                File.Delete(path);
                result = true;
            }
            return result;
        }
        public byte[] GetBytes(string path)
        {
            if (File.Exists(path))
                return File.ReadAllBytes(path);
            return null;
        }
    }
}
