using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories
{
    public interface IUserRepository
    {
        // Returns all users (legacy)
        IEnumerable<User> GetAll();

        // Paged query: returns items for page and total count for pagination
        (IEnumerable<User> Items, int TotalCount) GetAll(int pageNumber = 1, int pageSize = 100, string? search = null);

        User? GetById(int id);
        User Create(User user);
        bool Update(int id, User user);
        bool Delete(int id);
    }
}