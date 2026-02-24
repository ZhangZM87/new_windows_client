using System.Data;
using System.Data.SQLite;
using System.Threading;
using log4net;
using PrinterService.Properties;

namespace PrinterService.Db;

public class MySqLite
{
    private static readonly ILog log = LogManager.GetLogger(typeof(MySqLite));

    //与指定的数据库(实际上就是一个文件)建立连接
    private static SQLiteConnection CreateDatabaseConnection(string dbName = "PrinterDb.db")
    {
        var dbFilePath = Settings.Default.DbFilePath;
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

    private static SQLiteConnection CreateQueueConnection()
    {
        var dbFilePath =
            Settings.Default
                .DbFilePath; //"C:\\Users\\EDY\\AppData\\Local\\Printer\\Database\\PrinterDb.db"; //Properties.Settings.Default.DbFilePath;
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
}