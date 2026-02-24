using System;
using System.Data.SQLite;
using System.IO;
using log4net;
using Printer.Db;
using PrinterUtility.Config;

namespace Printer.Config;

internal class DatabaseConfig 
    //: IInitialize
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(DatabaseConfig));

    public int Order()
    {
        return 0;
    }


    public void Initialize()
    {
        //CreateDbTables();
    }

    private static void CreateDbTables()
    {
        try
        {
            MySqLite.ExecuteNonQuery("CREATE TABLE IF NOT EXISTS PrintJobs (" +
                                     "Id TEXT PRIMARY KEY," +
                                     "DeviceId TEXT," +
                                     "FilePath TEXT," +
                                     "FileUrl TEXT," +
                                     "LocalPath TEXT," +
                                     "DeviceName TEXT," +
                                     "CreatedAt DATETIME," +
                                     "Copies INTEGER," +
                                     "Status INTEGER," +
                                     "Result TEXT," +
                                     "JobSettings TEXT," +
                                     "IsDeleted INTEGER DEFAULT 0," +
                                     "Num INTEGER DEFAULT 0," +
                                     "SubmitJobDate TEXT);"
            );
            MySqLite.ExecuteNonQuery("CREATE TABLE IF NOT EXISTS Users (" +
                                     "Id TEXT PRIMARY KEY," +
                                     "DeviceSn TEXT," +
                                     "Password TEXT," +
                                     "DeviceOldSn TEXT," +
                                     "Item1 TEXT," +
                                     "item2 TEXT," +
                                     "item3 TEXT," +
                                     "item4 TEXT);"
            );
            MySqLite.ExecuteNonQuery("CREATE TABLE IF NOT EXISTS CloudPrinter (" +
                                     "DeviceId INTEGER PRIMARY KEY," +
                                     "DeviceSN TEXT," +
                                     "PrinterName TEXT," +
                                     "PrinterStatus INTEGER," +
                                     "ErrorMsg TEXT," +
                                     "FailStatus TEXT," +
                                     "IsTonerLow INTEGER," +
                                     "IsBidiEnabled INTEGER," +
                                     "IsDoorOpened INTEGER," +
                                     "IsInError INTEGER," +
                                     "IsIoActive INTEGER," +
                                     "IsCoverOpen INTEGER," +
                                     "IsOutOfPaper INTEGER," +
                                     "IsOffline INTEGER," +
                                     "IsPaperJammed INTEGER," +
                                     "IsPaused INTEGER," +
                                     "LastStatusTime TEXT," +
                                     "IsWarmingUp INTEGER);"
            );
            MySqLite.ExecuteNonQuery("CREATE TABLE IF NOT EXISTS LocalPrinter (" +
                                     "Name TEXT PRIMARY KEY," +
                                     "PaperSize TEXT," +
                                     "PaperSource TEXT," +
                                     "PrinterResolution TEXT," +
                                     "Item1 TEXT," +
                                     "item2 TEXT," +
                                     "item3 TEXT," +
                                     "item4 TEXT);"
            );
            MySqLite.ExecuteNonQuery("CREATE TABLE IF NOT EXISTS Plugins (" +
                                     "DeviceId INTEGER PRIMARY KEY," +
                                     "Name TEXT," +
                                     "Code TEXT," +
                                     "PastDate TEXT," +
                                     "Status INTEGER," +
                                     "RunStatus INTEGER," +
                                     "Item1 TEXT," +
                                     "item2 TEXT," +
                                     "item3 TEXT," +
                                     "item4 TEXT);"
            );
            MySqLite.ExecuteNonQuery("CREATE TABLE IF NOT EXISTS Settings (" +
                                     "Key  TEXT PRIMARY KEY," +
                                     "Value TEXT," +
                                     "Item1 TEXT," +
                                     "item2 TEXT," +
                                     "item3 TEXT," +
                                     "item4 TEXT);"
            );
            MySqLite.ExecuteNonQuery("CREATE TABLE IF NOT EXISTS PrinterQueue (" +
                                     "Id TEXT PRIMARY KEY," +
                                     "Status INTEGER," +
                                     "JobId INTEGER," +
                                     "PrinterTime DATETIME);"
            );
            MySqLite.ExecuteNonQuery("CREATE TABLE IF NOT EXISTS PrinterOrder (" +
                                     "Id TEXT PRIMARY KEY," +
                                     "Status INTEGER," +
                                     "PrinterTime DATETIME);"
            );

            EnsureMibEnableColumnExists();
            EnsurePrinterDescColumnExists();
            EnsurePrinterSyncColumnExists();
            //Console.Read();
            CreateQueueDatabase();
            CreateSmarkDatabase();
        }
        catch (Exception ex)
        {
            Log.Error("CreateDbTables", ex);
        }
    }

    private static void EnsurePrinterSyncColumnExists()
    {
        try
        {
            // 检查是否存在 MibEnable 字段
            var columnExists = CheckIfColumnExists("PrintJobs", "Sync");

            // 如果不存在，则添加 MibEnable 字段
            if (!columnExists) MySqLite.ExecuteNonQuery("ALTER TABLE PrintJobs ADD COLUMN Sync INTEGER ");
        }
        catch (Exception ex)
        {
            Log.Error("EnsurePrinterDescColumnExists", ex);
        }
    }

    public static void CreateQueueDatabase()
    {
        try
        {
            var connectionString = Path.Combine(MySqLite.DbPath, "QueueDb.db");
            using var connection = new SQLiteConnection("DataSource = " + connectionString);
            connection.Open();
            using (var command = new SQLiteCommand(
                       "CREATE TABLE IF NOT EXISTS Queue (" +
                       "ID INTEGER PRIMARY KEY AUTOINCREMENT," +
                       "Key TEXT," +
                       "Content TEXT," +
                       "Status INTEGER," +
                       "ExecuteTime DATETIME);", connection))
            {
                command.ExecuteNonQuery();
            }

            // 创建 ErrorQueue 表
            using (var command = new SQLiteCommand(
                       "CREATE TABLE IF NOT EXISTS ErrorQueue (" +
                       "ID INTEGER PRIMARY KEY AUTOINCREMENT, " +
                       "AlertCode INTEGER, " +
                       "ErrorOrigin TEXT, " +
                       "JobId TEXT," +
                       "Deleted INTEGER," +
                       "CreateTime DATETIME);", connection))
            {
                command.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex.ToString());
        }
    }

    public static void CreateSmarkDatabase()
    {
        try
        {
            var connectionString = Path.Combine(MySqLite.DbPath, "SmarkDb.db");
            using var connection = new SQLiteConnection("DataSource = " + connectionString);
            connection.Open();
            using (var command = new SQLiteCommand(
                       "CREATE TABLE IF NOT EXISTS WinJobs (" +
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
                       "CONSTRAINT uc_JobId_Submitted UNIQUE (JobId, Submitted));", connection))
            {
                command.ExecuteNonQuery();
            }

            using (var command = new SQLiteCommand(
                       "CREATE TABLE IF NOT EXISTS PrinterFiles (" +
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
                       "item4 TEXT);", connection))
            {
                command.ExecuteNonQuery();
            }

            using (var command = new SQLiteCommand(
                       "CREATE TABLE IF NOT EXISTS LocalQueue (" +
                       "Name TEXT," +
                       "PrinterTime TEXT," +
                       "CONSTRAINT uc_Name_PrinterTime UNIQUE (Name, PrinterTime));", connection))
            {
                command.ExecuteNonQuery();
            }

            using (var command = new SQLiteCommand(
                       "CREATE TABLE IF NOT EXISTS WaitQueue (" +
                       "Name TEXT," +
                       "PrinterTime TEXT," +
                       "CONSTRAINT uc_Name_PrinterTime UNIQUE (Name, PrinterTime));", connection))
            {
                command.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex.ToString());
        }
    }

    private static void EnsureMibEnableColumnExists()
    {
        try
        {
            // 检查是否存在 MibEnable 字段
            var columnExists = CheckIfColumnExists("CloudPrinter", "MibEnable");

            // 如果不存在，则添加 MibEnable 字段
            if (!columnExists)
                MySqLite.ExecuteNonQuery("ALTER TABLE CloudPrinter ADD COLUMN MibEnable INTEGER DEFAULT 0");
        }
        catch (Exception ex)
        {
            Log.Error("EnsureMibEnableColumnExists", ex);
        }
    }

    private static void EnsurePrinterDescColumnExists()
    {
        try
        {
            // 检查是否存在 MibEnable 字段
            var columnExists = CheckIfColumnExists("CloudPrinter", "Description");

            // 如果不存在，则添加 MibEnable 字段
            if (!columnExists)
                MySqLite.ExecuteNonQuery("ALTER TABLE CloudPrinter ADD COLUMN Description TEXT DEFAULT ''");
        }
        catch (Exception ex)
        {
            Log.Error("EnsurePrinterDescColumnExists", ex);
        }
    }

    private static bool CheckIfColumnExists(string tableName, string columnName)
    {
        try
        {
            // 使用 SQL 查询检查列是否存在
            var query = $"PRAGMA table_info({tableName})";
            using var connection = MySqLite.GetConnection();
            connection.Open();
            using var command = new SQLiteCommand(query, connection);
            using var reader = command.ExecuteReader();
            while (reader.Read())
                if (reader["name"].ToString() == columnName)
                    return true;

            return false;
        }
        catch (Exception ex)
        {
            Log.Error("CheckIfColumnExists", ex);
            return false;
        }
    }
}