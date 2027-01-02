using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace HotelBookingManagement.Migrations;

internal static class Program
{
    private const string BaselineId = "BASELINE_V1_0_4";
    private const string InitialMigration = "M003_001_SchemaVersions";
    private const string SecurityMigration = "M005_001_UserSecurity";
    private const string AppVersion = "2.0.0-T05";
    private const string BaselineChecksum = "9E1E23BE184FD2AD4259D834D817E230FF45393557D87C59CB2C1AA0427621A4";
    private const string InitialChecksum = "8B14A762230A4C09A592404A5C4389C9F783768611C8766C5203E83EB0338EA0";
    private const string SecurityChecksum = "180C6A7876DD30FE9E698927B5B936609E694E52C21DBBCF2EED493EA24095C3";
    private static readonly Regex ScriptName = new(@"^M[0-9]{3}_[A-Za-z0-9_]+$", RegexOptions.CultureInvariant);
    private static readonly Regex InvalidSql = new(
        @"(?im)\b(?:use|commit|rollback|exec|execute)\b|\b(?:create|alter|drop)\s+database\b|\b(?:begin(?:\s+distributed)?|save)\s+tran(?:saction)?\b|\bset\s+(?:xact_abort|implicit_transactions)\b|^[ \t]*:",
        RegexOptions.CultureInvariant);

    private sealed record Options(string Database, string Mode, bool Demo, string Root);
    private sealed record Script(string Id, string Text, string Checksum);
    private sealed record Applied(string Id, string Checksum, string Source, string? Fingerprint);
    private sealed record Column(string Table, string Name, string Type, short Length, byte Precision, byte Scale, bool Nullable, bool Identity);

    public static int Main(string[] args)
    {
        try
        {
            var options = ParseOptions(args);
            var connectionString = Environment.GetEnvironmentVariable("HOTELBOOKING_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("HOTELBOOKING_CONNECTION_STRING is required.");
            var builder = new SqlConnectionStringBuilder(connectionString);
            if (!string.Equals(builder.InitialCatalog, options.Database, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Initial Catalog must match --database.");
            if (new[] { "master", "model", "msdb", "tempdb" }.Contains(options.Database, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("System databases are not migration targets.");

            var schema = ReadSql(Path.Combine(options.Root, "database", "schema.sql"));
            if (Checksum(schema) != BaselineChecksum)
                throw new InvalidOperationException("Baseline schema.sql checksum mismatch.");
            var schemaBody = RemoveDatabaseHeader(schema, isSchema: true);
            var seed = ReadSql(Path.Combine(options.Root, "database", "seed.sql"));
            var seedBody = RemoveDatabaseHeader(seed, isSchema: false);
            var scripts = LoadScripts(options.Root);
            using var connection = new SqlConnection(builder.ConnectionString);
            connection.Open();
            var current = (string)Scalar(connection, null, "SELECT DB_NAME()")!;
            if (!string.Equals(current, options.Database, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Connected database does not match --database.");

            if (options.Mode == "status")
            {
                ShowStatus(connection, schema, scripts);
                return 0;
            }

            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                Execute(connection, transaction, "SET XACT_ABORT ON;");
                var lockResult = Convert.ToInt32(Scalar(connection, transaction, """
                    DECLARE @result int;
                    EXEC @result = sys.sp_getapplock @Resource = 'HotelBookingManagement.SchemaMigration',
                        @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 30000;
                    SELECT @result;
                    """));
                if (lockResult < 0)
                    throw new InvalidOperationException($"Cannot acquire migration lock ({lockResult}).");
                RunMigration(connection, transaction, options, schema, schemaBody, seedBody, scripts);
                transaction.Commit();
                Console.WriteLine("Migration committed.");
            }
            catch
            {
                try { transaction.Rollback(); } catch (InvalidOperationException) { }
                throw;
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Migration failed: {ex.Message}");
            return 1;
        }
    }

    private static Options ParseOptions(string[] args)
    {
        string? database = null, mode = null, root = null;
        var demo = false;
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i] == "--demo" && !demo) { demo = true; continue; }
            if (args[i] is not ("--database" or "--mode" or "--root") || i + 1 >= args.Length)
                throw new ArgumentException("Usage: --database NAME --mode install|upgrade|status [--demo] [--root PATH]");
            var name = args[i];
            var value = args[++i];
            switch (name)
            {
                case "--database" when database is null: database = value; break;
                case "--mode" when mode is null: mode = value.ToLowerInvariant(); break;
                case "--root" when root is null: root = value; break;
                default: throw new ArgumentException($"Duplicate option {name}.");
            }
        }
        if (string.IsNullOrWhiteSpace(database) || database.Length > 128 ||
            database.Any(char.IsControl) || mode is not ("install" or "upgrade" or "status"))
            throw new ArgumentException("Specify a valid --database and --mode install|upgrade|status.");
        if (demo && mode != "install")
            throw new ArgumentException("--demo is only valid with install.");
        return new Options(database, mode, demo, Path.GetFullPath(root ?? Environment.CurrentDirectory));
    }

    private static string ReadSql(string path) =>
        File.ReadAllText(path, Encoding.UTF8).TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n');

    private static string Checksum(string text) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    private static string RemoveDatabaseHeader(string text, bool isSchema)
    {
        var header = isSchema
            ? @"\A\s*--[^\n]*\nif\s+not\s+exists\s*\(select\s+name\s+from\s+sys\.databases\s+where\s+name\s*=\s*N'HotelBookingDB'\)\s*begin\s*create\s+database\s+HotelBookingDB\s*;\s*end\s*go\s*--[^\n]*\nuse\s+HotelBookingDB\s*;\s*go\s*"
            : @"\A\s*--[^\n]*\n\s*use\s+HotelBookingDB\s*;\s*go\s*";
        var match = Regex.Match(text, header, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!match.Success)
            throw new InvalidOperationException($"Unexpected {(isSchema ? "schema" : "seed")} header.");
        var body = text[match.Length..];
        ValidateSql(body, isSchema ? "schema" : "seed");
        return body;
    }

    private static void ValidateSql(string text, string name)
    {
        string tokens = MaskCommentsAndLiterals(text);
        if (InvalidSql.IsMatch(tokens))
            throw new InvalidOperationException($"{name}: database context, SQLCMD directives, dynamic execution or transaction commands are forbidden.");
        if (Regex.IsMatch(tokens, @"(?im)^[ \t]*go[ \t]+[^\s]"))
            throw new InvalidOperationException($"{name}: GO repetition or directives are forbidden.");
    }

    // Preserve offsets for batch splitting while ignoring comments and quoted SQL literals.
    private static string MaskCommentsAndLiterals(string text)
    {
        char[] masked = text.ToCharArray();
        int i = 0;
        while (i < text.Length)
        {
            int start = i;
            if (text[i] == '-' && i + 1 < text.Length && text[i + 1] == '-')
            {
                while (i < text.Length && text[i] != '\n') i++;
            }
            else if (text[i] == '/' && i + 1 < text.Length && text[i + 1] == '*')
            {
                i += 2;
                int depth = 1;
                while (i < text.Length && depth > 0)
                {
                    if (i + 1 < text.Length && text[i] == '/' && text[i + 1] == '*') { depth++; i += 2; }
                    else if (i + 1 < text.Length && text[i] == '*' && text[i + 1] == '/') { depth--; i += 2; }
                    else i++;
                }
                if (depth != 0) throw new InvalidOperationException("Unterminated SQL comment.");
            }
            else if (text[i] is '\'' or '"' or '[')
            {
                char closing = text[i] == '[' ? ']' : text[i];
                i++;
                bool closed = false;
                while (i < text.Length)
                {
                    if (text[i++] != closing) continue;
                    if (i < text.Length && text[i] == closing) { i++; continue; }
                    closed = true;
                    break;
                }
                if (!closed) throw new InvalidOperationException("Unterminated SQL quote.");
            }
            else
            {
                i++;
                continue;
            }

            for (int j = start; j < i; j++)
                if (masked[j] != '\n') masked[j] = ' ';
        }
        return new string(masked);
    }

    private static List<Script> LoadScripts(string root)
    {
        var path = Path.Combine(root, "database", "migrations", "versioned");
        if (!Directory.Exists(path))
            throw new InvalidOperationException("Versioned migration directory is missing.");
        var result = new List<Script>();
        foreach (var file in Directory.GetFiles(path, "*.sql").OrderBy(Path.GetFileName, StringComparer.Ordinal))
        {
            var id = Path.GetFileNameWithoutExtension(file);
            if (!ScriptName.IsMatch(id))
                throw new InvalidOperationException($"Invalid migration filename: {id}.");
            var text = ReadSql(file);
            ValidateSql(text, id);
            result.Add(new Script(id, text, Checksum(text)));
        }
        if (result.Count == 0 || result[0].Id != InitialMigration || result[0].Checksum != InitialChecksum)
            throw new InvalidOperationException($"The first migration must be {InitialMigration}.");
        if (!result.Any(script => script.Id == SecurityMigration && script.Checksum == SecurityChecksum))
            throw new InvalidOperationException($"Missing or changed security migration {SecurityMigration}.");
        if (result.Select(s => s.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() != result.Count)
            throw new InvalidOperationException("Duplicate migration IDs.");
        return result;
    }

    private static void RunMigration(SqlConnection connection, SqlTransaction transaction, Options options,
        string schema, string schemaBody, string seedBody, List<Script> scripts)
    {
        var ledgerExists = TableExists(connection, transaction, "SchemaVersions");
        if (options.Mode == "install")
        {
            var objects = Convert.ToInt32(Scalar(connection, transaction,
                "SELECT COUNT(*) FROM sys.objects WHERE is_ms_shipped = 0 AND type IN ('U','V','P','FN','IF','TF')"));
            if (objects != 0)
                throw new InvalidOperationException("Install requires an empty database. Use upgrade for an existing baseline.");
            ExecuteBatches(connection, transaction, schemaBody);
            ValidateBaseline(connection, transaction, schemaBody);
            if (options.Demo)
                ExecuteBatches(connection, transaction, seedBody);
        }
        else if (!ledgerExists)
        {
            ValidateBaseline(connection, transaction, schemaBody);
        }

        var fingerprint = ComputeFingerprint(connection, transaction);
        var baselineChecksum = Checksum(schema);
        if (!ledgerExists)
        {
            ExecuteBatches(connection, transaction, scripts[0].Text);
            InsertVersion(connection, transaction, BaselineId, baselineChecksum,
                options.Mode == "install" ? "FRESH" : "LEGACY", fingerprint);
            InsertVersion(connection, transaction, scripts[0].Id, scripts[0].Checksum, "MIGRATION", fingerprint);
            Console.WriteLine($"Adopted {BaselineId} as {(options.Mode == "install" ? "FRESH" : "LEGACY")}; fingerprint {fingerprint}.");
        }
        var applied = ReadApplied(connection, transaction);
        ValidateHistory(applied, baselineChecksum, scripts);
        ValidateBaseline(connection, transaction, schemaBody);
        if (applied[^1].Fingerprint != fingerprint)
            throw new InvalidOperationException("Schema fingerprint has changed since the latest migration.");
        if (applied.Any(row => row.Id == SecurityMigration))
            ValidateUserSecuritySchema(connection, transaction);
        PrintInventory(connection, transaction);
        for (var i = applied.Count - 1; i < scripts.Count; i++)
        {
            var script = scripts[i];
            ExecuteBatches(connection, transaction, script.Text);
            if (script.Id == SecurityMigration)
                ValidateUserSecuritySchema(connection, transaction);
            fingerprint = ComputeFingerprint(connection, transaction);
            InsertVersion(connection, transaction, script.Id, script.Checksum, "MIGRATION", fingerprint);
            Console.WriteLine($"Applied {script.Id}.");
        }
        if (applied.Count == scripts.Count + 1)
            Console.WriteLine("All migrations already applied.");
    }

    private static void ShowStatus(SqlConnection connection, string schema, List<Script> scripts)
    {
        if (!TableExists(connection, null, "SchemaVersions"))
        {
            Console.WriteLine("UNVERSIONED: no SchemaVersions ledger. No changes were made.");
            return;
        }
        var applied = ReadApplied(connection, null);
        ValidateHistory(applied, Checksum(schema), scripts);
        if (applied[^1].Fingerprint != ComputeFingerprint(connection, null))
            throw new InvalidOperationException("Schema fingerprint has changed since the latest migration.");
        if (applied.Any(row => row.Id == SecurityMigration))
            ValidateUserSecuritySchema(connection, null);
        foreach (var row in applied)
            Console.WriteLine($"{row.Id} {row.Checksum} {row.Source} {row.Fingerprint}");
        Console.WriteLine($"Pending migrations: {scripts.Count + 1 - applied.Count}.");
    }

    private static bool TableExists(SqlConnection connection, SqlTransaction? transaction, string name)
    {
        using var command = new SqlCommand("SELECT CASE WHEN OBJECT_ID(@name, 'U') IS NULL THEN 0 ELSE 1 END", connection, transaction);
        command.Parameters.AddWithValue("@name", "dbo." + name);
        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }

    private static List<Applied> ReadApplied(SqlConnection connection, SqlTransaction? transaction)
    {
        using var command = new SqlCommand("SELECT MigrationId, ScriptChecksum, Source, BaselineFingerprint FROM dbo.SchemaVersions ORDER BY MigrationId", connection, transaction);
        using var reader = command.ExecuteReader();
        var result = new List<Applied>();
        while (reader.Read())
            result.Add(new Applied(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.IsDBNull(3) ? null : reader.GetString(3)));
        return result;
    }

    private static void ValidateHistory(List<Applied> applied, string baselineChecksum, List<Script> scripts)
    {
        if (applied.Count < 2 || applied.Count > scripts.Count + 1 ||
            applied[0].Id != BaselineId || applied[0].Checksum != baselineChecksum ||
            applied[0].Source is not ("FRESH" or "LEGACY") || string.IsNullOrWhiteSpace(applied[0].Fingerprint))
            throw new InvalidOperationException("Unknown, incomplete or changed baseline migration history.");
        for (var i = 1; i < applied.Count; i++)
        {
            if (applied[i].Id != scripts[i - 1].Id || applied[i].Checksum != scripts[i - 1].Checksum ||
                applied[i].Source != "MIGRATION")
                throw new InvalidOperationException($"Unknown, missing, out-of-order or modified migration: {applied[i].Id}.");
        }
    }

    private static void InsertVersion(SqlConnection connection, SqlTransaction transaction, string id, string checksum, string source, string fingerprint)
    {
        using var command = new SqlCommand("""
            INSERT INTO dbo.SchemaVersions(MigrationId, ScriptChecksum, ApplicationVersion, Source, BaselineFingerprint)
            VALUES(@id, @checksum, @version, @source, @fingerprint);
            """, connection, transaction);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@checksum", checksum);
        command.Parameters.AddWithValue("@version", AppVersion);
        command.Parameters.AddWithValue("@source", source);
        command.Parameters.AddWithValue("@fingerprint", fingerprint);
        command.ExecuteNonQuery();
    }

    private static void ExecuteBatches(SqlConnection connection, SqlTransaction transaction, string text)
    {
        string tokens = MaskCommentsAndLiterals(text);
        int start = 0;
        foreach (Match separator in Regex.Matches(tokens, @"(?im)^[ \t]*go[ \t]*$"))
        {
            ExecuteBatch(connection, transaction, text[start..separator.Index]);
            start = separator.Index + separator.Length;
        }
        ExecuteBatch(connection, transaction, text[start..]);
    }

    private static void ExecuteBatch(SqlConnection connection, SqlTransaction transaction, string batch)
    {
        if (string.IsNullOrWhiteSpace(batch))
            return;
        Execute(connection, transaction, batch);

        if (Convert.ToInt32(Scalar(connection, transaction, "SELECT CASE WHEN @@TRANCOUNT=1 AND XACT_STATE()=1 THEN 1 ELSE 0 END;")) != 1)
            throw new InvalidOperationException("Migration batch changed the expected transaction state.");
    }

    private static void Execute(SqlConnection connection, SqlTransaction transaction, string sql)
    {
        using var command = new SqlCommand(sql, connection, transaction) { CommandTimeout = 120 };
        command.ExecuteNonQuery();
    }

    private static object? Scalar(SqlConnection connection, SqlTransaction? transaction, string sql)
    {
        using var command = new SqlCommand(sql, connection, transaction) { CommandTimeout = 120 };
        return command.ExecuteScalar();
    }

    private static string ComputeFingerprint(SqlConnection connection, SqlTransaction? transaction)
    {
        using var command = new SqlCommand("""
            SELECT CONCAT(s.name,'.',o.name,'|',c.name,'|',t.name,'|',
                   c.max_length,'|',c.precision,'|',c.scale,'|',c.is_nullable,'|',c.is_identity,'|',
                   COALESCE(dc.name,''),'|',COALESCE(dc.definition,''),'|',
                   COALESCE(CONVERT(varchar(64),ic.seed_value),''),'|',COALESCE(CONVERT(varchar(64),ic.increment_value),''))
            FROM sys.columns c JOIN sys.objects o ON o.object_id=c.object_id
            JOIN sys.schemas s ON s.schema_id=o.schema_id JOIN sys.types t ON c.user_type_id=t.user_type_id
            LEFT JOIN sys.default_constraints dc ON dc.object_id=c.default_object_id
            LEFT JOIN sys.identity_columns ic ON ic.object_id=c.object_id AND ic.column_id=c.column_id
            WHERE s.name='dbo' AND o.name IN ('Users','Customers','RoomTypes','Rooms','Bookings','BookingDetails','Payments')
            ORDER BY o.name,c.name
            """, connection, transaction);
        using var reader = command.ExecuteReader();
        var lines = new StringBuilder();
        while (reader.Read()) lines.AppendLine(reader.GetString(0));
        return Checksum(lines.ToString().Replace("\r\n", "\n"));
    }

    private static void ValidateUserSecuritySchema(SqlConnection connection, SqlTransaction? transaction)
    {
        using var command = new SqlCommand("""
            SELECT dc.definition
            FROM sys.columns c
            JOIN sys.default_constraints dc ON dc.object_id=c.default_object_id
            WHERE c.object_id=OBJECT_ID(N'dbo.Users') AND c.name=N'AuthVersion'
              AND c.system_type_id=TYPE_ID(N'int') AND c.is_nullable=0 AND c.is_identity=0
              AND dc.name=N'DF_Users_AuthVersion';
            """, connection, transaction);
        if (command.ExecuteScalar() is not string defaultDefinition || NormalizeSql(defaultDefinition) != "0")
            throw new InvalidOperationException("Users.AuthVersion column/default mismatch.");
        command.CommandText = """
            SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID(N'dbo.Users') AND name=N'UpdatedAt'
              AND system_type_id=TYPE_ID(N'datetime2') AND scale=7 AND is_nullable=1;
            """;
        if (Convert.ToInt32(command.ExecuteScalar()) != 1)
            throw new InvalidOperationException("Users.UpdatedAt column mismatch.");
        command.CommandText = """
            SELECT definition FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.Users')
              AND name=N'CK_Users_AuthVersion' AND is_disabled=0 AND is_not_trusted=0;
            """;
        if (command.ExecuteScalar() is not string checkDefinition || NormalizeSql(checkDefinition) != "authversion>=0")
            throw new InvalidOperationException("Users.AuthVersion check constraint mismatch.");
    }

    private static void PrintInventory(SqlConnection connection, SqlTransaction transaction)
    {
        using var command = new SqlCommand("""
            SELECT 'Users', COUNT_BIG(*) FROM dbo.Users UNION ALL
            SELECT 'Customers', COUNT_BIG(*) FROM dbo.Customers UNION ALL
            SELECT 'RoomTypes', COUNT_BIG(*) FROM dbo.RoomTypes UNION ALL
            SELECT 'Rooms', COUNT_BIG(*) FROM dbo.Rooms UNION ALL
            SELECT 'Bookings', COUNT_BIG(*) FROM dbo.Bookings UNION ALL
            SELECT 'BookingDetails', COUNT_BIG(*) FROM dbo.BookingDetails UNION ALL
            SELECT 'Payments', COUNT_BIG(*) FROM dbo.Payments;
            """, connection, transaction);
        using var reader = command.ExecuteReader();
        while (reader.Read()) Console.WriteLine($"{reader.GetString(0)}: {reader.GetInt64(1)} row(s)");
        reader.Close();
        using var details = new SqlCommand("""
            SELECT CONCAT('Booking ID range: ', COALESCE(CONVERT(varchar(20),MIN(BookingId)),'NULL'),
                          ' .. ', COALESCE(CONVERT(varchar(20),MAX(BookingId)),'NULL')) FROM dbo.Bookings
            UNION ALL SELECT CONCAT('Payment ID range: ', COALESCE(CONVERT(varchar(20),MIN(PaymentId)),'NULL'),
                          ' .. ', COALESCE(CONVERT(varchar(20),MAX(PaymentId)),'NULL')) FROM dbo.Payments
            UNION ALL SELECT CONCAT('Payment ', Status, ': count=',COUNT_BIG(*),', amount=',SUM(Amount))
                FROM dbo.Payments GROUP BY Status
            UNION ALL SELECT CONCAT('Anomaly bookings without room details: ',COUNT_BIG(*))
                FROM dbo.Bookings b WHERE NOT EXISTS(SELECT 1 FROM dbo.BookingDetails d WHERE d.BookingId=b.BookingId)
            UNION ALL SELECT CONCAT('Legacy zero payments: ',COUNT_BIG(*)) FROM dbo.Payments WHERE Amount=0
            UNION ALL SELECT CONCAT('Completed bookings without actual checkout: ',COUNT_BIG(*))
                FROM dbo.Bookings WHERE Status='COMPLETED' AND ActualCheckOutAt IS NULL
            UNION ALL SELECT CONCAT('Overlapping active room bookings: ',COUNT_BIG(*))
                FROM dbo.BookingDetails a JOIN dbo.BookingDetails b ON a.RoomId=b.RoomId AND a.BookingDetailId<b.BookingDetailId
                JOIN dbo.Bookings x ON x.BookingId=a.BookingId JOIN dbo.Bookings y ON y.BookingId=b.BookingId
                WHERE x.Status IN ('PENDING','CONFIRMED','CHECKED_IN') AND y.Status IN ('PENDING','CONFIRMED','CHECKED_IN')
                  AND x.CheckInDate<y.CheckOutDate AND y.CheckInDate<x.CheckOutDate;
            """, connection, transaction);
        using var detailReader = details.ExecuteReader();
        while (detailReader.Read()) Console.WriteLine(detailReader.GetString(0));
    }

    private static void ValidateBaseline(SqlConnection connection, SqlTransaction transaction, string schemaBody)
    {
        var expected = ParseColumns(schemaBody);
        var actual = new Dictionary<(string, string), Column>();
        using (var command = new SqlCommand("""
            SELECT o.name,c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity
            FROM sys.columns c
            JOIN sys.tables o ON o.object_id=c.object_id
            JOIN sys.schemas s ON s.schema_id=o.schema_id
            JOIN sys.types t ON t.user_type_id=c.user_type_id
            WHERE s.name='dbo';
            """, connection, transaction))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var column = new Column(reader.GetString(0), reader.GetString(1), reader.GetString(2),
                    reader.GetInt16(3), reader.GetByte(4), reader.GetByte(5), reader.GetBoolean(6), reader.GetBoolean(7));
                actual[(column.Table, column.Name)] = column;
            }
        }
        foreach (var expectedColumn in expected)
        {
            if (!actual.TryGetValue((expectedColumn.Table, expectedColumn.Name), out var found) || found != expectedColumn)
                throw new InvalidOperationException($"Baseline column mismatch: {expectedColumn.Table}.{expectedColumn.Name}.");
        }

        var constraints = Regex.Matches(schemaBody, @"(?im)^\s*constraint\s+(\w+)\s+(primary\s+key|unique|check|foreign\s+key)")
            .Select(m => m.Groups[1].Value).ToArray();
        var indexes = Regex.Matches(schemaBody, @"(?im)^\s*create\s+nonclustered\s+index\s+(\w+)")
            .Select(m => m.Groups[1].Value).ToArray();
        using var check = new SqlCommand("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM sys.key_constraints WHERE name=@name AND SCHEMA_NAME(schema_id)='dbo')
              OR EXISTS (SELECT 1 FROM sys.check_constraints WHERE name=@name AND SCHEMA_NAME(schema_id)='dbo' AND is_disabled=0 AND is_not_trusted=0)
              OR EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=@name AND SCHEMA_NAME(schema_id)='dbo' AND is_disabled=0 AND is_not_trusted=0)
              THEN 1 ELSE 0 END
            """, connection, transaction);
        var parameter = check.Parameters.Add("@name", SqlDbType.NVarChar, 128);
        foreach (var name in constraints)
        {
            parameter.Value = name;
            if (Convert.ToInt32(check.ExecuteScalar()) != 1)
                throw new InvalidOperationException($"Baseline constraint missing, disabled or untrusted: {name}.");
        }
        using var indexCheck = new SqlCommand("""
            SELECT CASE WHEN EXISTS (
              SELECT 1 FROM sys.indexes i JOIN sys.tables t ON t.object_id=i.object_id
              WHERE i.name=@name AND SCHEMA_NAME(t.schema_id)='dbo' AND i.is_disabled=0
            ) THEN 1 ELSE 0 END
            """, connection, transaction);
        var indexParameter = indexCheck.Parameters.Add("@name", SqlDbType.NVarChar, 128);
        foreach (var name in indexes)
        {
            indexParameter.Value = name;
            if (Convert.ToInt32(indexCheck.ExecuteScalar()) != 1)
                throw new InvalidOperationException($"Baseline index missing or disabled: {name}.");
        }
        ValidateConstraintDefinitions(connection, transaction, schemaBody);
        if (expected.Count == 0 || constraints.Length == 0 || indexes.Length == 0)
            throw new InvalidOperationException("Cannot derive baseline signature from schema.sql.");
    }

    private static string NormalizeSql(string text) =>
        Regex.Replace(text, @"[\s\[\]()]", "").ToLowerInvariant();

    private static void ValidateConstraintDefinitions(SqlConnection connection, SqlTransaction transaction, string schema)
    {
        foreach (Match table in Regex.Matches(schema, @"(?ims)^\s*create\s+table\s+dbo\.(\w+)\s*\((.*?)^\s*\)\s*;"))
        {
            var tableName = table.Groups[1].Value;
            var body = table.Groups[2].Value;
            foreach (Match expectedDefault in Regex.Matches(body,
                @"(?im)^[ \t]*(\w+)[^\n]*?constraint[ \t]+(DF_\w+)[ \t]+default[ \t]+([^\n]+?)[ \t]*,?[ \t]*$"))
            {
                using var command = new SqlCommand("""
                    SELECT dc.definition FROM sys.default_constraints dc
                    JOIN sys.columns c ON c.object_id=dc.parent_object_id AND c.column_id=dc.parent_column_id
                    WHERE dc.name=@name AND dc.parent_object_id=OBJECT_ID(@table) AND c.name=@column
                    """, connection, transaction);
                command.Parameters.AddWithValue("@table", "dbo." + tableName);
                command.Parameters.AddWithValue("@column", expectedDefault.Groups[1].Value);
                command.Parameters.AddWithValue("@name", expectedDefault.Groups[2].Value);
                var actual = command.ExecuteScalar() as string;
                if (actual is null || NormalizeSql(actual) != NormalizeSql(expectedDefault.Groups[3].Value.TrimEnd(',')))
                    throw new InvalidOperationException($"Baseline default definition mismatch: {expectedDefault.Groups[2].Value}.");
            }
            foreach (Match identity in Regex.Matches(body,
                @"(?im)^[ \t]*(\w+)[ \t]+int[ \t]+identity\([ \t]*(\d+)[ \t]*,[ \t]*(\d+)[ \t]*\)"))
            {
                using var command = new SqlCommand("""
                    SELECT CONVERT(int,seed_value),CONVERT(int,increment_value) FROM sys.identity_columns
                    WHERE object_id=OBJECT_ID(@table) AND name=@column
                    """, connection, transaction);
                command.Parameters.AddWithValue("@table", "dbo." + tableName);
                command.Parameters.AddWithValue("@column", identity.Groups[1].Value);
                using var reader = command.ExecuteReader();
                if (!reader.Read() || reader.GetInt32(0) != int.Parse(identity.Groups[2].Value)
                    || reader.GetInt32(1) != int.Parse(identity.Groups[3].Value))
                    throw new InvalidOperationException($"Baseline identity definition mismatch: {tableName}.{identity.Groups[1].Value}.");
            }
            foreach (Match check in Regex.Matches(body, @"(?im)^\s*constraint\s+(CK_\w+)\s+check\s*\((.*)\)\s*,?\s*$"))
            {
                using var command = new SqlCommand("""
                    SELECT definition FROM sys.check_constraints
                    WHERE name=@name AND parent_object_id=OBJECT_ID(@table)
                    """, connection, transaction);
                command.Parameters.AddWithValue("@name", check.Groups[1].Value);
                command.Parameters.AddWithValue("@table", "dbo." + tableName);
                var actual = command.ExecuteScalar() as string;
                if (actual is null || !EquivalentCheck(check.Groups[2].Value, actual))
                    throw new InvalidOperationException($"Baseline check definition mismatch: {check.Groups[1].Value}.");
            }
            foreach (Match key in Regex.Matches(body, @"(?im)^\s*constraint\s+(PK_\w+|UQ_\w+)\s+(primary\s+key(?:\s+clustered)?|unique)\s*\(([^)]+)\)"))
            {
                ValidateIndex(connection, transaction, tableName, key.Groups[1].Value, key.Groups[3].Value, true, null, key.Groups[1].Value.StartsWith("PK_", StringComparison.Ordinal));
            }
            foreach (Match foreign in Regex.Matches(body,
                @"(?is)constraint\s+(FK_\w+)\s+foreign\s+key\s*\((\w+)\)\s*references\s+dbo\.(\w+)\s*\((\w+)\)\s*on\s+delete\s+(no\s+action|cascade)(?:\s+on\s+update\s+(no\s+action|cascade))?"))
            {
                using var command = new SqlCommand("""
                    SELECT pc.name, rt.name, rc.name, fk.delete_referential_action_desc, fk.update_referential_action_desc
                    FROM sys.foreign_keys fk
                    JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id=fk.object_id
                    JOIN sys.columns pc ON pc.object_id=fkc.parent_object_id AND pc.column_id=fkc.parent_column_id
                    JOIN sys.tables rt ON rt.object_id=fkc.referenced_object_id
                    JOIN sys.columns rc ON rc.object_id=fkc.referenced_object_id AND rc.column_id=fkc.referenced_column_id
                    WHERE fk.name=@name AND fk.parent_object_id=OBJECT_ID(@table) AND SCHEMA_NAME(rt.schema_id)='dbo'
                    """, connection, transaction);
                command.Parameters.AddWithValue("@name", foreign.Groups[1].Value);
                command.Parameters.AddWithValue("@table", "dbo." + tableName);
                using var reader = command.ExecuteReader();
                if (!reader.Read() ||
                    !reader.GetString(0).Equals(foreign.Groups[2].Value, StringComparison.OrdinalIgnoreCase) ||
                    !reader.GetString(1).Equals(foreign.Groups[3].Value, StringComparison.OrdinalIgnoreCase) ||
                    !reader.GetString(2).Equals(foreign.Groups[4].Value, StringComparison.OrdinalIgnoreCase) ||
                    !reader.GetString(3).Equals(foreign.Groups[5].Value.Replace(" ", "_"), StringComparison.OrdinalIgnoreCase) ||
                    !reader.GetString(4).Equals((foreign.Groups[6].Success ? foreign.Groups[6].Value.Replace(" ", "_") : "NO_ACTION"), StringComparison.OrdinalIgnoreCase) ||
                    reader.Read())
                    throw new InvalidOperationException($"Baseline foreign key mismatch: {foreign.Groups[1].Value}.");
            }
        }
        foreach (Match index in Regex.Matches(schema,
            @"(?im)^[ \t]*create[ \t]+nonclustered[ \t]+index[ \t]+(\w+)[ \t]+on[ \t]+dbo\.(\w+)[ \t]*\(([^)]+)\)(?:[ \t]+include[ \t]*\(([^)]+)\))?"))
            ValidateIndex(connection, transaction, index.Groups[2].Value, index.Groups[1].Value, index.Groups[3].Value, false, index.Groups[4].Value, false);
    }

    private static bool EquivalentCheck(string expected, string actual)
    {
        var inExpression = Regex.Match(expected, @"^\s*(\w+)\s+in\s*\((.*)\)\s*$", RegexOptions.IgnoreCase);
        if (!inExpression.Success)
            return NormalizeSql(expected) == NormalizeSql(actual);
        var column = inExpression.Groups[1].Value.ToLowerInvariant();
        var values = inExpression.Groups[2].Value.Split(',').Select(v => NormalizeSql(v));
        var wanted = values.Select(value => column + "=" + value).OrderBy(x => x, StringComparer.Ordinal);
        var found = Regex.Split(NormalizeSql(actual), "or").OrderBy(x => x, StringComparer.Ordinal);
        return wanted.SequenceEqual(found);
    }

    private static void ValidateIndex(SqlConnection connection, SqlTransaction transaction, string table, string name, string columns, bool unique, string? includedColumns, bool primary)
    {
        using var command = new SqlCommand("""
            SELECT c.name, i.is_unique, i.is_primary_key
            FROM sys.indexes i
            JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal > 0
            JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
            WHERE i.object_id=OBJECT_ID(@table) AND i.name=@name AND i.is_disabled=0
            ORDER BY ic.key_ordinal
            """, connection, transaction);
        command.Parameters.AddWithValue("@table", "dbo." + table);
        command.Parameters.AddWithValue("@name", name);
        var found = new List<string>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            if (unique && (!reader.GetBoolean(1) || reader.GetBoolean(2) != primary))
                throw new InvalidOperationException($"Baseline key type mismatch: {name}.");
            found.Add(reader.GetString(0));
        }
        var wanted = columns.Split(',').Select(c => c.Trim()).ToArray();
        if (!found.SequenceEqual(wanted, StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Baseline index columns mismatch: {name}.");
        reader.Close();
        if (includedColumns is null) return;
        using var includeCommand = new SqlCommand("""
            SELECT c.name FROM sys.indexes i
            JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.is_included_column=1
            JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
            WHERE i.object_id=OBJECT_ID(@table) AND i.name=@name
            """, connection, transaction);
        includeCommand.Parameters.AddWithValue("@table", "dbo." + table);
        includeCommand.Parameters.AddWithValue("@name", name);
        var included = new List<string>();
        using var includeReader = includeCommand.ExecuteReader();
        while (includeReader.Read()) included.Add(includeReader.GetString(0));
        var expectedIncluded = includedColumns.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(c => c.Trim()).OrderBy(c => c, StringComparer.OrdinalIgnoreCase);
        if (!included.OrderBy(c => c, StringComparer.OrdinalIgnoreCase).SequenceEqual(expectedIncluded, StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Baseline index included columns mismatch: {name}.");
    }
    private static List<Column> ParseColumns(string schema)
    {
        var result = new List<Column>();
        foreach (Match table in Regex.Matches(schema, @"(?ims)^\s*create\s+table\s+dbo\.(\w+)\s*\((.*?)^\s*\)\s*;"))
        {
            foreach (Match column in Regex.Matches(table.Groups[2].Value,
                @"(?im)^\s*(\w+)\s+(int|bit|date|datetime2|varchar|nvarchar|decimal)\s*(?:\(\s*(\d+)\s*(?:,\s*(\d+)\s*)?\))?\s+(identity\s*\([^)]*\)\s*)?(not\s+null|null)\b"))
            {
                var type = column.Groups[2].Value.ToLowerInvariant();
                var length = type switch
                {
                    "int" => 4, "bit" => 1, "date" => 3, "datetime2" => 8,
                    "varchar" => int.Parse(column.Groups[3].Value),
                    "nvarchar" => int.Parse(column.Groups[3].Value) * 2,
                    "decimal" => 9,
                    _ => throw new InvalidOperationException("Unexpected baseline type.")
                };
                byte precision = type switch { "int" => 10, "bit" => 1, "date" => 10, "datetime2" => 27, "decimal" => byte.Parse(column.Groups[3].Value), _ => 0 };
                byte scale = type switch { "datetime2" => 7, "decimal" => byte.Parse(column.Groups[4].Value), _ => 0 };
                result.Add(new Column(table.Groups[1].Value, column.Groups[1].Value, type, (short)length,
                    precision, scale, column.Groups[6].Value.Equals("null", StringComparison.OrdinalIgnoreCase),
                    column.Groups[5].Success));
            }
        }
        return result;
    }
}
