using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HandyControl.Controls;
using HandyControl.Data;
using log4net;
using Printer.Library;
using Printer.ViewModel;

namespace Printer.View.Pages
{
    /// <summary>
    /// ExceptionRecordPage.xaml 的交互逻辑
    /// </summary>
    public partial class ExceptionRecordPage : Page
    {
        private readonly ExceptionRecordPageViewModel _viewModel;
        private readonly ILog _log = LogManager.GetLogger(typeof(ExceptionRecordPage));

        public ExceptionRecordPage(ExceptionRecordPageViewModel viewModel)
        {
            _viewModel = viewModel;
            this.DataContext = viewModel;
            InitializeComponent();
        }

        private void GotoPage(object sender, RoutedEventArgs e)
        {
            _viewModel.PageNumber = (int)GotoPageIndex.Value;
        }

        private void SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            try
            {
                // 获取选中的第一个单元格信息
                var info = Records.SelectedCells.FirstOrDefault();
                if (info.Column == null || info.Item == null)
                {
                    return;
                }

                // 获取单元格内容并尝试强制转换为 TextBlock
                var cellContent = info.Column.GetCellContent(info.Item) as TextBlock;
                var str = cellContent?.Text;

                if (string.IsNullOrEmpty(str)) return;
                // 显示成功消息并将文本复制到剪贴板
                Growl.Success($"{LangHelper.GetLocalizedString("CopyComplete")}：" + str);
                Clipboard.SetText(str);
            }
            catch (Exception ex)
            {
                _log.Error("SelectedCellsChanged error", ex);
             
            }
        }

        private void PaginationControl_OnPageUpdated(object sender, FunctionEventArgs<int> e)
        {
            _viewModel.PageNumber = e.Info;
            _viewModel.SearchCommand?.Execute(e.Info);
        }
    }
}
