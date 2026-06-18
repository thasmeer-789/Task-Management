using Task_Management.Models;

namespace Task_Management.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}