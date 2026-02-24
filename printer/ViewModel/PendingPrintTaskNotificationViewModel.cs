using CommunityToolkit.Mvvm.Input;
using CustomControlLibrary.ViewModel;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Printer.Config;
using Printer.Library;
using Printer.Models.Vo;
using Printer.Properties;
using Printer.Service;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using TaskStatus = PrinterCommon.Models.DbModel.TaskStatus;
namespace Printer.ViewModel;

public class PendingPrintTaskNotificationViewModel
    : ViewModelBase, IMessageHandler<PendingPrintTask>
{
    private readonly PrinterJobService _service;
    private readonly PrinterQueueService _queueService;

    private static readonly ILog Log = LogManager.GetLogger(typeof(PendingPrintTaskNotificationViewModel));

    private readonly PipeClient _pipeClient = PipeClientConfig.Client;

    public BindingList<PendingPrintTaskVo> PrintTasks { get; } = new();


    public ICommand RetryCommand { get; }
    public ICommand DeleteCommand { get; }
    public PendingPrintTaskNotificationViewModel(PrinterJobService service, PrinterQueueService queueService)
    {
        _service = service;
        _queueService = queueService;
        RetryCommand = new AsyncRelayCommand<PendingPrintTaskVo>(Retry);
        DeleteCommand = new AsyncRelayCommand<PendingPrintTaskVo>(Delete);
        _ = InitList();
        PrintTasks.ListChanged += PrintTasks_ListChanged;
    }

    private void ItemChanged()
    {
        var groupBy = PrintTasks.Where(x => x.CreateTime.Date.Equals(DateTime.Now.Date))
            .OrderBy(x => x.CreateTime)
            .GroupBy(x => x.DeviceName)
            .Select(x => x.First());
        foreach (var pendingPrintTaskVase in groupBy)
        {
            pendingPrintTaskVase.Executing = true;
        }
    }

    private async void PrintTasks_ListChanged(object sender, ListChangedEventArgs e)
    {

        switch (e.ListChangedType)
        {
            case ListChangedType.Reset:
                break;
            case ListChangedType.ItemAdded:
            case ListChangedType.ItemDeleted:
                {
                    ItemChanged();
                }
                break;
            case ListChangedType.ItemMoved:
                break;
            case ListChangedType.ItemChanged:
                {
                    // 获取已更改项的索引
                    var index = e.NewIndex;

                    // 获取绑定列表（BindingList）的源对象

                    if (sender is BindingList<PendingPrintTaskVo> list && index >= 0 && index < list.Count)
                    {
                        var changedItem = list[index];

                        if (changedItem.IsVisibility)
                        {
                            ItemChanged();
                        }
                    }
                }
                break;
            case ListChangedType.PropertyDescriptorAdded:
                break;
            case ListChangedType.PropertyDescriptorDeleted:
                break;
            case ListChangedType.PropertyDescriptorChanged:
                break;
            default:
                break;
        }
    }






    public async Task InitList()
    {
        try
        {
            var list = await _service.GerCurrentDayAbnormalTask();
            foreach (var item in list)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    item.IsVisibility = true;
                    item.TaskStatus = TaskStatus.Failure;
                    //PrintTasks.Add(item);
                    PrintTasks.Insert(0, item);
                });

                ParseTaskStatus(item);

            }
        }
        catch (Exception ex)
        {
            Log.Error($"初始化打印队列任务异常{ex}");
        }

    }

    public void Handle(PendingPrintTask message)
    {
        NewTask(message);
    }


    private async Task Delete(PendingPrintTaskVo arg)
    {
        arg.TaskStatus = TaskStatus.Deleted;
        arg.Information = LangHelper.GetLocalizedString(nameof(Lang.TaskStatus_Deleted));
        await _service.DeleteTask(arg.Id);
        await _service.JobNodeAppend(arg);
        PrintTasks.Remove(arg);
    }

    public async Task Retry(PendingPrintTaskVo taskVo)
    {

        _pipeClient.SendMessage(PipeNames.Printer, new PrintJobRetryMessage() { Id = taskVo.Id });
        if (long.TryParse(taskVo.Id, out var id))
        {
            await _queueService.DeleteById(id, false);
        }
        await _service.RelayTask(taskVo.Id);
    }

    private void NewTask(PendingPrintTask task)
    {
        var id = task.Id;
        var taskVo = PrintTasks.FirstOrDefault(x => x.Id == id);
        if (taskVo != null)
        {
            // update
            Application.Current.Dispatcher.Invoke(() => { AutoMapperConfig.Mapper?.Map(task, taskVo); });
        }
        else
        {
            taskVo = AutoMapperConfig.Mapper?.Map<PendingPrintTaskVo>(task);
            Application.Current.Dispatcher.Invoke(() =>
            {
                PrintTasks.Insert(0, taskVo);
                //PrintTasks.Add(taskVo);
            });
        }

        if (taskVo == null) return;
        ParseTaskStatus(taskVo);
    }


    private void ParseTaskStatus(PendingPrintTaskVo taskVo)
    {
        switch (taskVo.TaskStatus)
        {
            case TaskStatus.Failure:
                {
                    taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Failure");
                    taskVo.IsVisibility = true;
                }

                break;
            case TaskStatus.None:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_None");
                break;
            case TaskStatus.WaitingDownload:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_WaitingDownload");
                break;
            case TaskStatus.BeginDownload:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_BeginDownload");
                break;
            case TaskStatus.Retry:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Retry");
                break;
            case TaskStatus.DownloadFailed:
                Application.Current.Dispatcher.Invoke(() =>
                {
                    taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_DownloadFailed");
                    taskVo.IsVisibility = true;
                });
                break;
            case TaskStatus.Downloaed:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Downloaded");
                break;
            case TaskStatus.WaitingPrint:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_WaitingPrint");
                break;
            case TaskStatus.ReadyForPlayPrint:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_ReadyForPlayPrint");
                break;
            case TaskStatus.BeginPrint:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_BeginPrint");
                break;
            case TaskStatus.Printing:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Printing");
                break;
            case TaskStatus.PrintFail:
                Application.Current.Dispatcher.Invoke(() =>
                {
                    taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_PrintFail");
                    taskVo.IsVisibility = true;
                });

                break;
            case TaskStatus.Printed:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Printed");
                Application.Current.Dispatcher.Invoke(() => { PrintTasks.Remove(taskVo); });
                break;
            case TaskStatus.Deleted:
                break;
            case TaskStatus.Timeout:
                Application.Current.Dispatcher.Invoke(() =>
                {
                    taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Timeout");
                    taskVo.IsVisibility = true;
                });
                break;
            case TaskStatus.SendToPrinter:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Printing");
                break;
            case TaskStatus.Exception:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Exception");
                break;
            case TaskStatus.Failover:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Failover");
                break;
            case TaskStatus.Canceled:
                taskVo.StatusMessage = LangHelper.GetLocalizedString("TaskStatus_Canceled");
                Application.Current.Dispatcher.Invoke(() => { PrintTasks.Remove(taskVo); });
                break;
            default:
                break;
        }
    }


    public Task Clear()
    {
        App.Current.Dispatcher.Invoke(PrintTasks.Clear);
        return Task.CompletedTask;
    }

    internal void Refresh()
    {
        var task = PrintTasks.Where(x=>x.CreateTime.Date < DateTime.Now.Date).ToList();
        foreach (var item in task)
        {
            PrintTasks.Remove(item);
        }
    }
}