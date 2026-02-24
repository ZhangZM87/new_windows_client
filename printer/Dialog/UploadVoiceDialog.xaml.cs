using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using HandyControl.Controls;
using log4net;
using Microsoft.Win32;
using Printer.Components;
using Printer.Library;
using Printer.Properties;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class UploadVoiceDialog
{
    private static readonly ILog log = LogManager.GetLogger(typeof(UploadVoiceDialog));
    private readonly VoicePlugin plugin;
    private readonly string tag;
    private string _resourcePath;


    public Action<string, VoiceFile> UpdateSetting;


    public UploadVoiceDialog(string tag, VoicePlugin plugin)
    {
        InitializeComponent();
        DataContext = this;
        this.tag = tag;
        this.plugin = plugin;
        Init();
    }

    public VoiceFile VoiceFile { get; set; } = new();
    public event EventHandler ChildWindowCancel;

    private void Init()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var workingDirectory = Path.Combine(localAppData, @"Printer", @"resource");
        if (workingDirectory != null) _resourcePath = Path.Combine(workingDirectory, "uploadVoice");
        UpdateSetting += plugin.UpdateSettings;
    }


    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(VoiceFile.FileUrl))
        {
            Growl.Warning(LangHelper.GetLocalizedString("UploadAudioTip1"));
            return;
        }

        // 获取运行程序资源目录
        var targetDirectory = _resourcePath;
        if (string.IsNullOrEmpty(targetDirectory))
        {
            Growl.Warning(LangHelper.GetLocalizedString("TargetDirectoryNotExist",formatArgs: targetDirectory));
            return;
        }

        var targetFileName = string.Empty;
        try
        {
            if (!Directory.Exists(targetDirectory)) Directory.CreateDirectory(targetDirectory);
            targetFileName = Path.Combine(targetDirectory, Path.GetFileName(VoiceFile.FileUrl));
            // 使用 File.Copy 方法复制文件
            File.Copy(VoiceFile.FileUrl, targetFileName, true);
            log.Info($"文件复制成功 source{VoiceFile.FileUrl}--> target{targetFileName}");
        }
        catch (Exception ex)
        {
            // 处理可能发生的异常
            log.Info($"文件复制失败 source{VoiceFile.FileUrl}--> target{targetFileName} ex{ex}");
        }

        Growl.Info(LangHelper.GetLocalizedString("SaveSuccessful"));
        UpdateSetting?.Invoke(tag, VoiceFile);
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        VoiceFile.FileName = "";
        VoiceFile.FileUrl = "";
        VoiceFile.FileSize = "";
        // hidden
        //this.Show();
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    ///     打开文件管理器,仅支持音频文件
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// <exception cref="NotImplementedException"></exception>
    private void OpenFileDialog(object sender, MouseButtonEventArgs e)
    {
        var fileDialog = new OpenFileDialog
        {
            Filter = "音频文件|*.mp3;*.wav;*.aac;*.flac;*.ogg"
        };
        if (!(fileDialog.ShowDialog() ?? false)) return;
        UploadBorder.Visibility = Visibility.Collapsed;
        var file = fileDialog.FileName;
        var fileName = Path.GetFileName(file);
        var fileSize = GetFileSize(file);


        //if (fileSize > 1024 * 1024 * 10)
        //{
        //    Growl.Warning("文件大小不能超过10M");
        //    return;
        //}

        VoiceFile.FileName = fileName;
        VoiceFile.FileUrl = file;
        VoiceFile.FileSize = fileSize;

        //显示文件信息
        FileDetails.Visibility = Visibility.Visible;
    }

    public static string GetFileSize(string filePath)
    {
        var fileInfo = new FileInfo(filePath);

        // 检查文件是否存在
        if (!fileInfo.Exists) throw new FileNotFoundException("File not found", filePath);

        double fileSize = fileInfo.Length;

        // 将字节转换为KB或MB
        if (fileSize < 1024) return $"{fileSize} B";
        return fileSize < 1024 * 1024 ? $"{fileSize / 1024.0:0.00} KB" : $"{fileSize / (1024.0 * 1024.0):0.00} MB";
    }
}

public class VoiceFile : INotifyPropertyChanged
{
    private string _fileName;
    private string _fileSize;
    private string _fileUrl;

    public string FileName
    {
        get => _fileName;
        set
        {
            _fileName = value;
            OnPropertyChanged();
        }
    }

    public string FileSize
    {
        get => _fileSize;
        set
        {
            _fileSize = value;
            OnPropertyChanged();
        }
    }

    public string FileUrl
    {
        get => _fileUrl;
        set
        {
            _fileUrl = value;
            OnPropertyChanged();
        }
    }


    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}