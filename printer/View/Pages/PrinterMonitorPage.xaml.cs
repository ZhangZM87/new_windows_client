using Autofac;
using log4net;
using Printer.Event;
using Printer.ViewModel;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Printer.View.Pages
{
    /// <summary>
    /// PrinterMonitorPage.xaml 的交互逻辑
    /// </summary>
    [PrinterCommon.Attributes.Components]
    public partial class PrinterMonitorPage : Page
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterMonitorPage));
        public event EventHandler<CustomEventArgs> WindowTitleHandler;
        private PrinterMonitorViewModel viewModel;
        public PrinterMonitorPage()
        {
            InitializeComponent();
            viewModel = App.Container.Resolve<PrinterMonitorViewModel>();
            DataContext = viewModel;
            viewModel.InitVersion();
        }



        private void Close_Click(object sender, RoutedEventArgs e)
        {
            WindowTitleHandler?.Invoke(this, new CustomEventArgs("PluginList"));
        }
    }
}
