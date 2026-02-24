using System.ComponentModel;
using System.Linq;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using PrinterSmart.Enum;
using PrinterSmart.Message;
using PrinterSmart.Models.Vo;

namespace PrinterSmart.ViewModel;

public class IndexWindowViewModel : BaseViewModel
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(IndexWindowViewModel));
    private readonly IMessenger messenger = App.Container?.Resolve<IMessenger>();

    private bool _isSendFile;

    public IndexWindowViewModel()
    {
        messenger?.Register<FileDownLoadStatusMessage>(this, (_, args) =>
        {
            var printerFileVo = FileList.First(x => x.Id == args.Id);
            printerFileVo.ReceivingStatus = args.Status;
            switch (printerFileVo.ReceivingStatus)
            {
                case FileReceivingStatus.ReceivingDownLoadSuccess:
                    printerFileVo.IsDownLoaded = true;
                    break;
                case FileReceivingStatus.ReceivingFile:
                    break;
                case FileReceivingStatus.ReceivingFail:
                    break;
                case FileReceivingStatus.ReceivingDownLoading:
                    break;
                case FileReceivingStatus.ReceivingDownLoadFail:
                    break;
            }
        });
    }

    public BindingList<PrinterFileVo> FileList { get; set; } = new();

    public bool IsSendFile
    {
        get => _isSendFile;
        set => SetProperty(ref _isSendFile, value);
    }

    public void AddItem(PrinterFileVo item)
    {
        IsSendFile = true;
        FileList.Add(item);
    }

    public void RemoveItem(int id)
    {
        var printerFileVo = FileList.First(x => x.Id == id);
        FileList.Remove(printerFileVo);
        IsSendFile = FileList.Count > 0;
    }
}