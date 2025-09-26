namespace FINTECH.Service
{
    public interface ITokenService
    {
        string? GetToken();
        void SetToken(string token);
    }
}
