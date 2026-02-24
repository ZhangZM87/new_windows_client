using System;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using log4net;
using ThreadState = System.Threading.ThreadState;


namespace PrinterUtility.NetWork;

public class NetworkMonitor
{

    private static readonly ILog Log = LogManager.GetLogger(typeof(NetworkMonitor));
    // 控制线程暂停和继续
    private readonly AutoResetEvent _autoResetEvent = new(false);

    // 刷新线程
    private readonly Thread _refreshThread;

    public NetworkMonitor()
    {
        NetworkStatus = GetNetworkStatus();
        _refreshThread = new Thread(KeepMonitoringNetwork);
    }

    // 网络状态标志位
    public bool NetworkStatus { get; private set; }

    // 网络状态变化的事件
    public event Action<bool> OnNetworkStatusChanged;

    /// <summary>
    ///     开始监控网络状态
    /// </summary>
    public void Start()
    {
        if (_refreshThread.ThreadState != ThreadState.Unstarted) return;
        _refreshThread.Start();
        _autoResetEvent.Set();
    }

    /// <summary>
    ///     停止监控网络状态
    /// </summary>
    public void Stop()
    {
        if (!_refreshThread.IsAlive) return;
        _autoResetEvent.WaitOne();
        _refreshThread.Abort();
    }

    /// <summary>
    ///     持续监控网络状态
    /// </summary>
    private async void KeepMonitoringNetwork()
    {
        try
        {
            while (true)
            {
                var currentStatus = GetNetworkStatus();
                OnNetworkStatusChanged?.Invoke(currentStatus);
                await Task.Delay(3000);
            }
        }
        catch (ThreadAbortException)
        {
            Debug.WriteLine("网络检测线程已终止");
        }
    }

    /// <summary>
    ///     获取当前网络状态
    /// </summary>
    /// <returns>返回 "1" 表示网络已连接，返回 "0" 表示网络已断开</returns>
    private bool GetNetworkStatus()
    {
        using var ping = new Ping();
        try
        {
            var reply = ping.Send("180.76.76.76", 3000); // Google DNS 地址 8.8.8.8
            return reply is { Status: IPStatus.Success };
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            Log.Error($"获取网络状态失败{ex.Message}");
            return false;
        }
    }
}