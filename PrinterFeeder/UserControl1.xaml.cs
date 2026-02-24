using System.Windows;
using System.Windows.Controls;

namespace PrinterFeeder;

/// <summary>
///     UserControl1.xaml 的交互逻辑
/// </summary>
public partial class UserControl1 : UserControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register("Title", typeof(string), typeof(UserControl1), new PropertyMetadata(""));

    public static readonly DependencyProperty DownTimeProperty =
        DependencyProperty.Register("ShowDownTime", typeof(bool), typeof(UserControl1), new PropertyMetadata(true));


    public UserControl1()
    {
        InitializeComponent();
        DataContext = this;
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    // 提供属性的包装器
    public bool ShowDownTime
    {
        get => (bool)GetValue(DownTimeProperty);
        set => SetValue(DownTimeProperty, value);
    }
}