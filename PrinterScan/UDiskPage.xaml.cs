using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CustomControlLibrary.Library;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Constant;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterScan.Dialog;
using PrinterScan.Library;
using PrinterScan.Properties;
using PrinterUtility.Util;

namespace PrinterScan;

/// <summary>
///     UDisk.xaml 的交互逻辑
/// </summary>
public partial class UDiskPage : Page
{
    //public event EventHandler GoHome;
    private readonly ILog log = LogManager.GetLogger(typeof(UDiskPage));
    private string currentDir;
    private HandyControl.Controls.Dialog dialog;
    private FileInfo fileDetail;
    private readonly List<FileInfo> fileInfoList = new();
    private string footerDir;
    private readonly MediaPlayer mediaPlayer = new();
    private bool uploadStatus;

    public UDiskPage()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        GetFooterDir();
    }

    public ObservableCollection<FileInfo> BlockItems { get; set; } = new();
    public event EventHandler GoOrderIndex;

    private void InitializeCountdownTimer()
    {
        //CountdownTimer.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        CountdownTimer.Instance.ResetTime();
    }

    private void GetFooterDir()
    {
        try
        {
            foreach (var driver in GlobalDrivers.driverList)
            {
                footerDir = driver.RootDirectory.FullName;
                log.Info("footerDir:" + footerDir);
                if (Directory.Exists(footerDir))
                {
                    EachDirectoryFiles(footerDir);
                    break;
                }
            }
            //footerDir = "C:\\workspace";
            //EachDirectoryFiles(footerDir);
        }
        catch (Exception ex)
        {
            log.Error("GetFooterDir", ex);
        }
    }

    private void Control_ButtonClicked(object sender, DiskEventArgs e)
    {
        fileDetail = null;
        foreach (FileInfo item in blocksItemsControl.ItemsSource)
            if (item.FilePath == e.filePath)
            {
                item.IsSelected = true;
                fileDetail = item;
            }
            else
            {
                item.IsSelected = false;
            }

        if (fileDetail.IsDir)
        {
            try
            {
                EachDirectoryFiles(fileDetail.FilePath);
                callBackBtn.Visibility = Visibility.Visible;
            }
            catch (UnauthorizedAccessException ex)
            {
                log.Error("EachDirectoryFiles", ex);
                Growl.Warning(LangHelper.GetLocalizedString("FileAccessError"));
            }
            catch (Exception ex)
            {
                log.Error("EachDirectoryFiles", ex);
                Growl.Warning(LangHelper.GetLocalizedString("FileInaccessible"));
            }

            fileDetail = null;
        }
    }

    private void EachDirectoryFiles(string driveLetter)
    {
        currentDir = driveLetter;
        fileInfoList.Clear();
        var directories = Directory.GetDirectories(driveLetter);
        foreach (var directory in directories)
        {
            log.Info(directory);
            var fileInfo = new FileInfo
            {
                FullName = Path.GetFileName(directory),
                IsDir = true,
                FilePath = directory,
                Ext = null,
                Icon = "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/folder.png"
            };
            AddFileInfoList(fileInfo);
        }

        var files = Directory.GetFiles(driveLetter);
        foreach (var file in files)
        {
            var fileInfo = new FileInfo
            {
                FullName = Path.GetFileName(file),
                IsDir = false,
                FilePath = file,
                Ext = Path.GetExtension(file),
                Icon = FileIconUtil.GetIcon(file)
            };
            if (!string.IsNullOrEmpty(fileInfo.Icon)) AddFileInfoList(fileInfo);
        }

        blocksItemsControl.ItemsSource = null;
        BlockItems.Clear();
        if (fileInfoList.Count > 0)
        {
            foreach (var file in fileInfoList) BlockItems.Add(file);
            blocksItemsControl.ItemsSource = BlockItems;
            foreach (var diskControl in blocksItemsControl.Items.OfType<DiskControl>())
                WeakEventManager<DiskControl, DiskEventArgs>
                    .AddHandler(diskControl, "ButtonClicked", Control_ButtonClicked);
        }
    }

    private void AddFileInfoList(FileInfo fileInfo)
    {
        if (fileInfoList.Count == 0)
        {
            fileInfoList.Add(fileInfo);
        }
        else
        {
            var existingFileInfo = fileInfoList.FirstOrDefault(file => file.FullName == fileInfo.FullName);
            if (existingFileInfo == null) fileInfoList.Add(fileInfo);
        }
    }


    private async void GoPrint(object sender, EventArgs e)
    {
        if (uploadStatus) return;
        uploadStatus = true;
        if (fileDetail == null)
        {
            Growl.Warning(LangHelper.GetLocalizedString("SelectPrintFile"));
            mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceSelectFile")));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
            uploadStatus = false;
            return;
        }

        if (!File.Exists(fileDetail.FilePath))
        {
            Growl.Warning(LangHelper.GetLocalizedString("FileNotFoundUSB"));
            mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceSelectFile")));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
            uploadStatus = false;
            return;
        }

        var loadingPopup = new LoadingPopup();
        loadingPopup.EndTime += EndPopupTime;
        //settingDialog.GoHome += Cancel_Scan;
        var loadingDialog = HandyControl.Controls.Dialog.Show(loadingPopup, Tokens.ScanToken);
        loadingPopup.ChildWindowCancel += (_, _) =>
        {
            loadingDialog.Close();
            HandyControl.Controls.Dialog.Close(Tokens.ScanToken);
        };
        loadingPopup = null;
        uploadStatus = false;
        mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceUploadFile")));
        mediaPlayer.Volume = 1f;
        mediaPlayer.Play();
        // 定义允许的文件后缀数组
        string[] allowedExtensions = { ".pdf", ".doc", ".ppt", ".docx", ".xls", ".xlsx" };
        try
        {
            FilePage filePage = null;
            GlobalFilePages.FilePages.Clear();
            if (allowedExtensions.Contains(fileDetail.Ext))
                filePage = await UploadFile(fileDetail);
            else
                filePage = await UploadImage(fileDetail);
            if (filePage != null)
            {
                GlobalFilePages.FilePages.Add(filePage);
                await Task.Delay(2000);
                loadingDialog.Close();
                GoOrderIndex?.Invoke(this, new MyEventArgs(LangHelper.GetLocalizedString("order")));
            }

            mediaPlayer.Stop();
            mediaPlayer.Close();
        }
        catch (Exception ex)
        {
            Growl.Warning(LangHelper.GetLocalizedString("FileUploadFailed"));
            log.Error("GoPrint", ex);
        }

        loadingDialog?.Close();
    }

    private void CallBackFolder(object sender, EventArgs e)
    {
        try
        {
            var parentDirectory = Path.GetDirectoryName(currentDir);
            EachDirectoryFiles(parentDirectory);
            if (parentDirectory.Contains(footerDir) && footerDir != parentDirectory)
                callBackBtn.Visibility = Visibility.Visible;
            else
                callBackBtn.Visibility = Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            log.Error("CallBackFolder", ex);
        }
    }

    private void EndPopupTime(object sender, EventArgs e)
    {
        if (dialog != null)
        {
            dialog.Close();
            dialog = null;
            Growl.Warning(LangHelper.GetLocalizedString("FileUploadTimeout"));
        }
    }

    private void CancelScan(object sender, EventArgs e)
    {
        if (dialog != null)
        {
            dialog.Close();
        }
    }

    private async Task<FilePage> UploadImage(FileInfo fileInfo)
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadImage";
        var deviceId = Settings.Default.DeviceId;
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "device_id", deviceId }
            };
            var result = await CurlClient.UploadAsync<ResultVo<FilePage>>(url, fileInfo.FilePath, postData);
            postData = null;
            if (result.code == 200)
            {
                var filePage = result.data;
                filePage.Icon = fileInfo.Icon;
                filePage.OldPath = fileInfo.FilePath;
                filePage.Ext = fileInfo.Ext;
                return filePage;
            }
        }
        catch (Exception ex)
        {
            log.Error("GetDeviceInfo", ex);
        }

        return null;
    }

    private async Task<FilePage> UploadFile(FileInfo fileInfo)
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadFile";
        var deviceId = Settings.Default.DeviceId;
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "device_id", deviceId }
            };
            var result = await CurlClient.UploadFileAsync<ResultVo<FilePage>>(url, fileInfo.FilePath, postData);
            postData = null;
            if (result.code == 200)
            {
                var filePage = result.data;
                filePage.Icon = fileInfo.Icon;
                filePage.Ext = fileInfo.Ext;
                filePage.OldPath = fileInfo.FilePath;
                return filePage;
            }
        }
        catch (Exception ex)
        {
            log.Error("GetDeviceInfo", ex);
        }

        return null;
    }

    public class MyEventArgs : EventArgs
    {
        public MyEventArgs(string order)
        {
            Order = order;
        }

        public string Order { get; set; }
    }
}

public class FileInfo : INotifyPropertyChanged
{
    private bool isSelected;
    public string Icon { get; set; }
    public string FullName { get; set; }
    public bool IsDir { get; set; }
    public string FilePath { get; set; }
    public string Ext { get; set; }

    public bool IsSelected
    {
        get => isSelected;
        set
        {
            if (isSelected != value)
            {
                isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}