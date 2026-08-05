
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.IRepositories
{
    public interface IUserRepository
    {
        void AddNewUser(User user);
        void UpdateUser(User user);
        void DeleteUser(User user);
        Task<User> GetUserByIdAsync(int userId);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<bool> DoesEmailExistAsync(string email);
        Task<bool> DoesEmailExistExceptUserAsync(string email, int userId);
        Task<User> LoginAsync(string email, string password);
    }
}