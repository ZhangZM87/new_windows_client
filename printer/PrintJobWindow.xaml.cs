using System;
using System.Printing;
using System.Windows;
using System.Windows.Threading;

namespace Printer;

/// <summary>
///     PrintJobWindow.xaml 的交互逻辑
/// </summary>
public partial class PrintJobWindow : Window
{
    private readonly PrintServer printServer;
    private DispatcherTimer timer;

    public PrintJobWindow()
    {
        InitializeComponent();

        // 创建本地打印服务器
        printServer = new LocalPrintServer();
        // 清空现有的打印任务列表
        //printJobListView.Items.Clear();
        // 创建定时器以实时更新打印任务列表
        timer = new DispatcherTimer();
        //timer.Interval = TimeSpan.FromSeconds(1); // 每隔5秒刷新一次
        // timer.Tick += Timer_Tick;
        //timer.Start();
    }


    private void Button_Click(object sender, RoutedEventArgs e)
    {
        // 清空现有的打印任务列表
        printJobListView.Items.Clear();

        // 获取所有打印队列
        var printQueues = printServer.GetPrintQueues();

        // 遍历每个打印队列并获取打印任务
        foreach (var queue in printQueues)
        {
            queue.Refresh();
            var jobs = queue.GetPrintJobInfoCollection();
            foreach (var job in jobs)
            {
                if (job.IsPaused) job.Resume();
                // 创建一个打印任务对象，并添加到 ListView 中
                var printJob = new PrintJob
                {
                    Name = job.Name,
                    PrinterName = queue.Name,
                    Id = job.JobIdentifier,
                    JobStatus = job.JobStatus.ToString()
                };
                printJobListView.Items.Add(printJob);
            }
        }

        MessageBox.Show("打印继续！");
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 在窗口加载后执行的代码

        // 获取本地打印服务器
        var printServer = new LocalPrintServer();
        // 获取所有打印队列
        var printQueues = printServer.GetPrintQueues();
        // 创建一个用于显示打印任务的列表
        foreach (var queue in printQueues)
        {
            var printList = new PrintList
            {
                Name = queue.Name,
                Description = queue.Description
            };
            printListView.Items.Add(printList);
            queue.Refresh();
            var jobs = queue.GetPrintJobInfoCollection();
            foreach (var job in jobs)
            {
                if (job.IsPrinting) job.Pause();
                // 创建一个打印任务对象，并添加到 ListView 中
                var printJob = new PrintJob
                {
                    Name = job.Name,
                    PrinterName = queue.Name,
                    Id = job.JobIdentifier,
                    JobStatus = job.JobStatus.ToString()
                };
                printJobListView.Items.Add(printJob);
            }
        }
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        // 获取所有打印队列
        var printQueues = printServer.GetPrintQueues();

        // 遍历每个打印队列并获取打印任务
        foreach (var queue in printQueues)
        {
            queue.Refresh();
            var jobs = queue.GetPrintJobInfoCollection();
            foreach (var job in jobs)
            {
                var exit = IsIdExists(job.JobIdentifier);
                if (job.JobIdentifier == 0 || exit) continue;
                if (job.IsPrinting) job.Pause();
                // 创建一个打印任务对象，并添加到 ListView 中
                var printJob = new PrintJob
                {
                    Name = job.Name,
                    PrinterName = queue.Name,
                    Id = job.JobIdentifier,
                    JobStatus = job.JobStatus.ToString()
                };
                printJobListView.Items.Add(printJob);
            }
        }
    }

    private bool IsIdExists(int id)
    {
        // 遍历 ItemsControl 中的每个项
        foreach (PrintJob item in printJobListView.Items)
        {
            // 假设每个项是一个对象，并且该对象有一个 Name 属性
            // 你需要根据你的数据结构来访问相应的字段或属性
            var itemId = item.Id; // 将 YourItemType 替换为实际的项类型

            // 检查字段值是否与要检查的值相匹配
            if (itemId == id) return true; // 已存在
        }

        return false; // 名称不存在
    }
}

// 打印任务类
public class PrintJob
{
    public string Name { get; set; }
    public int Id { get; set; }
    public string PrinterName { get; set; }
    public string JobStatus { get; set; }
}

// 打印机类
public class PrintList
{
    public string Name { get; set; }
    public string Description { get; set; }
}