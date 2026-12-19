namespace CampusHireHub.BLL.DTOs
{
    public class MessageDto
    {
        public string Message { get; set; } = string.Empty;

        public MessageDto(string message)
        {
            Message = message;
        }
    }
}
