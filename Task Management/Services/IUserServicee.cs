using Task_Management.Models;

namespace Task_Management.Services
{
    public interface IUserService
    {
        List<User> GetAllUsers();

        User Register(RegisterModel model);

        User? Login(LoginModel model);
    }
}