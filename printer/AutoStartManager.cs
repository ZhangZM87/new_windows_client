using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using IWshRuntimeLibrary;
using log4net;
using File = System.IO.File;

namespace Printer;

public class AutoStartManager
{
    /// <summary>
    ///     快捷方式名称-任意自定义
    /// </summary>
    private const string QuickName = "无人自助打印";

    private static readonly ILog log = LogManager.GetLogger(typeof(AutoStartManager));

    /// <summary>
    ///     自动获取系统自动启动目录
    /// </summary>
    private string systemStartPath => Environment.GetFolderPath(Environment.SpecialFolder.Startup);

    /// <summary>
    ///     自动获取程序完整路径
    /// </summary>
    private string appAllPath => GetApprefPath();

    //Process.GetCurrentProcess().MainModule.FileName;
    /// <summary>
    ///     自动获取桌面目录
    /// </summary>
    private string desktopPath => Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

    /// <summary>
    ///     设置开机自动启动-只需要调用改方法就可以了参数里面的bool变量是控制开机启动的开关的，默认为开启自启启动
    /// </summary>
    /// <param name="onOff">自启开关</param>
    public void SetMeAutoStart(bool onOff = true)
    {
        if (onOff) //开机启动
        {
            //获取启动路径应用程序快捷方式的路径集合
            log.Info("appAllPath" + appAllPath);
            var shortcutPaths = GetQuickFromFolder(systemStartPath, appAllPath);
            switch (shortcutPaths.Count)
            {
                //存在2个以快捷方式则保留一个快捷方式-避免重复多于
                case >= 2:
                {
                    for (var i = 1; i < shortcutPaths.Count; i++)
                    {
                        log.Info("shortcutPaths" + shortcutPaths[i]);
                        DeleteFile(shortcutPaths[i]);
                    }

                    break;
                }
                //不存在则创建快捷方式
                case < 1:
                    CreateShortcut(systemStartPath, QuickName, appAllPath, QuickName);
                    break;
            }
        }
        else //开机不启动
        {
            //获取启动路径应用程序快捷方式的路径集合
            var shortcutPaths = GetQuickFromFolder(systemStartPath, appAllPath);
            //存在快捷方式则遍历全部删除
            if (shortcutPaths.Count <= 0) return;
            foreach (var t in shortcutPaths)
                DeleteFile(t);
        }
        //创建桌面快捷方式-如果需要可以取消注释
        //CreateDesktopQuick(desktopPath, QuickName, appAllPath);
    }

    /// <summary>
    ///     向目标路径创建指定文件的快捷方式
    /// </summary>
    /// <param name="directory">目标目录</param>
    /// <param name="shortcutName">快捷方式名字</param>
    /// <param name="targetPath">文件完全路径</param>
    /// <param name="description">描述</param>
    /// <param name="iconLocation">图标地址</param>
    /// <returns>成功或失败</returns>
    private bool CreateShortcut(string directory, string shortcutName, string targetPath, string description = null,
        string iconLocation = null)
    {
        try
        {
            //目录不存在则创建
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            //添加引用 Com 中搜索 Windows Script Host Object Model
            //合成路径
            var shortcutPath = Path.Combine(directory, string.Format("{0}.lnk", shortcutName));
            log.Info("shortcutPath" + shortcutPath);
            log.Info("targetPath" + targetPath);
            var shell = new WshShell();
            //创建快捷方式对象
            var shortcut = (IWshShortcut)shell.CreateShortcut(shortcutPath);
            //指定目标路径
            shortcut.TargetPath = targetPath;
            //设置起始位置
            shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
            //设置运行方式，默认为常规窗口
            shortcut.WindowStyle = 1;
            //设置备注
            shortcut.Description = description;
            //设置图标路径
            shortcut.IconLocation = string.IsNullOrWhiteSpace(iconLocation) ? targetPath : iconLocation;
            //保存快捷方式
            shortcut.Save();
            return true;
        }
        catch (Exception ex)
        {
            log.Info("CreateShortcut", ex);
        }

        return false;
    }

    /// <summary>
    ///     获取指定文件夹下指定应用程序的快捷方式路径集合
    /// </summary>
    /// <param name="directory">文件夹</param>
    /// <param name="targetPath">目标应用程序路径</param>
    /// <returns>目标应用程序的快捷方式</returns>
    private List<string> GetQuickFromFolder(string directory, string targetPath)
    {
        var tempStrs = new List<string>();
        tempStrs.Clear();
        var files = Directory.GetFiles(directory, "*.lnk");
        if (files.Length < 1) return tempStrs;
        tempStrs.AddRange(from t in files let tempStr = GetAppPathFromQuick(t) where tempStr == targetPath select t);

        return tempStrs;
    }

    /// <summary>
    ///     获取快捷方式的目标文件路径-用于判断是否已经开启了自动启动
    /// </summary>
    /// <param name="shortcutPath"></param>
    /// <returns></returns>
    private string GetAppPathFromQuick(string shortcutPath)
    {
        //快捷方式文件的路径 = @"d:\Test.lnk";
        if (!File.Exists(shortcutPath)) return "";
        var shell = new WshShell();
        var shortct = (IWshShortcut)shell.CreateShortcut(shortcutPath);
        //快捷方式文件指向的路径.Text = 当前快捷方式文件IWshShortcut类.TargetPath;
        //快捷方式文件指向的目标目录.Text = 当前快捷方式文件IWshShortcut类.WorkingDirectory;
        return shortct.TargetPath;

    }

    /// <summary>
    ///     根据路径删除文件-用于取消自启时从计算机自启目录删除程序的快捷方式
    /// </summary>
    /// <param name="path">路径</param>
    private void DeleteFile(string path)
    {
        var attr = File.GetAttributes(path);
        if (attr == FileAttributes.Directory)
            Directory.Delete(path, true);
        else
            File.Delete(path);
    }

    /// <summary>
    ///     在桌面上创建快捷方式-如果需要可以调用
    /// </summary>
    /// <param name="desktopPath">桌面地址</param>
    /// <param name="appPath">应用路径</param>
    public void CreateDesktopQuick(string desktopPath = "", string quickName = "", string appPath = "")
    {
        var shortcutPaths = GetQuickFromFolder(desktopPath, appPath);
        //如果没有则创建
        if (shortcutPaths.Count < 1) CreateShortcut(desktopPath, quickName, appPath, "软件描述");
    }

    private string GetApprefPath()
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, QuickName) + ".exe";
    }
}