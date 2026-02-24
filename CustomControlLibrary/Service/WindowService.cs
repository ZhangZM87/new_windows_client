using System.Windows;

namespace CustomControlLibrary.Service;

public static class WindowService
{
    /// <summary>
    ///     关闭当前窗口
    /// </summary>
    public static void CloseCurrentWindow()
    {
        var window = Application.Current.MainWindow;
        if (window is not null) window.Close();
    }
}