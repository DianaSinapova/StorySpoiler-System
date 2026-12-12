namespace StorySpoiler_System.DTO
{
    public class AuthenticationDTO
    {
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string AccessToken { get; set; } = null!;
    }
}