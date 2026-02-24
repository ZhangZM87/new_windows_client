using System.Windows;
using System.Windows.Controls;

namespace CustomControlLibrary.Attach;

public class WebBrowserAttach
{
    public static readonly DependencyProperty HtmlProperty = DependencyProperty.RegisterAttached(
    "Html",
    typeof(string),
    typeof(WebBrowserAttach),
    new FrameworkPropertyMetadata(OnHtmlChanged));

    public static string GetHtml(DependencyObject obj)
    {
        return (string)obj.GetValue(HtmlProperty);
    }

    public static void SetHtml(DependencyObject obj, string value)
    {
        obj.SetValue(HtmlProperty, value);
    }

    private static void OnHtmlChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is WebBrowser browser)
        {
            browser.NavigateToString(e.NewValue as string ?? "");
        }
    }
}
