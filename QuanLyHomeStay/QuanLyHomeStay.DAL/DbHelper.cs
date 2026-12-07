using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace QuanLyHomeStay.DAL;

public static class DbHelper
{
    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_connectionString))
                return _connectionString;

            _connectionString = LoadConnectionStringFromConfig();
            return _connectionString;
        }
        set => _connectionString = value;
    }

    private static string LoadConnectionStringFromConfig()
    {
        const string fallback = @"Server=(localdb)\MSSQLLocalDB;Database=QuanLyHomeStay;Integrated Security=True;TrustServerCertificate=True;";
        try
        {
            var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(configPath))
                return fallback;

            using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var csSection) &&
                csSection.TryGetProperty("DefaultConnection", out var defaultCs))
            {
                var value = defaultCs.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                    return value;
            }
        }
        catch
        {
            // Fallback to default LocalDB connection string
        }

        return fallback;
    }

    public static SqlConnection CreateConnection() => new(ConnectionString);

    public static bool TestConnection(out string? errorMessage)
    {
        try
        {
            using var conn = CreateConnection();
            conn.Open();
            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }

    public static SqlParameter Param(string name, object? value) =>
        new(name, value ?? DBNull.Value);

    public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);
        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);
        conn.Open();
        return cmd.ExecuteScalar();
    }

    public static DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);
        using var adapter = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);
        return dt;
    }

    public static string GetString(SqlDataReader reader, string column, string defaultValue = "")
    {
        var idx = reader.GetOrdinal(column);
        return reader.IsDBNull(idx) ? defaultValue : reader.GetString(idx);
    }

    public static string? GetNullableString(SqlDataReader reader, string column)
    {
        var idx = reader.GetOrdinal(column);
        return reader.IsDBNull(idx) ? null : reader.GetString(idx);
    }

    public static int GetInt32(SqlDataReader reader, string column, int defaultValue = 0)
    {
        var idx = reader.GetOrdinal(column);
        return reader.IsDBNull(idx) ? defaultValue : Convert.ToInt32(reader.GetValue(idx));
    }

    public static int? GetNullableInt32(SqlDataReader reader, string column)
    {
        var idx = reader.GetOrdinal(column);
        return reader.IsDBNull(idx) ? null : Convert.ToInt32(reader.GetValue(idx));
    }

    public static decimal GetDecimal(SqlDataReader reader, string column, decimal defaultValue = 0)
    {
        var idx = reader.GetOrdinal(column);
        return reader.IsDBNull(idx) ? defaultValue : Convert.ToDecimal(reader.GetValue(idx));
    }

    public static bool GetBoolean(SqlDataReader reader, string column, bool defaultValue = false)
    {
        var idx = reader.GetOrdinal(column);
        return reader.IsDBNull(idx) ? defaultValue : Convert.ToBoolean(reader.GetValue(idx));
    }

    public static DateTime GetDateTime(SqlDataReader reader, string column)
    {
        var idx = reader.GetOrdinal(column);
        return reader.GetDateTime(idx);
    }

    public static DateTime? GetNullableDateTime(SqlDataReader reader, string column)
    {
        var idx = reader.GetOrdinal(column);
        return reader.IsDBNull(idx) ? null : reader.GetDateTime(idx);
    }
}
