using log4net;
using PrinterUtility.Db;
using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.Threading.Tasks;
using Settings = PrinterCommon.Models.DbModel.Settings;

namespace Printer.Service;

internal class SettingService(IFreeSql dbContext)
    : BaseServiceAsync<Settings, int>(dbContext)
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(SettingService));
    public int Insert(Settings settings)
    {
        //var query = "INSERT OR REPLACE INTO Settings (Key, Value, Item1, Item2, Item3, Item4) " +
        //            "VALUES (@Key, @Value, @Item1, @Item2, @Item3, @Item4)";

        //using var connection = MySqLite.GetConnection();
        //connection.Open();
        //using var cmd = new SQLiteCommand(query, connection);
        //cmd.Parameters.AddWithValue("@Key", settings.Key);
        //cmd.Parameters.AddWithValue("@Value", settings.Value);
        //cmd.Parameters.AddWithValue("@Item1", settings.Item1);
        //cmd.Parameters.AddWithValue("@Item2", settings.Item2);
        //cmd.Parameters.AddWithValue("@Item3", settings.Item3);
        //cmd.Parameters.AddWithValue("@Item4", settings.Item4);
        //return cmd.ExecuteNonQuery();

        return DbContext.InsertOrUpdate<Settings>()
            .SetSource(settings)
            .ExecuteAffrows();
    }

    public async new Task Update(PrinterCommon.Models.DbModel.Settings settings)
    {
        //var query = "UPDATE Settings SET Value = @Value, Item1 = @Item1, Item2 = @Item2, " +
        //            "Item3 = @Item3, Item4 = @Item4 WHERE Key = @Key";

        //using var connection = MySqLite.GetConnection();
        //connection.Open();
        //using var cmd = new SQLiteCommand(query, connection);
        //cmd.Parameters.AddWithValue("@Key", settings.Key);
        //cmd.Parameters.AddWithValue("@Value", settings.Value);
        //cmd.Parameters.AddWithValue("@Item1", settings.Item1);
        //cmd.Parameters.AddWithValue("@Item2", settings.Item2);
        //cmd.Parameters.AddWithValue("@Item3", settings.Item3);
        //cmd.Parameters.AddWithValue("@Item4", settings.Item4);

        //cmd.ExecuteNonQuery();
        await this.DbContext.Update<PrinterCommon.Models.DbModel.Settings>()
            .Set(x => x.Key, settings.Key)
            .Set(x => x.Value, settings.Value)
            .Set(x => x.Item1, settings.Item1)
            .Set(x => x.Item2, settings.Item2)
            .Set(x => x.Item3, settings.Item3)
            .Set(x => x.Item4, settings.Item4)
            .Where(x => settings.Key.Equals(x.Key))
            .ExecuteAffrowsAsync();
    }

    public async Task Delete(string key)
    {
        //var query = "DELETE FROM Settings WHERE Key = @Key";

        //using var connection = MySqLite.GetConnection();
        //connection.Open();
        //using var cmd = new SQLiteCommand(query, connection);
        //cmd.Parameters.AddWithValue("@Key", key);
        //cmd.ExecuteNonQuery();

        await this.DbContext.Delete<PrinterCommon.Models.DbModel.Settings>()
           .Where(x => key.Equals(x.Key))
           .ExecuteAffrowsAsync();
    }

    public Settings Get(string key)
    {
        return this.DbContext.Select<Settings>().Where(x => key.Equals(x.Key, StringComparison.OrdinalIgnoreCase)).ToOne();
    }



    public static void Add(string key, string value)
    {
        try
        {
            var query = "INSERT OR REPLACE INTO Settings (Id,Key, Value) " +
                        "VALUES (@Id,@Key, @Value)";
            using var connection = Db.MySqLite.GetConnection();
            connection.Open();
            //connection.Open();
            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@Id", 0);
            cmd.Parameters.AddWithValue("@Key", key);
            cmd.Parameters.AddWithValue("@Value", value);
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            Debug.WriteLine(ex);
            // ignored
        }
    }

    public static string Read(string key)
    {
        string value = null;
        try
        {
            var query = "SELECT * FROM Settings WHERE Key = @Key";
            using var connection = Db.MySqLite.GetConnection();
            connection.Open();
            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@Key", key);
            using var reader = cmd.ExecuteReader();
            if (reader.Read()) value = reader["Value"].ToString();
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            Debug.WriteLine(ex);
            // ignored
        }

        return value;
    }
}