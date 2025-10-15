using System.Threading.Tasks;
using LibrarySystem.Data.Models;

namespace LibrarySystem.Data.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetUserByEmailAsync(string email);
    }
}
