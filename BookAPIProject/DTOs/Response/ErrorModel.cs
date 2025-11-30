namespace BookAPIProject.DTOs.Response
{
    public class ErrorModel
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ReturnedAT { get; set; } = DateTime.UtcNow;
    }
}
