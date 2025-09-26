namespace FINTECH.Service
{
    public class JwtTokenService : ITokenService
    {
        private string? _token;
        public string? GetToken() => _token;
        public void SetToken(string token) => _token = token;
    }
}
