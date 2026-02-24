using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Threading;
using log4net;
using PrinterSmart.Properties;

namespace PrinterSmart.Db;

public class MySqLite
{
    private static readonly ILog log = LogManager.GetLogger(typeof(MySqLite));

    private static readonly SQLiteConnection connection = CreateSmarkConnection();

    //与指定的数据库(实际上就是一个文件)建立连接
    private static SQLiteConnection CreateDatabaseConnection()
    {
        var dbFilePath = GetDatabasePath();
        //log.Info("dbFilePath:" + dbFilePath);
        var maxRetries = 5;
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

    //创建分库
    private static SQLiteConnection CreateSmarkConnection()
    {
        var dbFilePath = GetDatabasePath();
        dbFilePath = dbFilePath.Replace("PrinterDb.db", "SmarkDb.db");
        var maxRetries = 3;
        var retries = 0;
        while (retries < maxRetries)
            try
            {
                return new SQLiteConnection($"DataSource = {dbFilePath};Version=3;busy_timeout=3000;journal_mode=WAL;");
            }
            catch
            {
                Thread.Sleep(1000);
                retries++;
            }

        return new SQLiteConnection($"DataSource = {dbFilePath};Version=3;busy_timeout=3000;journal_mode=WAL;");
    }

    private static string GetDatabasePath()
    {
        var dbPath = Settings.Default.DbFilePath;
        if (!string.IsNullOrEmpty(dbPath)) return dbPath;
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        dbPath = Path.Combine(localAppData, @"Printer", @"Database");
        return Path.Combine(dbPath, "PrinterDb.db");
    }

    private static void Open(SQLiteConnection connection)
    {
        if (connection.State != ConnectionState.Open) connection.Open();
    }

    //执行非查询SQL语句代码，适用于建表、增删改等
    public static void ExecuteNonQuery(string sql)
    {
        // 确保连接打开
        Open(connection);
        try
        {
            using (var tr = connection.BeginTransaction())
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    command.ExecuteNonQuery();
                }

                tr.Commit();
            }
        }
        catch (Exception ex)
        {
            log.Error(ex.ToString());
        }
    }


    public static SQLiteConnection GetConnection()
    {
        return CreateDatabaseConnection();
    }

    public static SQLiteConnection GetSmartConnection()
    {
        return CreateSmarkConnection();
    }

    public static void CreateDbTables()
    {
        try
        {
            ExecuteNonQuery("CREATE TABLE IF NOT EXISTS WinJobs (" +
                            "Id  INTEGER PRIMARY KEY," +
                            "Code INTEGER," +
                            "Type INTEGER," +
                            "FileUrl TEXT," +
                            "LocalPath TEXT," +
                            "JobId INTEGER," +
                            "pPrinterName TEXT," +
                            "pDocument TEXT," +
                            "Submitted TEXT," +
                            "TotalPages INTEGER," +
                            "pStatus TEXT," +
                            "Status TEXT," +
                            "dmSize TEXT," +
                            "dmOrientation TEXT," +
                            "dmPaperSize TEXT," +
                            "dmPaperLength TEXT," +
                            "dmPaperWidth TEXT," +
                            "dmScale TEXT," +
                            "dmCopies TEXT," +
                            "dmDefaultSource TEXT," +
                            "dmPrintQuality TEXT," +
                            "dmColor TEXT," +
                            "dmDuplex TEXT," +
                            "dmMediaType TEXT," +
                            "Deleted INTEGER," +
                            "UnitPrice TEXT," +
                            "Price TEXT," +
                            "Item1 TEXT," +
                            "item2 TEXT," +
                            "item3 TEXT," +
                            "item4 TEXT," +
                            "CONSTRAINT uc_JobId_Submitted UNIQUE (JobId, Submitted));"
            );
            ExecuteNonQuery("CREATE TABLE IF NOT EXISTS PrinterFiles (" +
                            "Id  INTEGER PRIMARY KEY," +
                            "DeviceSN TEXT," +
                            "Code INTEGER," +
                            "FileId INTEGER," +
                            "FileUrl TEXT," +
                            "LocalPath TEXT," +
                            "FileName TEXT," +
                            "CreatedAt DATETIME," +
                            "Status INTEGER," +
                            "Deleted INTEGER," +
                            "Item1 TEXT," +
                            "item2 TEXT," +
                            "item3 TEXT," +
                            "item4 TEXT);"
            );
            ExecuteNonQuery("CREATE TABLE IF NOT EXISTS LocalQueue (" +
                            "Name TEXT," +
                            "PrinterTime TEXT," +
                            "CONSTRAINT uc_Name_PrinterTime UNIQUE (Name, PrinterTime));"
            );
            ExecuteNonQuery("CREATE TABLE IF NOT EXISTS WaitQueue (" +
                            "Name TEXT," +
                            "PrinterTime TEXT," +
                            "CONSTRAINT uc_Name_PrinterTime UNIQUE (Name, PrinterTime));"
            );
        }
        catch (Exception ex)
        {
            log.Error("CreateDbTables", ex);
        }
    }
}