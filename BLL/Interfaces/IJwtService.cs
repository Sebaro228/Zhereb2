using Zhereb2.Models;

namespace BLL.Interfaces
{
    public interface IJwtService
    {
        Task<string> GetJwt(User user);
        string GetRefresh(User user);
    }
}
