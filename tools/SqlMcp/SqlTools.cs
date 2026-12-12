using System.ComponentModel;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using ModelContextProtocol.Server;

namespace SqlMcp
{
    [McpServerToolType]
    public static class SqlTools
    {
        private const int MaxRows = 200;
        private const int CommandTimeoutSeconds = 30;

        private static string ConnectionString =>
            Environment.GetEnvironmentVariable("SQL_CONNECTION_STRING")
            ?? throw new InvalidOperationException("SQL_CONNECTION_STRING environment variable is not set.");

        [McpServerTool(Name = "list_tables", ReadOnly = true)]
        [Description("Lists all user tables in the database with their schema and row count.")]
        public static async Task<string> ListTables()
        {
            const string sql = @"
SELECT s.name AS [schema], t.name AS [table], SUM(p.rows) AS [rows]
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
GROUP BY s.name, t.name
ORDER BY s.name, t.name;";
            return await RunReadOnly(sql, null);
        }

        [McpServerTool(Name = "describe_table", ReadOnly = true)]
        [Description("Describes a table: columns with types, nullability and primary key, plus its foreign keys.")]
        public static async Task<string> DescribeTable(
            [Description("Table name, optionally schema-qualified, e.g. 'Users' or 'dbo.Users'.")] string table)
        {
            const string sql = @"
SELECT c.name AS [column],
       ty.name + CASE
           WHEN ty.name IN ('nvarchar', 'nchar') THEN '(' + IIF(c.max_length = -1, 'max', CAST(c.max_length / 2 AS varchar)) + ')'
           WHEN ty.name IN ('varchar', 'char', 'varbinary') THEN '(' + IIF(c.max_length = -1, 'max', CAST(c.max_length AS varchar)) + ')'
           WHEN ty.name IN ('decimal', 'numeric') THEN '(' + CAST(c.precision AS varchar) + ',' + CAST(c.scale AS varchar) + ')'
           ELSE '' END AS [type],
       c.is_nullable AS [nullable],
       c.is_identity AS [identity],
       IIF(pk.column_id IS NULL, 0, 1) AS [primary_key]
FROM sys.columns c
JOIN sys.types ty ON ty.user_type_id = c.user_type_id
LEFT JOIN (
    SELECT ic.object_id, ic.column_id
    FROM sys.indexes i
    JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    WHERE i.is_primary_key = 1
) pk ON pk.object_id = c.object_id AND pk.column_id = c.column_id
WHERE c.object_id = OBJECT_ID(@table)
ORDER BY c.column_id;

SELECT fk.name AS [foreign_key],
       COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS [column],
       OBJECT_SCHEMA_NAME(fkc.referenced_object_id) + '.' + OBJECT_NAME(fkc.referenced_object_id) AS [references_table],
       COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS [references_column]
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
WHERE fk.parent_object_id = OBJECT_ID(@table);";
            return await RunReadOnly(sql, new SqlParameter("@table", SqlDbType.NVarChar, 256) { Value = table });
        }

        [McpServerTool(Name = "query", ReadOnly = true)]
        [Description("Runs a read-only SQL query (SELECT) and returns up to 200 rows per result set. " +
                     "The query runs in a transaction that is always rolled back, so it cannot change data. " +
                     "Use 'execute' for INSERT, UPDATE or DELETE.")]
        public static async Task<string> Query(
            [Description("The T-SQL query to run.")] string sql)
        {
            return await RunReadOnly(sql, null);
        }

        [McpServerTool(Name = "execute", Destructive = true)]
        [Description("Runs a T-SQL statement that changes data (INSERT, UPDATE, DELETE, or DDL) and commits it. " +
                     "Returns the number of affected rows and any result sets. Changes are permanent.")]
        public static async Task<string> Execute(
            [Description("The T-SQL statement to run.")] string sql)
        {
            await using var connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
            try
            {
                string result = await RunCommand(connection, transaction, sql, null);
                await transaction.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return $"Error (rolled back, nothing was changed): {ex.Message}";
            }
        }

        private static async Task<string> RunReadOnly(string sql, SqlParameter? parameter)
        {
            await using var connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
            try
            {
                return await RunCommand(connection, transaction, sql, parameter);
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
            finally
            {
                // Always roll back, so read tools never change data.
                if (transaction.Connection != null)
                    await transaction.RollbackAsync();
            }
        }

        private static async Task<string> RunCommand(SqlConnection connection, SqlTransaction transaction, string sql, SqlParameter? parameter)
        {
            await using var command = new SqlCommand(sql, connection, transaction)
            {
                CommandTimeout = CommandTimeoutSeconds
            };
            if (parameter != null)
                command.Parameters.Add(parameter);

            var output = new StringBuilder();
            await using var reader = await command.ExecuteReaderAsync();
            int resultSet = 0;
            do
            {
                if (reader.FieldCount == 0)
                    continue;

                resultSet++;
                if (resultSet > 1)
                    output.AppendLine();

                var columns = Enumerable.Range(0, reader.FieldCount).Select(reader.GetName);
                output.AppendLine(string.Join(" | ", columns));

                int rows = 0;
                bool truncated = false;
                while (await reader.ReadAsync())
                {
                    if (rows == MaxRows)
                    {
                        truncated = true;
                        break;
                    }
                    var values = Enumerable.Range(0, reader.FieldCount)
                        .Select(i => reader.IsDBNull(i) ? "NULL" : Convert.ToString(reader.GetValue(i)) ?? "");
                    output.AppendLine(string.Join(" | ", values));
                    rows++;
                }
                output.AppendLine(truncated ? $"({MaxRows}+ rows, truncated)" : $"({rows} rows)");
            }
            while (await reader.NextResultAsync());

            await reader.CloseAsync();
            if (reader.RecordsAffected >= 0)
                output.AppendLine($"Rows affected: {reader.RecordsAffected}");

            return output.Length == 0 ? "OK" : output.ToString();
        }
    }
}
