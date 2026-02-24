using System;
using System.Windows.Controls;
using System.Windows.Input;

namespace PrinterSmart.Dialog;

/// <summary>
///     DeletePopup.xaml 的交互逻辑
/// </summary>
public partial class PayDialog : IDisposable
{
    public PayDialog()
    {
        InitializeComponent();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        var scrollViewer = (ScrollViewer)sender;
        var offset = scrollViewer.VerticalOffset - e.Delta;
        // 防止滚动位置超出边界
        if (offset < 0)
            offset = 0;
        else if (offset > scrollViewer.ScrollableHeight) offset = scrollViewer.ScrollableHeight;
        scrollViewer.ScrollToVerticalOffset(offset);
        e.Handled = true;
    }
}