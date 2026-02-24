using System;
using System.Data.SQLite;
using System.Threading.Tasks;
using PrinterSmart.Db;

namespace PrinterSmart.Models;

internal class WaitQueue
{
    private static SQLiteConnection connection;
    public string Name { get; set; }
    public string PrinterTime { get; set; }

    //新增
    public static int Insert(string Name, string PrinterTime)
    {
        var connection = GetConnection();
        try
        {
            var dto = new WaitQueue
            {
                Name = Name,
                PrinterTime = PrinterTime
            };
            //connection = MySqLite.GetSmartConnection();
            //connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "INSERT OR IGNORE INTO WaitQueue (Name, PrinterTime) VALUES (@Name, @PrinterTime)";
                command.Parameters.AddWithValue("@Name", dto.Name);
                command.Parameters.AddWithValue("@PrinterTime", dto.PrinterTime);
                return command.ExecuteNonQuery();
            }
        }
        catch
        {
        }

        return 0;
    }

    public static async Task<int> InsertAsync(string Name, string PrinterTime)
    {
        var sqLiteConnection = GetConnection();
        try
        {
            var dto = new WaitQueue
            {
                Name = Name,
                PrinterTime = PrinterTime
            };
            //connection = MySqLite.GetSmartConnection();
            //connection.Open();
            using var command = sqLiteConnection.CreateCommand();
            command.CommandText = "INSERT OR IGNORE INTO WaitQueue (Name, PrinterTime) VALUES (@Name, @PrinterTime)";
            command.Parameters.AddWithValue("@Name", dto.Name);
            command.Parameters.AddWithValue("@PrinterTime", dto.PrinterTime);
            return await command.ExecuteNonQueryAsync();
        }
        catch (Exception)
        {
        }

        return 0;
    }

    public static SQLiteConnection GetConnection()
    {
        if (connection == null)
        {
            connection = MySqLite.GetSmartConnection();
            connection.Open();
        }

        return connection;
    }
}