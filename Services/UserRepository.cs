using Microsoft.EntityFrameworkCore;
using UserCrud.Data;
using UserCrud.Models;
using UserCrud.Repository;

namespace UserCrud.Services;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public Task<IQueryable<User>> GetAllAsync()
    {
        return Task.FromResult(_context.Users.Where(p => p.IsActive).AsQueryable());
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
}
