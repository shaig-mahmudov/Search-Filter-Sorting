using WebAppPractiece.Areas.Admin.Services.Interfaces;

namespace WebAppPractiece.Areas.Admin.Services.Implementations
{
    public class FileService : IFileService
    {
        public bool FileExists(string path) => File.Exists(path);

        public void Delete(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
