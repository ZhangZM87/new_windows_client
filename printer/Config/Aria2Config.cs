using System;
using System.Diagnostics;
using System.IO;
using log4net;
using PrinterUtility.Config;

namespace Printer.Config;

internal class Aria2Config : IInitialize
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(Aria2Config));
    public int Order()
    {
        return 999;
    }

    public void Initialize()
    {
        try
        {
            // 获取应用程序的根目录
            var appDirectory = AppDomain.CurrentDomain.BaseDirectory;

            // 拼接出 aria2c.exe 的完整路径
            var aria2cPath = Path.Combine(appDirectory, "OutTools", "aria2", "aria2c.exe");

            // 获取 aria2 所在的目录 (即 aria2c.exe 的父目录)
            var aria2cDir = Path.GetDirectoryName(aria2cPath);

            // 检查并更新用户环境变量 PATH
            UpdatePathEnvironmentVariable(aria2cDir, EnvironmentVariableTarget.User);

            // 检查并更新系统环境变量 PATH（需要管理员权限）
            UpdatePathEnvironmentVariable(aria2cDir, EnvironmentVariableTarget.Machine);

            Debug.WriteLine($"已将 {aria2cDir} 添加到用户和系统环境变量 PATH 中。");
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }
    }

    private void UpdatePathEnvironmentVariable(string newDir, EnvironmentVariableTarget target)
    {
        // 获取当前目标（用户或系统）的 PATH 环境变量
        var currentPath = Environment.GetEnvironmentVariable("PATH", target);

        // 如果当前路径为空，直接使用新路径
        if (string.IsNullOrEmpty(currentPath))
        {
            currentPath = newDir;
        }
        else if (!currentPath.Contains(newDir))
        {
            // 如果 PATH 不包含新路径，则添加新路径
            currentPath += ";" + newDir;
        }
        else
        {
            // 如果路径已经存在于 PATH 中，则无需重复添加
            Debug.WriteLine($"{newDir} 已存在于 {target} 的 PATH 中，无需重复添加。");
            return;
        }

        // 更新目标的环境变量 PATH
        Environment.SetEnvironmentVariable("PATH", currentPath, target);
    }
}