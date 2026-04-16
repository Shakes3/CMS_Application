using NewsCmsMvc.Models;

namespace NewsCmsMvc.Repositories;

public class UserRepository : IUserRepository
{
    private readonly List<UserAccount> _users;

    public UserRepository()
    {
        _users = new List<UserAccount>
        {
            new()
            {
                FullName = "Admin Editor",
                Username = "admin",
                Email = "admin@newscms.local",
                PasswordHash = "Admin@123",
                Role = UserRole.Admin,
                Status = "Approved",
                PhoneNumber = "0000000000"
            },
            new()
            {
                FullName = "Staff Writer",
                Username = "writer",
                Email = "writer@newscms.local",
                PasswordHash = "Writer@123",
                Role = UserRole.Writer,
                Status = "Approved",
                PhoneNumber = "0000000000"
            }
        };
    }

    public IReadOnlyCollection<UserAccount> GetAll() => _users
        .OrderByDescending(u => u.Role)
        .ThenBy(u => u.FullName)
        .ToList();

    public IReadOnlyCollection<UserAccount> GetPendingApprovals() => _users
        .Where(user => user.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
        .OrderBy(user => user.CreatedAtUtc)
        .ToList();

    public UserAccount? GetByUsername(string username) =>
        _users.FirstOrDefault(user =>
            user.Username.Equals(username, StringComparison.OrdinalIgnoreCase) ||
            user.Email.Equals(username, StringComparison.OrdinalIgnoreCase));

    public bool UsernameExists(string username) =>
        _users.Any(user => user.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

    public bool EmailExists(string email) =>
        _users.Any(user => user.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public void CreatePendingWriter(UserAccount user)
    {
        _users.Add(user);
    }

    public void UpdateStatus(string username, string status)
    {
        var user = GetByUsername(username);
        if (user is null)
        {
            return;
        }

        user.Status = status;
    }

    public void UpdateRole(string username, UserRole role)
    {
        var user = GetByUsername(username);
        if (user is null)
        {
            return;
        }

        user.Role = role;
    }

    public void UpdateLastLogin(string username, DateTime lastLoginUtc)
    {
        var user = GetByUsername(username);
        if (user is null)
        {
            return;
        }

        user.LastLoginUtc = lastLoginUtc;
    }
}
