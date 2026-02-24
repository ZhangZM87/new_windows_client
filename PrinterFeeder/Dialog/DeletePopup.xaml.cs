using System;
using System.Windows;

namespace PrinterFeeder.Dialog;

/// <summary>
///     DeletePopup.xaml 的交互逻辑
/// </summary>
public partial class DeletePopup : IDisposable
{
    private readonly string filepath;

    public DeletePopup(string filepath)
    {
        InitializeComponent();
        this.filepath = filepath;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler CloseClick;
    public event EventHandler<DelEventArgs> ConfirmClick;

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        var args = new DelEventArgs
        {
            Val = filepath
        };
        ConfirmClick?.Invoke(this, args);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        CloseClick?.Invoke(this, EventArgs.Empty);
    }

    ~DeletePopup()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose();
    }
}

// 自定义事件参数类
public class DelEventArgs : EventArgs
{
    public string Val { get; set; }
}