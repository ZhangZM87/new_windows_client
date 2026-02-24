using Autofac;
using CommunityToolkit.Mvvm.Input;
using CustomControlLibrary.ViewModel;
using Printer.Service;
using PrinterCommon.Attributes;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;

namespace Printer.ViewModel;
// 不能使用单例
[Components]
public class IndexViewModel : ViewModelBase
{
    private readonly RemoteService _remoteSrevice =
App.Container.Resolve<RemoteService>();

    public List<IndexSideMenuViewModel> SideMenus { get; set; } = new()
    {
        //new IndexSideMenuViewModel(){Key = "Queue",Title = "SidebarQueue",IconImage = "pack://application:,,,/resource/TQueue.png"},
        //new IndexSideMenuViewModel(){Key = "PrinterList",Title ="SidebarDevice",IconImage = "pack://application:,,,/resource/Tdevice.png"},
        //new IndexSideMenuViewModel(){Key = "OrderList",Title = "SidebarOrder",IconImage = "pack://application:,,,/resource/Torder.png"},
        //new IndexSideMenuViewModel(){Key = "PluginList",Title = "SidebarPlugin",IconImage = "pack://application:,,,/resource/TPlugin.png"},
        //new IndexSideMenuViewModel(){Key = "SettingList",Title = "SidebarSetting",IconImage = "pack://application:,,,/resource/TSetting2.png"},
        new IndexSideMenuViewModel(){Key = "Queue",Title = "SidebarQueue",IconImage =(Geometry)System.Windows.Application.Current.MainWindow!.FindResource("Printer")},
        new IndexSideMenuViewModel(){Key = "PrinterList",Title ="SidebarDevice",IconImage = (Geometry)System.Windows.Application.Current.MainWindow!.FindResource("Devices")},
        new IndexSideMenuViewModel(){Key = "OrderList",Title = "SidebarOrder",IconImage = (Geometry)System.Windows.Application.Current.MainWindow!.FindResource("QueueFinal")},
        new IndexSideMenuViewModel(){Key = "PluginList",Title = "SidebarPlugin",IconImage = (Geometry)System.Windows.Application.Current.MainWindow!.FindResource("Plugin")},
        new IndexSideMenuViewModel(){Key = "SettingList",Title = "SidebarSetting",IconImage = (Geometry)System.Windows.Application.Current.MainWindow!.FindResource("Settings")},
    };

    private string _selectValue;
    public string SelectValue
    {
        get => _selectValue;
        set => SetProperty(ref _selectValue, value, nameof(SelectValue));
    }

    public IndexViewModel()
    {
        InitializeServiceCommand = new AsyncRelayCommand(InitializeService);
        //networkMonitor = new NetworkMonitor();
        //networkMonitor.OnNetworkStatusChanged += NetworkMonitor_OnNetworkStatusChanged;
        //networkMonitor.Start();
    }

    public ICommand InitializeServiceCommand { get; }

    private async Task InitializeService()
    {
        await _remoteSrevice.InitializeService();
    }


    public void InitIndex()
    {

        var page = Properties.Settings.Default.IsActivePage;
        //if (page == "Main")
        //{
        //    Properties.Settings.Default.IsActivePage = "QueueList";
        //    Properties.Settings.Default.Save();
        //}

        var first = SideMenus.FirstOrDefault(x => x.Key == page);
        SelectValue = first != null ? first.Key : SideMenus.First().Key;
    }

    public void ShowNewVersion(bool newVersion)
    {
        var last = SideMenus.Last();
        last.ShowBadge = newVersion;
    }

}