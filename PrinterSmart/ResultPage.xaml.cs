using System;
using System.Windows.Controls;
using System.Windows.Threading;
using HandyControl.Controls;
using log4net;
using PrinterSmart.Models;
using PrinterUtility.Db;
using PrinterUtility.Print;

namespace PrinterSmart;

/// <summary>
///     PrintList.xaml 的交互逻辑
/// </summary>
public partial class ResultPage : Page
{
    private static readonly ILog log = LogManager.GetLogger(typeof(ResultPage));
    private int countdownSeconds = 8;
    private DispatcherTimer timer;

    public ResultPage()
    {
        InitializeComponent();
        GetJobStatus();
        timer = new DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += Timer_Tick;
        timer.Start();
    }

    private void GetJobStatus()
    {
        var job = WinJobs.GetLastWinJobs();
        printerName.Text = job.pPrinterName;
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        var errs = MySqLite.GetLatestError("PrinterSmart");
        if (errs != null)
        {
            errs.ChineseDescription = PrinterErrorRepository.GetPrinterErrorByCode(errs.AlertCode).ChineseDescription;
            MessageBox.Error(errs.ChineseDescription, "打印机报错"); //Growl.Error(errs.ChineseDescription);
            MySqLite.DeleteErrorQueue(errs);
        }

        countdownSeconds--;
        if (countdownSeconds < 0)
        {
            timer.Stop();
            timer = null;
            var jobs = WinJobs.GetAllWinJobs();
            foreach (var job in jobs) WinJobs.UpdateTypeWinJob(job.JobId, job.Submitted);
            WindowManager.CloseSecondWindow();
        }
    }
}