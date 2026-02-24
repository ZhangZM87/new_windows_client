using FreeSql;
using log4net;
using PrinterUtility.Db.Extent;
using System;
using System.Diagnostics;

namespace PrinterUtility.Db;

public class SqlLiteDbContextUtil
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(SqlLiteDbContextUtil));

    public static IFreeSql InitializeDatabase(string dbFilePath, bool useAutoSync = false)
    {
        var connectionString = $"Data Source={dbFilePath}";
        var freeSql = new FreeSqlBuilder()
            .UseConnectionString(DataType.Sqlite, $"{connectionString};Cache=Shared;Mode=ReadWriteCreate;")
            .UseAutoSyncStructure(useAutoSync)
            .UseMonitorCommand(x =>
            {
                //Log.Info(x.CommandText);
                //Debug.WriteLine(x.CommandText);
            })
            .Build()
            .WithBaseEntityAop();
        // 设置 PRAGMA 指令
        freeSql.Ado.ExecuteNonQuery("PRAGMA journal_mode=WAL;");
        var journalMode = freeSql.Ado.QuerySingle<string>("PRAGMA journal_mode;");
        Debug.WriteLine($"Journal Mode: {journalMode}"); // 如果返回 "wal"，表示启用成功
        Log.Info($"Journal Mode: {journalMode}"); // 如果返回 "wal"，表示启用成功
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
        return freeSql;
    }
}