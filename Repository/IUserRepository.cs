using UserCrud.Models;

namespace UserCrud.Repository;

public interface IUserRepository
{
    Task<IQueryable<User>> GetAllAsync();

    Task<User?> GetByIdAsync(int id);

    Task CreateAsync(User user);

    Task UpdateAsync(User user);
}
