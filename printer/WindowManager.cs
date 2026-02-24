using Autofac;
using System.Windows;

namespace Printer;

internal class WindowManager
{
    private static Index _indexWindowsInstance;

    public static void OpenIndexWindow()
    {
        if (_indexWindowsInstance == null)
        {
            _indexWindowsInstance = new Index
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                notifyIcon =
                {
                    Visibility = Visibility.Visible
                }
            };
        }
        else
        {
            _indexWindowsInstance.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            _indexWindowsInstance.notifyIcon.Visibility = Visibility.Visible;
            _indexWindowsInstance.Activate();
        }

        _indexWindowsInstance.Show();
    }

    public static void CloseIndexWindow()
    {
        _indexWindowsInstance?.Close();
        _indexWindowsInstance = null;
    }
}