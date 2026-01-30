namespace UserManagementAPI.Services
{
    public interface ITokenService
    {
        string GenerateToken(string username, TimeSpan? lifetime = null);
        bool ValidateToken(string token, out string? username);
        void RevokeToken(string token);
    }
}