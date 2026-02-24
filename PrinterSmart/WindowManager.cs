using Autofac;

namespace PrinterSmart;

internal class WindowManager
{
    //private static SecondWindow _secondWindowInstance;
    private static IndexWindow _indexWindowsInstance = App.Container?.Resolve<IndexWindow>();
    private static JobsWindow _jobsWindowsInstance = App.Container?.Resolve<JobsWindow>();
    private static QrWindow _qrWindowsInstance;

    public static void OpenSecondWindow()
    {
        var secondWindowInstance = App.Container.Resolve<SecondWindow>();
        secondWindowInstance.Activate();
        secondWindowInstance.Show();
        secondWindowInstance.ShowActivated = true;
        //if (_secondWindowInstance == null)
        //{
        //    _secondWindowInstance = new SecondWindow();
        //    _secondWindowInstance.Closed += (sender, e) => _secondWindowInstance = null;
        //    _secondWindowInstance.ShowActivated = true;
        //    _secondWindowInstance.Show();
        //}
        //else
        //{
        //    _secondWindowInstance.Show();
        //    _secondWindowInstance.Activate();
        //    _secondWindowInstance.ShowActivated = true;
        //}

        CloseJobWindow();
    }

    /// <summary>
    ///     关闭第二窗口
    /// </summary>
    public static void CloseSecondWindow()
    {
        var secondWindowInstance = App.Container.Resolve<SecondWindow>();
        secondWindowInstance.Hide();
        //if (_secondWindowInstance == null) return;
        //_secondWindowInstance.Close();
        //_secondWindowInstance = null;
    }

    public static void OpenIndexWindow()
    {
        if (_indexWindowsInstance == null)
        {
            _indexWindowsInstance = new IndexWindow();
            //IndexWindowstance.Closed += (sender, e) => IndexWindowstance = null;
            _indexWindowsInstance.Show();
        }
        else
        {
            _indexWindowsInstance.Show();
            _indexWindowsInstance.Activate();
        }

        _indexWindowsInstance.ShowQr();
        CloseQrWindow();
    }

    public static void CloseIndexWindow()
    {
        _indexWindowsInstance?.Close();
        OpenQrWindow();
    }

    public static void OpenJobWindow()
    {
        if (_jobsWindowsInstance == null)
        {
            _jobsWindowsInstance = new JobsWindow();
            //_jobsWindowsInstance.Closed += (sender, e) => _jobsWindowsInstance = null;
            _jobsWindowsInstance.Show();
        }
        else
        {
            _jobsWindowsInstance.Show();
            _jobsWindowsInstance.Activate();
        }
        var secondWindowInstance = App.Container.Resolve<SecondWindow>();
        //_secondWindowInstance.Hide();
        secondWindowInstance.Hide();
    }

    public static void CloseJobWindow()
    {
        if (_jobsWindowsInstance == null) return;
        _jobsWindowsInstance.Close();
        _jobsWindowsInstance = null;
    }

    public static void OpenQrWindow()
    {
        if (_qrWindowsInstance == null)
        {
            _qrWindowsInstance = new QrWindow
            {
                Topmost = true
            };
            _qrWindowsInstance.Show();
        }
        else
        {
            _qrWindowsInstance.Activate();
            _qrWindowsInstance.Topmost = true;
        }
        _qrWindowsInstance.Init(IndexWindow.qrCode);
    }

    public static void CloseQrWindow()
    {
        if (_qrWindowsInstance == null) return;
        _qrWindowsInstance.Close();
        _qrWindowsInstance = null;
    }
}