using UserCrud.DTOs;
using UserCrud.Models;

namespace UserCrud.Repository;

public interface IUserService
{
    Task<PagedResult<User>> GetAllUsers(UserQueryParams query);
    
    Task<User?> GetUserById(int id);

    Task<User> CreateUser(CreateUserDTO dto);

    Task<bool> UpdateUser(int id,UpdateUserDTO dto);

    Task<bool> DeleteUser(int id);
}
