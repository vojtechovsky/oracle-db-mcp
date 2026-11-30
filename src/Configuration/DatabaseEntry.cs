using System.Text.Json.Serialization;

namespace OracleDbMcp.Configuration;

/// <summary>
/// Represents a single preconfigured Oracle database connection entry.
/// </summary>
public class DatabaseEntry
{
    /// <summary>
    /// Oracle username (the login, not the schema owner).
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Host of the Oracle database server, e.g. <c>COMTEST9</c> or <c>10.52.12.20</c>.
    /// </summary>
    public string DbServer { get; set; } = string.Empty;

    /// <summary>
    /// Service name used in the connect descriptor. Defaults to <see cref="DbServer"/> when empty,
    /// which is correct for the test servers where host and service share a name. Set it when they
    /// differ, e.g. host <c>10.52.12.20</c> with service <c>coregwceora1</c>.
    /// </summary>
    public string? ServiceName { get; set; }

    /// <summary>
    /// Password supplied inline in configuration. Ignored when <see cref="PasswordFile"/> is set.
    /// Defaults to <see cref="Username"/> when neither is set. Never serialized to tool output.
    /// </summary>
    [JsonIgnore]
    public string? Password { get; set; }

    /// <summary>
    /// Path to a file holding only the password (one line, trailing CR/LF trimmed - leading and
    /// trailing spaces in the password itself are preserved). Must resolve to an absolute path;
    /// supports <c>~/</c>, <c>~\</c>, and environment variables, but not a bare relative path.
    /// This is the preferred way to hold a real password: the secret lives outside this
    /// repository and outside appsettings.json. Never serialized to tool output.
    /// </summary>
    [JsonIgnore]
    public string? PasswordFile { get; set; }

    /// <summary>
    /// Human-readable description of this database entry, shown to the user when selecting a target DB.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Compact target identifier in USERNAME@DBSERVER form (e.g. PVOX@COMTEST2).
    /// This is the preferred way to reference a database in prompts and tool calls.
    /// </summary>
    public string Target => $"{Username}@{DbServer}";
}
