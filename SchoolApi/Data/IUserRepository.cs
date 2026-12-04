using SchoolApi.Models;

namespace SchoolApi.Data;

public interface IUserRepository
{
    User? GetByEmail(string email);
    int Add(User user);
}
