using Microsoft.Data.SqlClient;
using NewsCmsMvc.Models;

namespace NewsCmsMvc.Repositories;

public class SqlUserRepository : IUserRepository
{
    private readonly string _connectionString;

    public SqlUserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    public IReadOnlyCollection<UserAccount> GetAll()
    {
        const string sql = """
            SELECT FullName, UserName, Email, Password, Status, Role, PhoneNumber, CreationData, LastLogin
            FROM dbo.UserDetails
            ORDER BY Role DESC, FullName ASC;
            """;

        return ReadUsers(sql);
    }

    public IReadOnlyCollection<UserAccount> GetPendingApprovals()
    {
        const string sql = """
            SELECT FullName, UserName, Email, Password, Status, Role, PhoneNumber, CreationData, LastLogin
            FROM dbo.UserDetails
            WHERE Status = 'Pending'
            ORDER BY CreationData ASC;
            """;

        return ReadUsers(sql);
    }

    public UserAccount? GetByUsername(string username)
    {
        const string sql = """
            SELECT TOP 1 FullName, UserName, Email, Password, Status, Role, PhoneNumber, CreationData, LastLogin
            FROM dbo.UserDetails
            WHERE UserName = @UserName OR Email = @UserName;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@UserName", username);
        connection.Open();

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    public bool UsernameExists(string username)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.UserDetails
            WHERE UserName = @UserName;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@UserName", username);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public bool EmailExists(string email)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.UserDetails
            WHERE Email = @Email;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Email", email);
        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public void CreatePendingWriter(UserAccount user)
    {
        const string sql = """
            INSERT INTO dbo.UserDetails (FullName, UserName, Email, Password, Status, Role, PhoneNumber, CreationData, LastLogin)
            VALUES (@FullName, @UserName, @Email, @Password, @Status, @Role, @PhoneNumber, @CreationData, @LastLogin);
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@FullName", user.FullName);
        command.Parameters.AddWithValue("@UserName", user.Username);
        command.Parameters.AddWithValue("@Email", user.Email);
        command.Parameters.AddWithValue("@Password", user.PasswordHash);
        command.Parameters.AddWithValue("@Status", user.Status);
        command.Parameters.AddWithValue("@Role", user.Role.ToString());
        command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
        command.Parameters.AddWithValue("@CreationData", user.CreatedAtUtc);
        command.Parameters.AddWithValue("@LastLogin", DBNull.Value);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void UpdateStatus(string username, string status)
    {
        const string sql = """
            UPDATE dbo.UserDetails
            SET Status = @Status
            WHERE UserName = @UserName;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@UserName", username);
        command.Parameters.AddWithValue("@Status", status);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void UpdateRole(string username, UserRole role)
    {
        const string sql = """
            UPDATE dbo.UserDetails
            SET Role = @Role
            WHERE UserName = @UserName;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@UserName", username);
        command.Parameters.AddWithValue("@Role", role.ToString());
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void UpdateLastLogin(string username, DateTime lastLoginUtc)
    {
        const string sql = """
            UPDATE dbo.UserDetails
            SET LastLogin = @LastLogin
            WHERE UserName = @UserName;
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@UserName", username);
        command.Parameters.AddWithValue("@LastLogin", lastLoginUtc);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private IReadOnlyCollection<UserAccount> ReadUsers(string sql)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        connection.Open();

        using var reader = command.ExecuteReader();
        var users = new List<UserAccount>();
        while (reader.Read())
        {
            users.Add(MapUser(reader));
        }

        return users;
    }

    private static UserAccount MapUser(SqlDataReader reader)
    {
        var roleValue = reader["Role"]?.ToString();
        var parsedRole = Enum.TryParse<UserRole>(roleValue, true, out var role)
            ? role
            : UserRole.Writer;

        return new UserAccount
        {
            FullName = reader["FullName"]?.ToString() ?? string.Empty,
            Username = reader["UserName"]?.ToString() ?? string.Empty,
            Email = reader["Email"]?.ToString() ?? string.Empty,
            PasswordHash = reader["Password"]?.ToString() ?? string.Empty,
            PhoneNumber = reader["PhoneNumber"]?.ToString() ?? string.Empty,
            Role = parsedRole,
            Status = reader["Status"]?.ToString() ?? "Pending",
            CreatedAtUtc = reader["CreationData"] is DateTime createdAt ? createdAt : DateTime.UtcNow,
            LastLoginUtc = reader["LastLogin"] is DateTime lastLogin ? lastLogin : null
        };
    }
}
