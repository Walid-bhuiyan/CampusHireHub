namespace CampusHireHub.BLL.Services.Interfaces
{
    public interface IFileStorageService
    {
        string Save(string folder, string storedName, Stream stream);
        Stream OpenRead(string storedPath);
        bool Delete(string storedPath);
    }
}
