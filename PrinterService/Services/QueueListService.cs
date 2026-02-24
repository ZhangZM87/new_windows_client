using System;
using System.Data.SQLite;
using PrinterService.Db;

namespace PrinterService.Services;

internal class QueueListService
{
    public static int ProduceAsync(PrinterCommon.Models.DbModel.Queue item)
    {
        try
        {
            var query = "INSERT INTO Queue (Key, Content, Status, ExecuteTime) " +
                        "VALUES (@Key, @Content, @Status, @ExecuteTime)";

            using var connection = MySqLite.GetQueueConnection();
            connection.Open();
            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@Key", item.Key);
            cmd.Parameters.AddWithValue("@Content", item.Content);
            cmd.Parameters.AddWithValue("@Status", 0);
            cmd.Parameters.AddWithValue("@ExecuteTime", item.ExecuteTime);
            return cmd.ExecuteNonQuery();
        }
        catch
        {
            // ignored
        }

        return 0;
    }

    public static PrinterCommon.Models.DbModel.Queue ConsumeAsync()
    {
        var query = "SELECT * FROM Queue WHERE Status = 0 "
                    + "AND ExecuteTime <= @ExecuteTime ORDER BY ExecuteTime LIMIT 1"
            ;
        PrinterCommon.Models.DbModel.Queue item = null;

        using var connection = MySqLite.GetQueueConnection();
        connection.Open();
        using var cmd = new SQLiteCommand(query, connection);
        cmd.Parameters.AddWithValue("@ExecuteTime", DateTime.Now);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            item = new PrinterCommon.Models.DbModel.Queue
            {
                Id = Convert.ToInt32(reader["Id"]),
                Key = Convert.ToString(reader["Key"]),
                Content = Convert.ToString(reader["Content"]),
                Status = Convert.ToInt32(reader["Status"]),
                ExecuteTime = Convert.ToDateTime(reader["ExecuteTime"])
            };

        return item;
    }

    public static bool UpdateStatus(int id, int status)
    {
        var query = "UPDATE Queue SET Status = @Status WHERE Id = @Id";

        using var connection = MySqLite.GetQueueConnection();
        connection.Open();
        using var cmd = new SQLiteCommand(query, connection);
        cmd.Parameters.AddWithValue("@Status", status);
        cmd.Parameters.AddWithValue("@Id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    public static int ClearKey(string key)
    {
        using var connection = MySqLite.GetQueueConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"DELETE FROM Queue WHERE Key=@Key AND Status=1";
        command.Parameters.AddWithValue("@Key", key);
        return command.ExecuteNonQuery();
    }

    public static PrinterCommon.Models.DbModel.Queue GetLastLoopQueue()
    {
        var query = "SELECT * FROM Queue WHERE Key='Voice' AND Content LIKE '%LoopVoice%' ORDER BY Id DESC LIMIT 1";
        PrinterCommon.Models.DbModel.Queue item = null;
        using var connection = MySqLite.GetQueueConnection();
        connection.Open();
        using var cmd = new SQLiteCommand(query, connection);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            item = new PrinterCommon.Models.DbModel.Queue
            {
                Id = Convert.ToInt32(reader["Id"]),
                Key = Convert.ToString(reader["Key"]),
                Content = Convert.ToString(reader["Content"]),
                Status = Convert.ToInt32(reader["Status"]),
                ExecuteTime = Convert.ToDateTime(reader["ExecuteTime"])
            };

        return item;
    }
}