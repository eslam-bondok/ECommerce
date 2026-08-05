
using ECommerce.Domain.Entities;
using ECommerce.Domain.IRepositories;
using ECommerce.Infrastructure.AppDBContext;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            this._context = context;
        }

        public void AddNewUser(User user)
        {
            _context.Add(user);
        }

        public void UpdateUser(User user)
        {
            _context.Update(user);
        }

        public void DeleteUser(User user)
        {
            _context.Remove(user);
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            return await _context.Set<User>().FindAsync(userId);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Set<User>().ToListAsync();
        }

        public async Task<bool> DoesEmailExistAsync(string email)
        {
            return await _context.Set<User>().AnyAsync(user => user.Email == email);
        }

        public async Task<bool> DoesEmailExistExceptUserAsync(string email, int userId)
        {
            return await _context.Set<User>().AnyAsync(user => user.Email == email && user.UserId != userId);
        }

        public async Task<User> LoginAsync(string email, string password)
        {
            return await _context.Set<User>().FirstOrDefaultAsync(user => user.Email == email && user.Password == password);
        }
    }
}