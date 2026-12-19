using CampusHireHub.BLL.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace CampusHireHub.BLL.Services.Implementations
{
    public class FileStorageService : IFileStorageService
    {
        private readonly ILogger<FileStorageService> _logger;
        private readonly string _root;

        public FileStorageService(ILogger<FileStorageService> logger)
        {
            _logger = logger;
            _root = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        }

        public string Save(string folder, string storedName, Stream stream)
        {
            var folderPath = Path.Combine(_root, folder);
            Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, storedName);

            using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            stream.CopyTo(fileStream);

            return Path.Combine(folder, storedName).Replace("\\", "/");
        }

        public Stream OpenRead(string storedPath)
        {
            var fullPath = Path.Combine(_root, storedPath);
            if (!File.Exists(fullPath))
            {
                return new MemoryStream();
            }
            return new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        public bool Delete(string storedPath)
        {
            try
            {
                var fullPath = Path.Combine(_root, storedPath);
                if (!File.Exists(fullPath))
                {
                    return false;
                }
                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not delete uploaded file {Path}", storedPath);
                return false;
            }
        }
    }
}
