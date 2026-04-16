using NewsCmsMvc.Models;

namespace NewsCmsMvc.Repositories;

public interface IUserRepository
{
    IReadOnlyCollection<UserAccount> GetAll();
    IReadOnlyCollection<UserAccount> GetPendingApprovals();
    UserAccount? GetByUsername(string username);
    bool UsernameExists(string username);
    bool EmailExists(string email);
    void CreatePendingWriter(UserAccount user);
    void UpdateStatus(string username, string status);
    void UpdateRole(string username, UserRole role);
    void UpdateLastLogin(string username, DateTime lastLoginUtc);
}
