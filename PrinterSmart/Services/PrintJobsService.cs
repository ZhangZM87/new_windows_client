using PrinterSmart.Db;
using System.Data.SQLite;

namespace PrinterSmart.Services
{
    internal class PrintJobsService
    {
        public static bool IsExist(string id)
        {
            using var connection = MySqLite.GetConnection();
            connection.Open();
            var query = "SELECT * FROM PrintJobs WHERE Id='" + id + "'";
            using var command = new SQLiteCommand(query, connection);
            using var reader = command.ExecuteReader();
            return reader.HasRows;
        }
    }
}
