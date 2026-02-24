using System;
using System.Data.SQLite;
using log4net;
using Printer.Db;
using PrinterCommon.Models.DbModel;

namespace Printer.Service;

internal class PluginsService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PluginsService));

    public static int InsertPlugin(Plugins plugin)
    {
        try
        {
            // 连接到 SQLite 数据库
            using var connection = MySqLite.GetConnection();
            connection.Open();
            var sql =
                "INSERT OR REPLACE INTO Plugins (DeviceId, Code, PastDate, Status, RunStatus) VALUES (@DeviceId, @Code, @PastDate, @Status, @RunStatus)";
            using var command = new SQLiteCommand(sql, connection);
            command.Parameters.AddWithValue("@DeviceId", plugin.DeviceId);
            command.Parameters.AddWithValue("@Code", plugin.Code);
            command.Parameters.AddWithValue("@PastDate", plugin.PastDate);
            command.Parameters.AddWithValue("@Status", plugin.Status);
            command.Parameters.AddWithValue("@RunStatus", plugin.RunStatus);
            return command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Log.Info("InsertCloudPrinter", ex);
        }

        return 0;
    }
}