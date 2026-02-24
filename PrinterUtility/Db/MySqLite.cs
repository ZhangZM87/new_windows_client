using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Threading;
using log4net;
using PrinterUtility.Print;
using PrinterUtility.Properties;

namespace PrinterUtility.Db;

public class MySqLite
{
    private static readonly ILog log = LogManager.GetLogger(typeof(MySqLite));

    //与指定的数据库(实际上就是一个文件)建立连接
    private static SQLiteConnection CreateDatabaseConnection(string dbName = "QueueDb.db")
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var dbPath = Path.Combine(localAppData, @"Printer", @"Database");
        dbPath = Path.Combine(dbPath, dbName);

        var maxRetries = 3;
        var retries = 0;
        while (retries < maxRetries)
            try
            {
                return new SQLiteConnection("DataSource = " + dbPath);
            }
            catch
            {
                Thread.Sleep(1000);
                retries++;
            }

        return new SQLiteConnection("DataSource = " + dbPath);
    }

    private static SQLiteConnection CreateQueueConnection()
    {
        var dbFilePath = Settings.Default.DbFilePath;
        dbFilePath = dbFilePath.Replace("PrinterDb.db", "QueueDb.db");
        var maxRetries = 3;
        var retries = 0;
        while (retries < maxRetries)
            try
            {
                return new SQLiteConnection("DataSource = " + dbFilePath);
            }
            catch
            {
                Thread.Sleep(1000);
                retries++;
            }

        return new SQLiteConnection("DataSource = " + dbFilePath);
    }
    // 使用全局静态变量保存连接
    //private static SQLiteConnection connection = CreateDatabaseConnection();

    // 判断连接是否处于打开状态
    private static void Open(SQLiteConnection connection)
    {
        if (connection.State != ConnectionState.Open) connection.Open();
    }

    public static SQLiteConnection GetConnection()
    {
        // 确保连接打开
        return CreateDatabaseConnection();
    }

    public static SQLiteConnection GetQueueConnection()
    {
        // 确保连接打开
        return CreateQueueConnection();
    }

    // 插入错误队列消息
    public static void InsertErrorQueue(PrinterError error)
    {
        log.Info("ErrorQueue===Start");
        using (var connection = CreateDatabaseConnection())
        {
            connection.Open();

            using (var command = new SQLiteCommand(
                       "INSERT INTO ErrorQueue (AlertCode, ErrorOrigin, CreateTime, JobId, Deleted) " +
                       "VALUES (@AlertCode, @ErrorOrigin, @CreateTime, @JobId, @Deleted);", connection))
            {
                command.Parameters.AddWithValue("@AlertCode", error.AlertCode);
                command.Parameters.AddWithValue("@ErrorOrigin", error.ErrorOrigin);
                command.Parameters.AddWithValue("@CreateTime", DateTime.Now);
                command.Parameters.AddWithValue("@JobId", error.JobId);
                command.Parameters.AddWithValue("@Deleted", 0);
                command.ExecuteNonQuery();
            }
        }

        log.Info("ErrorQueue===End");
    }

    public static void DeleteErrorQueue(PrinterError error)
    {
        log.Info("DeleteErrorQueue===Start");
        using (var connection = CreateDatabaseConnection())
        {
            connection.Open();

            using (var command = new SQLiteCommand(
                       "UPDATE ErrorQueue SET Deleted = 1 WHERE Id = @Id;", connection))
            {
                command.Parameters.AddWithValue("@Id", error.Id);
                var rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                    log.Info($"Successfully marked record with Id={error.Id} as deleted.");
                else
                    log.Warn($"No record found with Id={error.Id}.");
            }
        }

        log.Info("DeleteErrorQueue===End");
    }

    public static PrinterError GetLatestError(string processName = "PrinterService")
    {
        PrinterError error = null;
        try
        {
            using var connection = CreateDatabaseConnection();
            connection.Open();
            var sql = "SELECT ID, AlertCode, ErrorOrigin, CreateTime, JobId " +
                      "FROM ErrorQueue where Deleted = 0 and ErrorOrigin = '" + processName + "' " +
                      "ORDER BY CreateTime DESC " +
                      "LIMIT 1;";
            using var command = new SQLiteCommand(sql, connection);
            using var reader = command.ExecuteReader();
            if (reader.Read())
                error = new PrinterError
                {
                    Id = int.Parse(reader["ID"].ToString()),
                    AlertCode = int.Parse(reader["AlertCode"].ToString()),
                    ErrorOrigin = reader["ErrorOrigin"].ToString(),
                    JobId = reader["JobId"].ToString()
                };
        }
        catch (Exception e)
        {
            log.Error(e);
        }

        return error;
    }
}