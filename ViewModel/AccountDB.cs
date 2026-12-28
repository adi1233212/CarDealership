using System.Data.OleDb;
using Accounts;

namespace ViewModel;

// הסיסמה השמורה דרושה רק לבדיקה בשרת. למסך שולחים רק את User.
public class StoredAccount
{
    public Account User { get; }
    [System.Text.Json.Serialization.JsonIgnore]
    public string Password { get; }

    public StoredAccount(Account user, string password)
    {
        User = user;
        Password = password;
    }
}

// כל פעולה פותחת חיבור משלה. using סוגר אותו גם במקרה של שגיאה.
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public class AccountDB
{
    private readonly string connectionString;

    public AccountDB(string connectionString)
    {
        this.connectionString = connectionString;
    }

    private static readonly object RegistrationLock = new object();

    public StoredAccount? Find(string email)
    {
        using OleDbConnection connection = new OleDbConnection(connectionString);
        connection.Open();
        using OleDbCommand cmd = new OleDbCommand("""
            SELECT u.[Id], u.[Name], u.[Email], u.[Pass], r.[RoleName], u.[IsActive]
            FROM [Users] AS u INNER JOIN [Role] AS r ON u.[RoleID] = r.[Id]
            WHERE LCase(Trim(u.[Email])) = ?
            """, connection);
        cmd.Parameters.AddWithValue("Email", email);
        using OleDbDataReader row = cmd.ExecuteReader();
        if (!row.Read() || row.IsDBNull(5) || !row.GetBoolean(5) || row.IsDBNull(3)) return null;
        Account user = new Account(row.GetInt32(0), row.GetString(1), row.GetString(2), row.GetString(4));
        string password = row.GetString(3);
        if (row.Read()) return null;
        return new StoredAccount(user, password);
    }

    public bool Register(string name, string email, string hash)
    {
        if (!hash.StartsWith(PasswordStorage.Prefix)) return false;
        // בקשה שנייה מחכה עד לסיום הבדיקה והשמירה של הראשונה.
        lock (RegistrationLock)
        {
            using OleDbConnection connection = new OleDbConnection(connectionString);
            connection.Open();
            using OleDbTransaction transaction = connection.BeginTransaction();
            using OleDbCommand cmd = new OleDbCommand(
                "SELECT Count(*) FROM [Users] WHERE LCase(Trim([Email])) = ?", connection, transaction);
            cmd.Parameters.AddWithValue("Email", email);
            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return false;

            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT [Id] FROM [Role] WHERE [RoleName]='User'";
            object? roleId = cmd.ExecuteScalar();
            if (roleId == null) throw new InvalidOperationException("Missing User role");
            int role = (int)roleId;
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

    public bool UpgradePassword(int id, string previous, string hash, string email)
    {
        if (!hash.StartsWith(PasswordStorage.Prefix)) return false;
        using OleDbConnection connection = new OleDbConnection(connectionString);
        connection.Open();
        using OleDbCommand cmd = new OleDbCommand(
            "UPDATE [Users] SET [Pass]=? WHERE [Id]=? AND [Pass]=? AND [Email]=? AND [IsActive]=True", connection);
        cmd.Parameters.AddWithValue("Hash", hash);
        cmd.Parameters.AddWithValue("Id", id);
        cmd.Parameters.AddWithValue("Previous", previous);
        cmd.Parameters.AddWithValue("Email", email);
        return cmd.ExecuteNonQuery() == 1;
    }
}
