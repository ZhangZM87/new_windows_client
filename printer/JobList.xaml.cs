using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using HandyControl.Controls;
using log4net;
using Printer.Dialog;
using Printer.ViewModel;
using ScrollViewer = System.Windows.Controls.ScrollViewer;

namespace Printer;

/// <summary>
///     JobList.xaml 的交互逻辑
/// </summary>
public partial class JobList
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(JobList));

    private static JobList _jobList;
    private readonly JobListViewModel _viewModel = new();
    private HandyControl.Controls.Dialog _dialog;

    private JobList()
    {
        InitializeComponent();

        Task.Run(async () =>
        {
            try
            {
                await _viewModel.InitAsync();
            }
            catch (OperationCanceledException ex)
            {
                Growl.Warning("任务已被取消");
            }
        });
        DataContext = _viewModel;
    }

    public static JobList Instance => _jobList ??= new JobList();

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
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

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = button.Tag.ToString();
        var confirmDialog = new ConfirmDialog(long.Parse(id));
        confirmDialog.ChildWindowCancel += CancelHandler;
        _dialog = HandyControl.Controls.Dialog.Show(confirmDialog);
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = button.Tag.ToString();
        var cancelDialog = new CancelDialog(long.Parse(id));
        cancelDialog.ChildWindowCancel += CancelHandler;
        _dialog = HandyControl.Controls.Dialog.Show(cancelDialog);
    }

    private void PutJob_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = button.Tag.ToString();
        var putJobDialog = new PutJobDialog(long.Parse(id));
        putJobDialog.ChildWindowCancel += CancelHandler;
        _dialog = HandyControl.Controls.Dialog.Show(putJobDialog);
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = button.Tag.ToString();
        var deleteDialog = new DeleteDialog(long.Parse(id));
        deleteDialog.DeleteCompleteEvent += _viewModel.Delete;
        deleteDialog.ChildWindowCancel += CancelHandler;
        _dialog = HandyControl.Controls.Dialog.Show(deleteDialog);
    }

    private void CancelHandler(object sender, EventArgs e)
    {
        _dialog.Close();
    }

    private void SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
    {
        try
        {
            var info = PrintJobListView.SelectedCells.FirstOrDefault();
            {
                var columnIndex = info.Column.DisplayIndex; // 获取选定单元格的列索引
                if (columnIndex == 7) return;
                var str = ((TextBlock)info.Column.GetCellContent(info.Item))?.Text;
                if (str == null) return;
                Growl.Success("成功复制：" + str);
                Clipboard.SetText(str); // 将数据复制到剪贴板
            }
        }
        catch (Exception ex)
        {
            Log.Error("SelectedCellsChanged", ex);
        }
    }
}