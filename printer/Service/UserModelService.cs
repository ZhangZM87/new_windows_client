using System;
using System.Data.SQLite;
using log4net;
using Printer.Db;
using Printer.Library;
using PrinterCommon.Models.DbModel;

namespace Printer.Service;

internal class UserModelService
{
    private static readonly ILog log = LogManager.GetLogger(typeof(UserModelService));

    //保存打印任务
    public static int Insert(User user)
    {
        try
        {
            using var connection = MySqLite.GetConnection();
            connection.Open();
            var insertSql = "INSERT OR REPLACE INTO Users (Id, DeviceSn, Password, DeviceOldSn)" +
                            " VALUES ('1', '" + user.DeviceSn + "', '" + user.Password + "', '" + user.DeviceOldSn +
                            "')";
            using var command = new SQLiteCommand(insertSql, connection);
            return command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            log.Error("Insert", ex);
        }

        return 0;
    }

    //保存打印任务
    public static User GetDetail()
    {
        User user = null;
        try
        {
            using var connection = MySqLite.GetConnection();
            connection.Open();
            var query = "SELECT * FROM Users WHERE Id='1'";
            using var command = new SQLiteCommand(query, connection);
            using var reader = command.ExecuteReader();
            if (!reader.HasRows) return null;
            while (reader.Read())
                user = new User
                {
                    Id = reader["Id"].ToString(),
                    DeviceSn = reader["DeviceSn"].ToString(),
                    Password = reader["Password"].ToString(),
                    DeviceOldSn = reader["DeviceOldSn"].ToString()
                };
        }
        catch (Exception ex)
        {
            log.Error("GetDetail", ex);
        }

        return user;
    }

    //保存打印任务状态
    public static int UpdateSn(string deviceSn, string deviceOldSn, string accessToken)
    {
        try
        {
            deviceOldSn = string.IsNullOrEmpty(deviceOldSn) ? deviceSn : deviceOldSn;
            if (string.IsNullOrEmpty(deviceSn) && string.IsNullOrEmpty(deviceOldSn)) return 0;
            using var connection = MySqLite.GetConnection();
            connection.Open();
            var updateSql = "UPDATE Users SET  DeviceSn ='" + deviceSn + "', DeviceOldSn='" + deviceOldSn +
                            "', Item1='" + accessToken + "' WHERE Id = '1'";
            using var command = new SQLiteCommand(updateSql, connection);
            var xmlConfig = new XmlConfig();
            _ = xmlConfig.UpdateAll("DeviceSn", deviceSn);
            return command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            log.Error("UpdateSn", ex);
        }

        return 0;
    }

    //保存打印任务状态
    public static void UpdatePwd(string password)
    {
        try
        {
            using var connection = MySqLite.GetConnection();
            connection.Open();
            var updateSql = "UPDATE Users SET  Password ='" + password + "' WHERE Id = '1'";
            using var command = new SQLiteCommand(updateSql, connection);
            command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            log.Error("UpdatePwd", ex);
        }
    }
}