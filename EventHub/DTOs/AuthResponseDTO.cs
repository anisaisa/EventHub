namespace EventHub.DTOs
{
    public class AuthResponseDTO
    {
        public string Token { get; set; } = "";
        public DateTime Expiration { get; set; }
    }
}
