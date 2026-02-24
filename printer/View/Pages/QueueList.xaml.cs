using Printer.ViewModel;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Printer.View.Pages;

/// <summary>
///     QueueList.xaml 的交互逻辑
/// </summary>
public partial class QueueList : Page
{
    private readonly PendingPrintTaskNotificationViewModel viewModel;

    public QueueList(PendingPrintTaskNotificationViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        this.Loaded += QueueList_Loaded;
        this.viewModel = viewModel;
    }


    private void QueueList_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        this.NavigationService.Navigated -= NavigationService_Navigated;
        this.NavigationService.Navigated += NavigationService_Navigated;
    }

    private void NavigationService_Navigated(object sender, NavigationEventArgs e)
    {
        foreach (var column in MyDataGrid.Columns)
        {
            // 如果你希望恢复列的默认宽度
            column.Width = new DataGridLength(1, DataGridLengthUnitType.Star); // 或者用Pixel设置固定值
        }
        viewModel.Refresh();
    }
}