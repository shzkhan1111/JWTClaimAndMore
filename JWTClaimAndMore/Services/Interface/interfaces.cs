namespace JWTClaimAndMore.Services.Interface
{
    public interface IJwtService
    {
        string GenerateToken(string username, List<string> roles);
    }
}
