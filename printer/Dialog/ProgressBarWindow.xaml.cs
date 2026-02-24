using System.Windows;
using System.Windows.Input;
using Window = System.Windows.Window;


namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class ProgressBarWindow : Window
{
    public ProgressBarWindow()
    {
        InitializeComponent();
    }

    public void SetProgress(int progress)
    {
        Dispatcher.Invoke(() =>
        {
            ProgressBar.Value = progress;
            if (progress == ProgressBar.Maximum) Close();
        });
    }


    private void Minimize(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }


    private void ProgressBarWindow_OnMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed) DragMove();
    }
}