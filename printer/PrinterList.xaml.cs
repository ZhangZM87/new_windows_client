using HandyControl.Controls;
using log4net;
using Printer.Dialog;
using Printer.Library;
using Printer.Models.Vo;
using Printer.ViewModel;
using PrinterCommon.Models.Vo;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;


namespace Printer;

/// <summary>
///     PrinterList.xaml 的交互逻辑
/// </summary>
public partial class PrinterList
    : Page
//,
// IMessageHandler<CloudPrinterAddMessage>,
// IMessageHandler<CloudPrinterRemoveMessage>,
//IMessageHandler<CloudPrinterChangeMessage>
{
    private readonly ILog _log = LogManager.GetLogger(typeof(PrinterList));
    private HandyControl.Controls.Dialog _dialog;

    private readonly PrinterListViewModel _viewModel;


    public PrinterList(PrinterListViewModel viewModel)
    {
        InitializeComponent();
        this.Loaded += PrinterList_Loaded;
        this.DataContext = viewModel;
        this._viewModel = viewModel;
    }

    private void PrinterList_Loaded(object sender, RoutedEventArgs e)
    {
        this.NavigationService.Navigated -= NavigationService_Navigated;
        this.NavigationService.Navigated += NavigationService_Navigated;
    }

    private void NavigationService_Navigated(object sender, NavigationEventArgs e)
    {
        DeviceListView.Columns[0].Width = new DataGridLength(10, DataGridLengthUnitType.Star);
        DeviceListView.Columns[1].Width = new DataGridLength(6, DataGridLengthUnitType.Star);
        DeviceListView.Columns[2].Width = new DataGridLength(10, DataGridLengthUnitType.Star);
        DeviceListView.Columns[3].Width = new DataGridLength(10, DataGridLengthUnitType.Star);
        DeviceListView.Columns[4].Width = new DataGridLength(6, DataGridLengthUnitType.Star);
        DeviceListView.Columns[5].Width = new DataGridLength(10, DataGridLengthUnitType.Star);
        DeviceListView.Columns[6].Width = new DataGridLength(20, DataGridLengthUnitType.Star);
    }


    private async void Qr_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        button.IsEnabled = false;
        try
        {
            var url = "/api/cloud/win/getQrcode";
            var postData = new { device_id = button.Tag };
            //LoadingDialog loadingDialog = new LoadingDialog();
            //HandyControl.Controls.Dialog loadDialog = HandyControl.Controls.Dialog.Show(loadingDialog);
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<QrDto>>(url, postData);
                if (result?.code == 200)
                    try
                    {
                        var qrDto = result.data;
                        //loadDialog.Close();
                        var qrDialog = new QrDialog(qrDto.Url);

                        qrDialog.ChildWindowCancel += CancelHandler;
                        _dialog = HandyControl.Controls.Dialog.Show(qrDialog);
                    }
                    catch (Exception ex)
                    {
                        _log.Error("Qr_Click" + ex.Message);
                    }
                else
                    Growl.Warning(result?.message ?? LangHelper.GetLocalizedString("QRCodeFetchFailed_NetworkError"));
            }
            catch (Exception ex)
            {
                _log.Error("Qr_Click" + ex.Message);
                Growl.Warning(LangHelper.GetLocalizedString("QRCodeFetchFailed"));
            }
        }
        finally
        {
            button.IsEnabled = true;
        }
    }

    private async void CancelHandler(object sender, EventArgs e)
    {
        if (_dialog != null)
        {
            _dialog.Close();
            _dialog = null;
        }

        await DelayedExecutionAsync();
    }

    private async Task DelayedExecutionAsync()
    {
        // 延迟执行5秒
        await Task.Delay(3000);
        await _viewModel.RefreshDevice();
    }

    //测试打印机
    private void Test_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = (long)button.Tag;

        if (
            DeviceListView
                .Items.Cast<DeviceVo>()
                .Any(device =>
                    device.Id == id
                    && device.DeviceConfig.PrinterBinSetting == null
                    && device.DeviceConfig.PrinterVirtual == null
                )
        )
        {
            var warnDialog = new WarnDialog(id);
            warnDialog.ChildWindowCancel += CancelHandler;
            _dialog = HandyControl.Controls.Dialog.Show(warnDialog);
            return;
        }

        var testDialog = new TestDialog(id);
        var dialog = HandyControl.Controls.Dialog.Show(testDialog);
        testDialog.ChildWindowCancel += async (_, _) =>
        {
            dialog?.Close();
            await DelayedExecutionAsync();
        };
    }


    private void Setting_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = (long)button.Tag;
        var printerDialog = new PrinterSettingDialog(id);
        printerDialog.ChildWindowCancel += CancelHandler;
        _dialog = HandyControl.Controls.Dialog.Show(printerDialog);
    }

    private void SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
    {
        try
        {
            if (DeviceListView.SelectedCells.Count <= 0)
                return;
            var info = DeviceListView.SelectedCells.FirstOrDefault();
            {
                var columnIndex = info.Column.DisplayIndex; // 获取选定单元格的列索引
                if (columnIndex > 5)
                    return;

                var str = ((TextBlock)info.Column.GetCellContent(info.Item))?.Text;
                if (str == null)
                    return;
                // 将数据复制到剪贴板
                Growl.Success(LangHelper.GetLocalizedString("CopyComplete") + ": " + str);
                Clipboard.SetText(str);
            }
        }
        catch (Exception ex)
        {
            _log.Error($"SelectedCellsChanged{ex}");
        }
    }

    internal void RefreshDevice()
    {
        _ = _viewModel.RefreshDevice();
    }


}

public class QrDto
{
    public string Url { get; set; }
    public string Path { get; set; }
    public string Qrcode { get; set; }
}
