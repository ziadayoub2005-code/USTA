namespace TechnicianPlatform.BLL.DTOs
{
    // Names follow ChatMessage.
    public class ChatMessageDto
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public string Body { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
