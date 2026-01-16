namespace WebAppPractiece.Areas.Admin.Services.Interfaces
{
    public interface IFileService
    {
        bool FileExists(string path);
        void Delete(string path);
    }
}
