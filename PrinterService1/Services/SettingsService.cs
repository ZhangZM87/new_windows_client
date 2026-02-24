using log4net;
using PrinterCommon.Models.DbModel;
using PrinterUtility.Db;
using System;

namespace PrinterService.Services;

internal class SettingsService(IFreeSql dbContext)
    : BaseServiceAsync<Settings, int>(dbContext)
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(SettingsService));


    public Settings GetSettings(string key)
    {
        return this.DbContext.Select<Settings>().Where(x => key.Equals(x.Key, StringComparison.OrdinalIgnoreCase)).ToOne();
    }

    //public static Settings Get(string key)
    //{
    //    var query = "SELECT * FROM Settings WHERE Key = @Key";
    //    Settings settings = null;
    //    try
    //    {
    //        SQLiteConnection connection;
    //        using (connection = MySqLite.GetConnection())
    //        {
    //            connection.Open();
    //            using (var cmd = new SQLiteCommand(query, connection))
    //            {
    //                cmd.Parameters.AddWithValue("@Key", key);
    //                using (var reader = cmd.ExecuteReader())
    //                {
    //                    if (reader.Read())
    //                        settings = new Settings
    //                        {
    //                            Key = reader["Key"].ToString(),
    //                            Value = reader["Value"].ToString(),
    //                            Item1 = reader["Item1"].ToString(),
    //                            Item2 = reader["Item2"].ToString(),
    //                            Item3 = reader["Item3"].ToString(),
    //                            Item4 = reader["Item4"].ToString()
    //                        };
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception exception)
    //    {
    //        Log.Error(exception.Message);
    //        // ignored
    //    }

    //    return settings;
    //}
}