using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace Printer.View.Panel
{
    /// <summary>
    /// PrintSettingPanel.xaml 的交互逻辑
    /// </summary>
    public partial class PrintSettingPanel : UserControl
    {
        public PrintSettingPanel()
        {
            InitializeComponent();
        }
        public static readonly DependencyProperty TitleProperty =
       DependencyProperty.Register(nameof(Title), typeof(string), typeof(PrintSettingPanel), new PropertyMetadata(""));

        public static readonly DependencyProperty VisibilityProperty =
            DependencyProperty.Register(nameof(Visibility), typeof(Visibility), typeof(PrintSettingPanel), new PropertyMetadata(Visibility.Visible));

        public static readonly DependencyProperty PrintConfigProperty =
            DependencyProperty.Register(nameof(PrintConfig), typeof(object), typeof(PrintSettingPanel));

        public static readonly DependencyProperty BinSourceProperty =
            DependencyProperty.Register(nameof(BinSource), typeof(IEnumerable), typeof(PrintSettingPanel));

        public static readonly DependencyProperty PaperSourceProperty =
            DependencyProperty.Register(nameof(PaperSource), typeof(IEnumerable), typeof(PrintSettingPanel));

        public static readonly DependencyProperty MediaTypeSourceProperty =
            DependencyProperty.Register(nameof(MediaTypeSource), typeof(IEnumerable), typeof(PrintSettingPanel));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public new Visibility Visibility
        {
            get => (Visibility)GetValue(VisibilityProperty);
            set => SetValue(VisibilityProperty, value);
        }

        public object PrintConfig
        {
            get => GetValue(PrintConfigProperty);
            set => SetValue(PrintConfigProperty, value);
        }

        public IEnumerable BinSource
        {
            get => (IEnumerable)GetValue(BinSourceProperty);
            set => SetValue(BinSourceProperty, value);
        }

        public IEnumerable PaperSource
        {
            get => (IEnumerable)GetValue(PaperSourceProperty);
            set => SetValue(PaperSourceProperty, value);
        }

        public IEnumerable MediaTypeSource
        {
            get => (IEnumerable)GetValue(MediaTypeSourceProperty);
            set => SetValue(MediaTypeSourceProperty, value);
        }
    }
}
