using ADO.Models;

namespace ADO.Repositories
{
    public interface IUserRepository
    {
        bool Register(User user);
        User? GetByEmail(string email);
    }
}