using Autofac;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Message;
using CustomControlLibrary.Model.Vo;
using CustomControlLibrary.View.Dialogs;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using PrinterFeeder.Service;
using PrinterUtility.Cache;
using PrinterUtility.Http;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;


namespace PrinterFeeder.ViewModel;

public class CampusPassViewModel : ViewModelBase
{
    private readonly IMessenger _messenger;

    private static readonly ILog Log = LogManager.GetLogger(typeof(CampusPassViewModel));
    public event EventHandler<CoverEntryViewModel> GoPrintEvent;
    private const int BatchSize = 10;  // 每次加载20条数据
    private int _currentIndex = 0; // 当前索引
    public ObservableCollection<CampusPassVo> DataList { get; set; } = new();
    private CancellationTokenSource _cancellationTokenSource;
    private readonly DownloaderManager _loader = new DownloaderManager();
    private string _downloadDir;
    private CampusPassVo _data;
    private CoverEntryViewModel _selectedItem;
    public CoverEntryViewModel SelectedItem { get => _selectedItem; set => SetProperty(ref _selectedItem, value, nameof(SelectedItem)); }


    private ObservableCollection<CoverEntryViewModel> _selectedItems = new();

    public ObservableCollection<CoverEntryViewModel> SelectedItems { get => _selectedItems; set => SetProperty(ref _selectedItems, value, nameof(SelectedItems)); }

    public ICommand GoPrintCommand { get; }

    private readonly CampusPassService _campusPassService = App.Container.Resolve<CampusPassService>();
    public CampusPassViewModel(IMessenger messenger)
    {
        _messenger = messenger;
        GoPrintCommand = new AsyncRelayCommand(GoPrint);
        _loader.DownLoadCompleteEvent += Loader_DownLoadCompleteEvent;
    }

    private void Loader_DownLoadCompleteEvent(string fileUrl, string filePath)
    {
        var downloads = _selectedItems.Where(x => x.CoverPath == fileUrl).ToList();
        Application.Current.Dispatcher.BeginInvoke(() =>
        {
            foreach (var download in downloads)
            {
                // 假设我们加载了一张图片
                Uri imageUri = new Uri(filePath, UriKind.Absolute);
                var bitmap = NetworkImageCache.GetImage(fileUrl, filePath);
                download.BitmapSource = bitmap;
            }
        });
    }

    private async Task GoPrint()
    {
        if (_selectedItem is null)
        {
            Growl.Warning("请选择一份文档");
            return;
        }
        _cancellationTokenSource = new CancellationTokenSource();
        var token = _cancellationTokenSource.Token;
        var loadingPopup = new LoadingPopup();

        var dialog = HandyControl.Controls.Dialog.Show(loadingPopup);
        loadingPopup.ChildWindowCancel += (_, _) =>
        {
            dialog.Close();
            _cancellationTokenSource?.Cancel();
        };

        try
        {
            if (await _campusPassService.InitPrint(_selectedItem))
            {
                token.ThrowIfCancellationRequested();
                _messenger.Send(new MyEventArgs("订单"));
            }
            else
            {
                Growl.Warning("上传文件失败,请重新上传");
            }
        }
        catch (OperationCanceledException)
        {

        }
        catch (Exception ex)
        {
            Growl.Error($"请求打印失败 下载文件地址 {_selectedItem.FileUrl} err {ex.Message} ");
            Log.Error("Campus_GoPrintEvent", ex);
        }
        finally
        {
            dialog?.Close();
        }



    }



    internal void AddItem(CampusPassVo vo)
    {
        if (DataList.Count == 0)
        {
            vo.IsSelected = true;
        }
        DataList.Add(vo);
    }


    internal void ChangeSelectItems(CampusPassVo selectedNode)
    {
        _currentIndex = 0;
        Application.Current.Dispatcher.BeginInvoke(() =>
        {
            SelectedItems.Clear();
        });

        Task.Run(async () =>
        {
            this._data = selectedNode;
            await LoadData();
        });


    }
    /// <summary>
    /// 递归获取所有子集的 Items
    /// </summary>
    /// <returns>合并后的所有 Items</returns>
    internal List<CoverEntryViewModel> GetAllItems(CampusPassVo selectedNode, ref int batchSize)
    {

        if (selectedNode == null)
        {
            return [];
        }

        // 获取当前节点的项目，按照分页返回
        var items = selectedNode.Items.Skip(_currentIndex).Take(batchSize).ToList();

        // 添加当前节点的项目
        var allItems = items.ToList();
        batchSize -= items.Count;
        if (batchSize <= 0)
        {
            return allItems;
        }

        // 遍历子节点并递归获取子节点的项目
        var dataList = selectedNode.DataList;
        foreach (var child in dataList)
        {
            // 递归调用以加载子节点项目，同时传递 currentIndex
            var childItems = GetAllItems(child, ref batchSize);
            allItems.AddRange(childItems);
        }

        return allItems;
    }

    internal void InitData(List<CampusPassVo> data)
    {
        Application.Current.Dispatcher.BeginInvoke(() =>
        {
            foreach (var item in data)
            {
                AddItem(item);
            }
        });
    }


    internal async Task LoadData()
    {

        var batchSize = BatchSize;
        var items = GetAllItems(_data, ref batchSize);
        var fileUrls = new List<string>();
        var loadedItems = new List<CoverEntryViewModel>();  // 假设 Item 是你的数据类型

        // 只遍历一次 items，分类存储 fileUrls 和 loadedItems
        foreach (var item in items)
        {
            if (!NetworkImageCache.HasImage(item.CoverPath))
            {
                fileUrls.Add(item.CoverPath);
            }
            else
            {
                loadedItems.Add(item);
            }
        }

        if (string.IsNullOrEmpty(_downloadDir))
        {
            _downloadDir = Library.DrawingImage.GetFileDir();
        }

        await _loader.BatchDownloadFileAsync(fileUrls, _downloadDir);


        await Application.Current.Dispatcher.BeginInvoke(() =>
        {
            foreach (var item in items.Where(item => SelectedItems.All(x => x.Id != item.Id)))
            {
                this.SelectedItems.Add(item);
            }

            foreach (var item in loadedItems)
            {
                item.BitmapSource = NetworkImageCache.GetImage(item.CoverPath);
            }
        });


        // 更新当前索引
        _currentIndex += BatchSize;


    }

}