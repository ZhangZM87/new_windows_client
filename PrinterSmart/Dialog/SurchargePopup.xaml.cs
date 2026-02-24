using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using PrinterSmart.Library;

namespace PrinterSmart.Dialog;

/// <summary>
///     DeletePopup.xaml 的交互逻辑
/// </summary>
public partial class SurchargePopup : IDisposable
{
    public SurchargePopup()
    {
        InitializeComponent();
        orderNumber.Text = "请输入金额";
        orderNumber.Foreground = Brushes.Gray;
        Init();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler ConfirmDialog;

    private void Init()
    {
        if (string.IsNullOrEmpty(GlobalSurcharge.type)) return;
        var title = GlobalSurcharge.type;
        var selectButtonStyle = FindResource("SelectButtonStyle") as Style;
        var unSelectButtonStyle = FindResource("UnSelectButtonStyle") as Style;
        type1.Style = title == "胶装" ? selectButtonStyle : unSelectButtonStyle;
        type2.Style = title == "排版" ? selectButtonStyle : unSelectButtonStyle;
        type3.Style = title == "复印" ? selectButtonStyle : unSelectButtonStyle;
        type4.Style = title == "扫描" ? selectButtonStyle : unSelectButtonStyle;
        type5.Style = title == "其他" ? selectButtonStyle : unSelectButtonStyle;
        type0.Style = title == "无" ? selectButtonStyle : unSelectButtonStyle;
        orderNumber.Text = "" + GlobalSurcharge.price;
        orderNumber.Foreground = Brushes.Black;

        switch (title)
        {
            case "无":
                orderNumber.IsReadOnly = true;
                orderNumber.Text = "0";
                break;
            default:
                orderNumber.IsReadOnly = false;
                break;
        }
    }

    public void Confirm_Click(object sender, RoutedEventArgs e)
    {
        var amount = 0.00;
        if (!string.IsNullOrEmpty(orderNumber.Text) && IsNumberOrDot(orderNumber.Text))
            amount = double.Parse(orderNumber.Text);
        GlobalSurcharge.price = GlobalSurcharge.type == "无" ? 0 : amount;
        ConfirmDialog?.Invoke(this, EventArgs.Empty);
    }

    public void SelectType_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var title = button.Tag.ToString();
        var selectButtonStyle = FindResource("SelectButtonStyle") as Style;
        var unSelectButtonStyle = FindResource("UnSelectButtonStyle") as Style;
        type1.Style = title == "胶装" ? selectButtonStyle : unSelectButtonStyle;
        type2.Style = title == "排版" ? selectButtonStyle : unSelectButtonStyle;
        type3.Style = title == "复印" ? selectButtonStyle : unSelectButtonStyle;
        type4.Style = title == "扫描" ? selectButtonStyle : unSelectButtonStyle;
        type5.Style = title == "其他" ? selectButtonStyle : unSelectButtonStyle;
        type0.Style = title == "无" ? selectButtonStyle : unSelectButtonStyle;
        GlobalSurcharge.type = title;

        switch (title)
        {
            case "无":
                orderNumber.IsReadOnly = true;
                orderNumber.Text = "0";
                break;
            default:
                orderNumber.IsReadOnly = false;
                break;
        }
    }

    private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        var textBox = sender as TextBox;
        if (textBox is { Text: "请输入金额" })
        {
            textBox.Text = "";
            textBox.Foreground = Brushes.Black;
        }
        else if (!string.IsNullOrEmpty(e.Text) && !IsTextAllowed(e.Text))
        {
            e.Handled = true;
        }
        else if (textBox != null && (!IsNumberOrDot(e.Text) || (e.Text == "." && textBox.Text.Contains("."))))
        {
            e.Handled = true;
        }
    }

    private bool IsNumberOrDot(string text)
    {
        return text.All(c => char.IsDigit(c) || c == '.');
    }

    private bool IsTextAllowed(string text)
    {
        var regex = new Regex(@"^[0-9]*(?:\.[0-9]*)?$");
        return regex.IsMatch(text);
    }

    private void TextBox_GotFocus(object sender, RoutedEventArgs e)
    {
        var textBox = sender as TextBox;
        if (textBox is not { Text: "请输入金额" }) return;
        textBox.Text = "";
        textBox.Foreground = Brushes.Black;
    }

    private void TextBox_LostFocus(object sender, RoutedEventArgs e)
    {
        var textBox = sender as TextBox;
        if (textBox != null && !string.IsNullOrEmpty(textBox.Text)) return;
        if (textBox == null) return;
        textBox.Text = "请输入金额";
        textBox.Foreground = Brushes.Gray;
    }
}