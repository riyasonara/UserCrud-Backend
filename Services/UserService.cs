using Microsoft.EntityFrameworkCore;
using UserCrud.DTOs;
using UserCrud.Models;
using UserCrud.Repository;

namespace UserCrud.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _respository;

    public UserService(IUserRepository respository)
    {
        _respository = respository;
    }

    public async Task<User> CreateUser(CreateUserDTO dto)
    {
        var newUser = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Salary = dto.Salary,
            Department = dto.Department,
            Designation = dto.Designation,
        };

        await _respository.CreateAsync(newUser);
        return newUser;
    }

    public async Task<bool> DeleteUser(int id)
    {
        var userExists = await _respository.GetByIdAsync(id);

        if (userExists == null)
        {
            return false;
        }

        userExists.IsActive = false;
        await _respository.UpdateAsync(userExists);
        return true;
    }

    public async Task<PagedResult<User>> GetAllUsers(UserQueryParams query)
    {
        var users = await _respository.GetAllAsync();

        // SEARCH
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            users = users.Where(u => u.Name.ToLower().Contains(query.Search.ToLower()));
        }

        // FILTER
        if (!string.IsNullOrWhiteSpace(query.Department))
        {
            users = users.Where(u => u.Department == query.Department);
        }

        // PAGINATION
        var totalCount = await users.CountAsync();

        var items = await users
            .OrderByDescending(u => u.CreatedAt)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<User>
        {
            Items = items,
            TotalCount = totalCount,
            PageSize = query.PageSize,
            PageNumber = query.PageNumber
        };
    }

    public async Task<User?> GetUserById(int id)
    {
        return await _respository.GetByIdAsync(id);
    }

    public async Task<bool> UpdateUser(int id, UpdateUserDTO dto)
    {
        var userExists = await _respository.GetByIdAsync(id);
        if (userExists == null)
        {
            return false;
        }

        userExists.Name = dto.Name;
        userExists.Email = dto.Email;
        userExists.Department = dto.Department;
        userExists.Designation = dto.Designation;
        userExists.Salary = dto.Salary;

        await _respository.UpdateAsync(userExists);
        return true;
    }
}
