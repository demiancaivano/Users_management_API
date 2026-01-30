using System.Collections.Concurrent;

namespace UserManagementAPI.Services
{
    internal record TokenInfo(string Username, DateTime ExpiresAt);

    public class InMemoryTokenService : ITokenService
    {
        private readonly ConcurrentDictionary<string, TokenInfo> _tokens = new();

        public string GenerateToken(string username, TimeSpan? lifetime = null)
        {
            lifetime ??= TimeSpan.FromHours(1);
            var token = Guid.NewGuid().ToString("N");
            var info = new TokenInfo(username, DateTime.UtcNow.Add(lifetime.Value));
            _tokens[token] = info;
            return token;
        }

        public bool ValidateToken(string token, out string? username)
        {
            username = null;
            if (string.IsNullOrWhiteSpace(token)) return false;
            if (!_tokens.TryGetValue(token, out var info)) return false;
            if (info.ExpiresAt < DateTime.UtcNow)
            {
                _tokens.TryRemove(token, out _);
                return false;
            }
            username = info.Username;
            return true;
        }

        public void RevokeToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return;
            _tokens.TryRemove(token, out _);
        }
    }
}