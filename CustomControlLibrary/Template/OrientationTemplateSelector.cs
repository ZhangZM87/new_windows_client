using System.Windows;
using System.Windows.Controls;

namespace CustomControlLibrary.Template;

public class OrientationTemplateSelector : DataTemplateSelector
{
    public DataTemplate PortraitTemplate { get; set; }
    public DataTemplate LandscapeTemplate { get; set; }

    public override DataTemplate SelectTemplate(object item, DependencyObject container)
    {
        Window window = Application.Current.MainWindow;
        return window != null && window.ActualWidth > window.ActualHeight ? LandscapeTemplate : PortraitTemplate;
    }
}