using Task_Management.Models;

namespace Task_Management.Services
{
    public class UserService : IUserService
    {
        private static List<User> users = new()
        {
            new User
            {
                Id = 1,
                Username = "admin",
                Password = "admin123",
                Role = "Admin"
            },
            new User
            {
                Id = 2,
                Username = "user",
                Password = "user123",
                Role = "User"
            }
        };

        public List<User> GetAllUsers()
        {
            return users;
        }

        public User Register(RegisterModel model)
        {
            User user = new User
            {
                Id = users.Count + 1,
                Username = model.Username,
                Password = model.Password,
                Role = model.Role
            };

            users.Add(user);

            return user;
        }

        public User? Login(LoginModel model)
        {
            return users.FirstOrDefault(u =>
                u.Username == model.Username &&
                u.Password == model.Password);
        }
    }
}