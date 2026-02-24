using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace PrinterFeeder;

public partial class DiskControl : UserControl
{
    public DiskControl()
    {
        InitializeComponent();
    }

    public event EventHandler<DiskEventArgs> ButtonClicked;

    private void OnMouseClick(object sender, RoutedEventArgs e)
    {
        // 获取DiskItem
        var diskItem = (FileInfo)DataContext;
        // 防止事件继续传播
        e.Handled = true;
        ButtonClicked?.Invoke(this, new DiskEventArgs(diskItem.FilePath));
    }
}

public class DiskEventArgs : EventArgs
{
    public DiskEventArgs(string path)
    {
        filePath = path;
    }

    public string filePath { get; set; }
}

public class SelectedBackgroundConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var isSelected = (bool)value;
        return isSelected
            ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#e7eaff"))
            : new SolidColorBrush(Colors.White);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}