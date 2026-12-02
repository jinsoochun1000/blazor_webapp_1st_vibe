using System;
using Oracle.ManagedDataAccess.Client;

var connStr = Environment.GetEnvironmentVariable("ORACLE_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(connStr))
{
    Console.Error.WriteLine("Set the ORACLE_CONNECTION_STRING environment variable first.");
    return;
}

try
{
    using var conn = new OracleConnection(connStr);
    await conn.OpenAsync();

    using var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT COUNT(*) FROM TB_BOARD";
    var count = await cmd.ExecuteScalarAsync();
    Console.WriteLine($"TB_BOARD row count: {count}");

    cmd.CommandText = "SELECT BOARD_ID, TITLE, WRITER_ID, CATEGORY, VIEW_COUNT, CREATED_AT, TO_CHAR(SUBSTR(CONTENT, 1, 50)) FROM TB_BOARD WHERE ROWNUM <= 3 ORDER BY BOARD_ID DESC";
    using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        Console.WriteLine($"ID: {reader[0]}, Title: {reader[1]}, Writer: {reader[2]}, Cat: {reader[3]}, Views: {reader[4]}, Date: {reader[5]}, Content: {reader[6]}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}




