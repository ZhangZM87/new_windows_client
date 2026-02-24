using System.Data.SQLite;
using log4net;
using PrinterSmart.Db;

namespace PrinterSmart.Models;

internal class LocalQueue
{
    private static readonly ILog log = LogManager.GetLogger(typeof(LocalQueue));
    public string Name { get; set; }
    public string PrinterTime { get; set; }

    //新增
    public static int InsertOrIgnore(string Name, string PrinterTime)
    {
        SQLiteConnection connection = null;
        try
        {
            var dto = new LocalQueue
            {
                Name = Name,
                PrinterTime = PrinterTime
            };
            connection = MySqLite.GetSmartConnection();
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "INSERT OR IGNORE INTO LocalQueue (Name, PrinterTime) VALUES (@Name, @PrinterTime)";
                command.Parameters.AddWithValue("@Name", dto.Name);
                command.Parameters.AddWithValue("@PrinterTime", dto.PrinterTime);
                log.Info($"insert into LocalQuque name:{dto.Name} printerTIme:{dto.PrinterTime}");
                return command.ExecuteNonQuery();
            }
        }
        catch
        {
        }
        finally
        {
            if (connection != null) connection.Close();
            connection = null;
        }

        return 0;
    }
}