using Autofac;
using HandyControl.Controls;
using NamedPipe;
using NamedPipe.Messages;
using Printer.Library;
using Printer.Service;
using PrinterCommon.Attributes;
using PrinterCommon.Constant;
using PrinterCommon.Models.DbModel;
namespace Printer.ViewModel;

[Components(ServiceLifetime.Scoped)]
internal class MainViewModel : IMessageHandler<MqttServiceStatusMessage>
{
    private bool _isAvailable;
    private readonly ExceptionRecordService _exceptionRecord =
        App.Container.Resolve<ExceptionRecordService>();
    public async void Handle(MqttServiceStatusMessage message)
    {
        if (message.IsConnected == _isAvailable)
            return;
        _isAvailable = message.IsConnected;
        string status;
        if (message.IsConnected)
        {
            status = LangHelper.GetLocalizedString("ConnectedToNetwork");
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                Growl.Clear(Tokens.NetworkToken);
                Growl.Info(status, Tokens.NetworkToken);
            });
        }
        else
        {
            status = LangHelper.GetLocalizedString("NetworkDisconnected");
            Growl.Error(status, Tokens.NetworkToken);
        }
        await _exceptionRecord.Create(new ExceptionRecord() { Description = status });
    }
}