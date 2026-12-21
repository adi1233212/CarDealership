using System.Data.OleDb;
using Model;

namespace ViewModel;

// Each operation owns its connection. No shared BaseDB command queues.
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public class AccountDB(string connectionString)
{
    private static readonly object RegistrationLock = new();

    public (Account User, string Password)? Find(string email)
    {
        using var connection = new OleDbConnection(connectionString);
        connection.Open();
        using var cmd = new OleDbCommand("""
            SELECT u.[Id], u.[Name], u.[Email], u.[Pass], r.[RoleName], u.[IsActive]
            FROM [Users] AS u INNER JOIN [Role] AS r ON u.[RoleID] = r.[Id]
            WHERE LCase(Trim(u.[Email])) = ?
            """, connection);
        cmd.Parameters.AddWithValue("Email", email);
        using var row = cmd.ExecuteReader();
        if (!row.Read() || row[5] is not true || row.IsDBNull(3)) return null;
        var user = new Account(row.GetInt32(0), row.GetString(1), row.GetString(2), row.GetString(4));
        string password = row.GetString(3);
        if (row.Read()) return null;
        return (user, password);
    }

    public bool Register(string name, string email, string hash)
    {
        lock (RegistrationLock)
        {
            using var connection = new OleDbConnection(connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            using var cmd = new OleDbCommand(
                "SELECT Count(*) FROM [Users] WHERE LCase(Trim([Email])) = ?", connection, transaction);
            cmd.Parameters.AddWithValue("Email", email);
            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return false;

            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT [Id] FROM [Role] WHERE [RoleName]='User'";
            int role = (int)(cmd.ExecuteScalar() ?? throw new InvalidOperationException("Missing User role"));
            cmd.CommandText = """
                INSERT INTO [Users] ([Name],[Email],[Pass],[RoleID],[IsActive])
                VALUES (?, ?, ?, ?, True)
                """;
            cmd.Parameters.AddWithValue("Name", name);
            cmd.Parameters.AddWithValue("Email", email);
            cmd.Parameters.AddWithValue("Pass", hash);
            cmd.Parameters.AddWithValue("Role", role);
            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Registration failed");
            transaction.Commit();
            return true;
        }
    }

    public bool UpgradePassword(int id, string previous, string hash)
    {
        using var connection = new OleDbConnection(connectionString);
        connection.Open();
        using var cmd = new OleDbCommand(
            "UPDATE [Users] SET [Pass]=? WHERE [Id]=? AND [Pass]=? AND [IsActive]=True", connection);
        cmd.Parameters.AddWithValue("Hash", hash);
        cmd.Parameters.AddWithValue("Id", id);
        cmd.Parameters.AddWithValue("Previous", previous);
        return cmd.ExecuteNonQuery() == 1;
    }
}

