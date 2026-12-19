namespace CampusHireHub.BLL.DTOs;

// controller copies IFormFile into this so BLL does not depend on ASP.NET
public class UploadFileDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public long Size { get; set; }
    public Stream Content { get; set; } = Stream.Null;
}
