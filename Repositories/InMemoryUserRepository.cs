using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = new();
        private readonly Dictionary<int, User> _usersById = new();
        private int _nextId = 1;
        private readonly object _lock = new();

        public InMemoryUserRepository()
        {
            // Seed with one user for convenience
            var u = new User { Id = _nextId++, FirstName = "Test", LastName = "User", Email = "test@example.com" };
            _users.Add(u);
            _usersById[u.Id] = u;
        }

        public User Create(User user)
        {
            lock (_lock)
            {
                user.Id = _nextId++;
                _users.Add(user);
                _usersById[user.Id] = user;
                return user;
            }
        }

        public bool Delete(int id)
        {
            lock (_lock)
            {
                if (!_usersById.TryGetValue(id, out var existing)) return false;
                _users.Remove(existing);
                _usersById.Remove(id);
                return true;
            }
        }

        public IEnumerable<User> GetAll()
        {
            lock (_lock)
            {
                // Return a snapshot to avoid holding lock while consumer enumerates
                return _users.ToList();
            }
        }

        public (IEnumerable<User> Items, int TotalCount) GetAll(int pageNumber = 1, int pageSize = 100, string? search = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 100;

            List<User> snapshot;
            lock (_lock)
            {
                snapshot = _users.ToList();
            }

            // apply search filter if provided (search in first/last/email)
            IEnumerable<User> filtered = snapshot;
            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.Trim().ToLowerInvariant();
                filtered = filtered.Where(u =>
                    (!string.IsNullOrEmpty(u.FirstName) && u.FirstName.ToLowerInvariant().Contains(q)) ||
                    (!string.IsNullOrEmpty(u.LastName) && u.LastName.ToLowerInvariant().Contains(q)) ||
                    (!string.IsNullOrEmpty(u.Email) && u.Email.ToLowerInvariant().Contains(q)));
            }

            var total = filtered.Count();
            var items = filtered.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return (items, total);
        }

        public User? GetById(int id)
        {
            lock (_lock)
            {
                _usersById.TryGetValue(id, out var user);
                return user;
            }
        }

        public bool Update(int id, User user)
        {
            lock (_lock)
            {
                if (!_usersById.TryGetValue(id, out var existing)) return false;
                existing.FirstName = user.FirstName;
                existing.LastName = user.LastName;
                existing.Email = user.Email;
                return true;
            }
        }
    }
}