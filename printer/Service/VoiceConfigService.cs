using System;
using System.Data.SQLite;
using System.Threading.Tasks;
using log4net;
using Newtonsoft.Json;
using Printer.Db;
using PrinterCommon.Models.DbModel;

namespace Printer.Service;

internal class VoiceConfigService
{
    private static readonly ILog log = LogManager.GetLogger(typeof(VoiceConfig));

    public static async Task<int> Insert(VoiceConfig model)
    {
        try
        {
            // 连接到 SQLite 数据库
            using (var connection = MySqLite.GetConnection("QueueDb.db"))
            {
                connection.Open();

                var sql =
                    "INSERT OR REPLACE INTO VoiceConfig (Checked, Tag, Content,FilePath,Limit) VALUES (@Checked, @Tag, @Content,@FilePath,@Limit);";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Checked", model.Checked);
                    command.Parameters.AddWithValue("@DeviceId", model.Tag);
                    command.Parameters.AddWithValue("@Content", model.Content);
                    command.Parameters.AddWithValue("@FilePath", model.FilePath);
                    command.Parameters.AddWithValue("@Limit", model.Limit);
                    return command.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            log.Info($"InsertCloud VoiceConfig err{ex},param{JsonConvert.ToString(model)}");
        }

        return await Task.FromResult<int>(default);
    }
}