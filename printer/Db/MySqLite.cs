using System;
using System.Data.SQLite;
using System.IO;
using System.Threading;
using log4net;
using Printer.Library;

namespace Printer.Db;

public class MySqLite
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(MySqLite));

    // 数据库文件夹
    private static readonly string LocalAppData =
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    public static readonly string DbPath = Path.Combine(LocalAppData, @"Printer", @"Database");

    //与指定的数据库(实际上就是一个文件)建立连接
    private static SQLiteConnection CreateDatabaseConnection(string dbName)
    {
        var xmlConfig = new XmlConfig();
        var dbFilePath = xmlConfig.Read("DbFilePath");
        if (string.IsNullOrEmpty(dbFilePath) || dbFilePath.Contains("jianleng"))
        {
            dbFilePath = Path.Combine(DbPath, dbName);
            if (!string.IsNullOrEmpty(DbPath) && !Directory.Exists(DbPath)) Directory.CreateDirectory(DbPath);
            xmlConfig.UpdateAll("DbFilePath", dbFilePath);
        }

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

    //// 使用全局静态变量保存连接
    //private static SQLiteConnection connection = GetConnection();


    //执行非查询SQL语句代码，适用于建表、增删改等
    public static void ExecuteNonQuery(string sql)
    {
        // 确保连接打开
        using var connection = GetConnection();
        connection.Open();
        try
        {
            using var tr = connection.BeginTransaction();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                command.ExecuteNonQuery();
            }

            tr.Commit();
        }
        catch (Exception ex)
        {
            Log.Error(ex.ToString());
        }
    }

    public static void ExecuteQuery(string sql)
    {
        // 确保连接打开
        using var connection = GetConnection();
        connection.Open();

        using var tr = connection.BeginTransaction();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = sql;

            // 执行查询会返回一个SQLiteDataReader对象
            var reader = command.ExecuteReader();

            //reader.Read()方法会从读出一行匹配的数据到reader中。注意：是一行数据。
            while (reader.Read())
            {
                // 有一系列的Get方法，方法的参数是列数。意思是获取第n列的数据，转成Type返回。
                // 比如这里的语句，意思就是：获取第0列的数据，转成int值返回。
                var time = reader.GetInt64(0);
            }
        }

        tr.Commit();
    }

    public static SQLiteConnection GetConnection(string dbName = "PrinterDb.db")
    {
        // 确保连接打开
        //Open(connection);
        //connection.Open ();
        return CreateDatabaseConnection(dbName);
    }


    public static int GetDeviceMibSetting(long deviceId)
    {
        try
        {
            using var connection = GetConnection();
            connection.Open();
            var sql = "SELECT MibEnable FROM CloudPrinter WHERE DeviceId = @DeviceId;";
            using var command = new SQLiteCommand(sql, connection);
            command.Parameters.AddWithValue("@DeviceId", deviceId);
            using var reader = command.ExecuteReader();
            if (reader.Read()) return int.Parse(reader["MibEnable"].ToString());
        }
        catch (Exception ex)
        {
            Log.Error("查询数据库状态失败ex:" + ex);
        }

        return 0;
    }
}