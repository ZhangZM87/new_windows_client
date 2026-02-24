using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using FreeSql;
using log4net;
using Printer.Library;
using PrinterCommon.Attributes;
using PrinterUtility.Config;
using PrinterUtility.Db.Extent;

namespace Printer.Db;

internal class SqlLiteDbContext
    : IInitialize
{
    private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    private static readonly string LocalAppData =
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    public static readonly string DbPath = Path.Combine(LocalAppData, @"Printer", @"Database");

    public static IFreeSql PrinterDb { get; private set; }

    public static IFreeSql QueueDb { get; private set; }

    public static IFreeSql SmartDb { get; private set; }

    public int Order()
    {
        return 0;
    }

    public async void Initialize()
    {
        try
        {
            var dbName = "PrinterDb.db";
            var connectString = await CreateDatabasePathAsync(dbName);
            PrinterDb = InitializeDatabaseAsync(connectString);
            var queueString = Path.Combine(MySqLite.DbPath, "QueueDb.db");
            QueueDb = InitializeDatabaseAsync(queueString);
            var smartDbString = Path.Combine(MySqLite.DbPath, "SmarkDb.db");
            SmartDb = InitializeDatabaseAsync(smartDbString);
            SyncAllDatabaseStructures();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"数据库初始化错误: {ex}");
        }
    }


    private static async Task<string> CreateDatabasePathAsync(string dbName)
    {
        var xmlConfig = new XmlConfig();
        var dbFilePath = xmlConfig.Read("DbFilePath");

        // 如果 dbFilePath 为空或包含 "jianleng"，则更新路径
        if (!string.IsNullOrEmpty(dbFilePath) && !dbFilePath.Contains("jianleng")) return dbFilePath;
        dbFilePath = Path.Combine(DbPath, dbName);

        // 检查并创建数据库路径
        if (!string.IsNullOrEmpty(DbPath) && !Directory.Exists(DbPath)) Directory.CreateDirectory(DbPath);

        await xmlConfig.UpdateAll("DbFilePath", dbFilePath);

        return dbFilePath;
    }

    // 初始化数据库并返回 IFreeSql 实例
    internal IFreeSql InitializeDatabaseAsync(string connectPath)
    {
        try
        {
            var connectString = "Data Source = " + connectPath;
            var freeSql = new FreeSqlBuilder()
                .UseConnectionString(DataType.Sqlite, $"{connectString};Cache=Shared;Mode=ReadWriteCreate;")
                //.UseAutoSyncStructure(true)
                .UseMonitorCommand(
                    cmd => { 
                    }
                )
                .Build()
                .WithBaseEntityAop();
            // 设置 PRAGMA 指令
            freeSql.Ado.ExecuteNonQuery("PRAGMA journal_mode=WAL;");
            freeSql.Aop.CurdAfter += (s, e) =>
            {
                if (e.Exception == null) return;

                string fullSql = e.Sql;

                if (e.DbParms != null && e.DbParms.Length > 0)
                {
                    foreach (var p in e.DbParms)
                    {
                        // 确保字符串值用引号包裹，避免 SQL 拼接错误
                        var value = p.Value is string || p.Value is DateTime
                            ? $"'{p.Value}'"
                            : p.Value?.ToString() ?? "NULL";

                        fullSql = fullSql.Replace(p.ParameterName, value);
                    }
                }
                // 只记录有异常的 SQL
                Log.Error($"Error SQL: {fullSql}, Exception: {e.Exception.Message}");
                Debug.WriteLine($"Error SQL: {fullSql}, Exception: {e.Exception.Message}");
            };

            var journalMode = freeSql.Ado.QuerySingle<string>("PRAGMA journal_mode;");

            Debug.WriteLine($"Journal Mode: {journalMode}"); // 如果返回 "wal"，表示启用成功
            Log.Info($"Journal Mode: {journalMode}");
            return freeSql;
        }
        catch (Exception ex)
        {
            Log.Error($" InitializeDatabaseAsync path{connectPath} Sql 异常:{ex.Message}");
            Debug.WriteLine(ex);
        }

        return null;
    }

    // 同步所有数据库的结构
    internal void SyncAllDatabaseStructures()
    {
        #region todo 删除列，保证数据能够同步,1.3.5.2 后续版本移除
        try
        {
            //// 执行更新操作
            //var updateSql = "UPDATE CloudPrinter SET LastStatusTime = @LastStatusTime";
            //var parameters = new { LastStatusTime = DateTime.Now };
            //PrinterDb.Ado.ExecuteNonQuery(updateSql, parameters);

            // 删除列操作
            var sql = "ALTER TABLE PrintJobs DROP COLUMN SubmitJobDate;";
            PrinterDb.Ado.ExecuteNonQuery(sql);
        }
        catch (Exception ex)
        {
            Log.Error($"SyncAllDatabaseStructures{ex}");
        }

        #endregion


        SyncDatabaseStructure(PrinterDb, "Printer");
        SyncDatabaseStructure(QueueDb, "Queue");
        SyncDatabaseStructure(SmartDb, "Smark");
    }

    // 同步单个数据库的结构
    internal void SyncDatabaseStructure(IFreeSql db, string databaseName)
    {
        try
        {
            // 指定要加载的程序集路径
            var assemblyName = "PrinterCommon, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null";
            // 加载指定的程序集
            var targetAssembly = Assembly.Load(assemblyName);
            var typesToSync = targetAssembly.GetTypes()
                .Where(t => t.GetCustomAttributes(typeof(DatabaseAttribute), true)
                    .Any(attr => ((DatabaseAttribute)attr).Name == databaseName))
                .ToArray();

            db.CodeFirst.SyncStructure(typesToSync);
        }
        catch (Exception ex)
        {
            Log.Error($" SyncDatabaseStructure name{databaseName} Sql 异常:{ex.Message}");
            Debug.WriteLine($"同步 {databaseName} 数据库结构时出错: {ex}");
        }
    }
}