using System.Data;
using HotelBookingManagement.Data.Database;
using HotelBookingManagement.Data.Interfaces;
using HotelBookingManagement.Models;
using Microsoft.Data.SqlClient;
namespace HotelBookingManagement.Data.Repositories;

public sealed class StaffAccountRepository : IStaffAccountRepository
{
    private static void Execute(int actor, int version, bool manager, Action<SqlConnection, SqlTransaction> action)
    {
        using var c = DatabaseConnection.GetConnection();
        c.Open();
        using var tx = c.BeginTransaction(IsolationLevel.Serializable);
        using (var lockCmd = new SqlCommand("DECLARE @result int; EXEC @result = sp_getapplock @Resource='HotelBooking.Users.AccountWrite', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000; IF @result < 0 THROW 51000, 'Account lock failed', 1;", c, tx)) lockCmd.ExecuteNonQuery();
        using (var check = new SqlCommand("SELECT Role FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) WHERE UserId=@id AND IsActive=1 AND AuthVersion=@version", c, tx))
        {
            check.Parameters.AddWithValue("@id", actor);
            check.Parameters.AddWithValue("@version", version);
            var role = check.ExecuteScalar() as string;
            if (role == null || !(string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase) || string.Equals(role, "Receptionist", StringComparison.OrdinalIgnoreCase)) || (manager && !string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase)))
                throw new UnauthorizedAccessException("Phiên đăng nhập hoặc quyền không còn hợp lệ.");
        }
        action(c, tx);
        tx.Commit();
    }
    private static SqlCommand Cmd(SqlConnection c, SqlTransaction tx, string sql) => new(sql, c, tx);
    private static void Identity(SqlCommand cmd, string username, string name, string role)
    {
        cmd.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = username;
        cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
        cmd.Parameters.Add("@role", SqlDbType.VarChar, 20).Value = role;
    }
    private static void EnsureUnique(SqlConnection c, SqlTransaction tx, string username, int id)
    {
        using var cmd = Cmd(c, tx, "SELECT COUNT(*) FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) WHERE Username=@username AND UserId<>@id");
        cmd.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = username;
        cmd.Parameters.AddWithValue("@id", id);
        if ((int)cmd.ExecuteScalar()! != 0) throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
    }

    private static void EnsureAnotherManager(SqlConnection c, SqlTransaction tx)
    {
        using var count = Cmd(c, tx, "SELECT COUNT(*) FROM dbo.Users WITH (UPDLOCK,HOLDLOCK) WHERE IsActive=1 AND Role='Manager'");
        if ((int)count.ExecuteScalar()! <= 1)
            throw new InvalidOperationException("Không thể khóa hoặc hạ quyền Manager hoạt động cuối cùng.");
    }
    public IReadOnlyList<StaffAccount> List(int actorId, int version)
    {
        var result = new List<StaffAccount>();
        Execute(actorId, version, true, (c, tx) =>
        {
            using var cmd = Cmd(c, tx, "SELECT UserId, Username, FullName, Role, IsActive, CreatedAt, UpdatedAt FROM dbo.Users ORDER BY UserId");
            using var r = cmd.ExecuteReader();
            while (r.Read()) result.Add(new StaffAccount { UserId = r.GetInt32(0), Username = r.GetString(1), FullName = r.GetString(2), Role = r.GetString(3), IsActive = r.GetBoolean(4), CreatedAt = r.GetDateTime(5), UpdatedAt = r.IsDBNull(6) ? null : r.GetDateTime(6) });
        });
        return result;
    }
    public void Create(int actorId, int version, string username, string fullName, string role, string hash) => Execute(actorId, version, true, (c, tx) =>
    {
        EnsureUnique(c, tx, username, 0);
        using var cmd = Cmd(c, tx, "INSERT dbo.Users (Username,FullName,Role,IsActive,PasswordHash,UpdatedAt) VALUES (@username,@name,@role,1,@hash,SYSDATETIME())");
        Identity(cmd, username, fullName, role);
        cmd.Parameters.Add("@hash", SqlDbType.VarChar, 256).Value = hash;
        cmd.ExecuteNonQuery();
    });
    public void Update(int actorId, int version, int id, string username, string fullName, string role, bool active, StaffAccount? expected = null) => Execute(actorId, version, true, (c, tx) =>
    {
        using var read = Cmd(c, tx, "SELECT Username, Role, IsActive, FullName, UpdatedAt FROM dbo.Users WITH (UPDLOCK,HOLDLOCK) WHERE UserId=@id");
        read.Parameters.AddWithValue("@id", id);
        string oldUsername, oldRole, oldName;
        bool oldActive;
        DateTime? oldUpdatedAt;
        using (var r = read.ExecuteReader())
        {
            if (!r.Read()) throw new InvalidOperationException("Không tìm thấy tài khoản.");
            oldUsername = r.GetString(0);
            oldRole = r.GetString(1);
            oldActive = r.GetBoolean(2);
            oldName = r.GetString(3);
            oldUpdatedAt = r.IsDBNull(4) ? null : r.GetDateTime(4);
        }
        if (expected != null && (expected.UserId != id || expected.Username != oldUsername || expected.Role != oldRole ||
            expected.IsActive != oldActive || expected.FullName != oldName || expected.UpdatedAt != oldUpdatedAt))
            throw new InvalidOperationException("Tài khoản đã được thay đổi. Vui lòng đóng hộp thoại và tải lại danh sách trước khi sửa.");
        EnsureUnique(c, tx, username, id);
        if (oldActive && string.Equals(oldRole, "Manager", StringComparison.OrdinalIgnoreCase) && (!active || role != "Manager"))
            EnsureAnotherManager(c, tx);
        using var cmd = Cmd(c, tx, "UPDATE dbo.Users SET Username=@username, FullName=@name, Role=@role, IsActive=@active, AuthVersion=AuthVersion+@increment, UpdatedAt=SYSDATETIME() WHERE UserId=@id");
        Identity(cmd, username, fullName, role);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@active", active);
        cmd.Parameters.AddWithValue("@increment", oldUsername != username || oldRole != role || oldActive != active ? 1 : 0);
        cmd.ExecuteNonQuery();
    });
    public void SetActive(int actorId, int version, int id, bool active) => Execute(actorId, version, true, (c, tx) =>
    {
        using var read = Cmd(c, tx, "SELECT Role, IsActive FROM dbo.Users WITH (UPDLOCK,HOLDLOCK) WHERE UserId=@id");
        read.Parameters.AddWithValue("@id", id);
        string role;
        bool oldActive;
        using (var reader = read.ExecuteReader())
        {
            if (!reader.Read()) throw new InvalidOperationException("Không tìm thấy tài khoản.");
            role = reader.GetString(0);
            oldActive = reader.GetBoolean(1);
        }
        if (oldActive == active) return;
        if (!active && string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase))
            EnsureAnotherManager(c, tx);
        using var cmd = Cmd(c, tx, "UPDATE dbo.Users SET IsActive=@active, AuthVersion=AuthVersion+1, UpdatedAt=SYSDATETIME() WHERE UserId=@id");
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@active", active);
        cmd.ExecuteNonQuery();
    });
    public void ResetPassword(int actorId, int version, int id, string hash) => Execute(actorId, version, true, (c, tx) =>
    {
        using var cmd = Cmd(c, tx, "UPDATE dbo.Users SET PasswordHash=@hash, AuthVersion=AuthVersion+1, UpdatedAt=SYSDATETIME() WHERE UserId=@id");
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.Add("@hash", SqlDbType.VarChar, 256).Value = hash;
        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Không tìm thấy tài khoản.");
    });
    public void ChangePassword(int actorId, int version, string oldHash, string newHash) => Execute(actorId, version, false, (c, tx) =>
    {
        using var cmd = Cmd(c, tx, "UPDATE dbo.Users SET PasswordHash=@new, AuthVersion=AuthVersion+1, UpdatedAt=SYSDATETIME() WHERE UserId=@id AND PasswordHash COLLATE Latin1_General_100_BIN2=@old COLLATE Latin1_General_100_BIN2");
        cmd.Parameters.AddWithValue("@id", actorId);
        cmd.Parameters.Add("@old", SqlDbType.VarChar, 256).Value = oldHash;
        cmd.Parameters.Add("@new", SqlDbType.VarChar, 256).Value = newHash;
        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Mật khẩu đã thay đổi; vui lòng thử lại.");
    });
}
