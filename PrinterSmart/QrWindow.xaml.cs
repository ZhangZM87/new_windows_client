using log4net;
using System;
using System.Windows;
using System.Windows.Input;
using Window = System.Windows.Window;

namespace PrinterSmart;

/// <summary>
///     QrWindow.xaml 的交互逻辑
/// </summary>
public partial class QrWindow : Window
{

    private static readonly ILog Log = LogManager.GetLogger(typeof(QrWindow));

    private string _qrCode;
    public QrWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
        Deactivated += MainWindow_Deactivated;
    }

    private void MainWindow_Deactivated(object sender, EventArgs e)
    {
        Topmost = true;
    }

    public async void Init(string qrCode)
    {
        _qrCode = qrCode;
        Log.Info($"二维码路径 :{_qrCode}");
        LoadingImage.ImagePath = _qrCode;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // 获取屏幕的工作区大小（不包括任务栏）
        var screenWidth = SystemParameters.WorkArea.Width;
        var screenHeight = SystemParameters.WorkArea.Height;
        // 获取任务栏高度
        var taskbarHeight = SystemParameters.PrimaryScreenHeight - SystemParameters.WorkArea.Height;
        // 设置窗口大小和位置
        double windowWidth = 210; // 窗口宽度
        double windowHeight = 260; // 窗口高度
        var windowLeft = screenWidth - windowWidth - 10; // 窗口左边距离屏幕左侧的距离
        var windowTop = screenHeight - windowHeight - 10; // 窗口上边距离屏幕顶部的距离
        // 设置窗口位置和大小
        Left = windowLeft;
        Top = windowTop;
        Width = windowWidth;
        Height = windowHeight;
        // 设置窗口始终显示在最上层
        Topmost = true;
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        WindowManager.OpenIndexWindow();
    }
}