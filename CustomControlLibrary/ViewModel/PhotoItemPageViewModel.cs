using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Library;
using CustomControlLibrary.Message;
using CustomControlLibrary.Util;
using HandyControl.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CustomControlLibrary.ViewModel
{
    public class PhotoItemPageViewModel : ViewModelBase, IDisposable
    {


        public ObservableCollection<PhotoItemVo> Items { get; } = new ObservableCollection<PhotoItemVo>();

        private string previewImage;
        private readonly IMessenger messenger;

        private bool IsGoPrint;

        public string PreviewImage
        {
            get => previewImage;

            set => SetProperty(ref previewImage, value, nameof(PreviewImage));
        }

        public void InitGoPrint()
        {
            IsGoPrint = false;
        }

        public PhotoItemPageViewModel(IMessenger messenger)
        {
            PreviewImage = "https://jiangsu-10.zos.ctyun.cn/bucket-1684/terminal/emptyFile.png";
            this.messenger = messenger;
            InitRegister();
        }

        private void InitRegister()
        {
            messenger.Register<ProcessingCompletedMessage>(this, (s, e) =>
            {
                if (!Items.Contains(e.Item))
                {
                    return;
                }
                ProcessingCompleted(e);
            });

            messenger.Register<SingleScanEndMessage>(this, (s, e) =>
            {
                if (!Items.Contains(e.Item))
                {
                    return;
                }
                ScanEnd(e.Item);
            });

        }

        private void ProcessingCompleted(ProcessingCompletedMessage arg)
        {
            if (string.IsNullOrEmpty(arg.ProcessingCompletedImageFile)) return;
            Application.Current.Dispatcher.Invoke(() =>
            {
                arg.Item.ImagePath = arg.ProcessingCompletedImageFile;
                arg.Item.ImageLoadState = Enums.ImageLoadState.Loaded;
            });

            MergeImage(arg.ProcessingCompletedImageFile, arg.MerageImagePath);
        }

        private void MergeImage(string originImage, string mergeImagePath)
        {
            var fileList = Items.Where(x => !string.IsNullOrEmpty(x.ImagePath)).ToArray();
            ImageUtil.CreateA4Composition(fileList, mergeImagePath);
            PreviewImage = mergeImagePath;
            //if (fileList.Length > 1 || fileList.Length == Items.Count)
            //{
         
            //}
            //else
            //{
            //    PreviewImage = originImage;
            //}

        }

        private void ScanEnd(PhotoItemVo item)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                item.ImageLoadState = Enums.ImageLoadState.Loading;
            });
        }

        public ICommand GoPrintCommand { get; set; }



        internal void AddItem(PhotoItemVo itemVo)
        {
            Items.Add(itemVo);
            GoPrintCommand = new AsyncRelayCommand(GoPrint);
        }


        private async Task GoPrint()
        {
            if (IsGoPrint)
            {
                Growl.Info(LangHelper.GetLocalizedString("ProcessingWarning"));
                return;
            }
            var images = Items.Select(x => x.ImagePath).Where(x => !string.IsNullOrEmpty(x)).ToList();
            if (images.Count == 0)
            {
                messenger?.Send<UnableToPrintMessage>(new UnableToPrintMessage() { Message = LangHelper.GetLocalizedString("UploadDocument") });
                return;
            }

            messenger.Send<GoPrintMessage>(new GoPrintMessage(LangHelper.GetLocalizedString("order"), PreviewImage));
            IsGoPrint = true;
        }

        public void Dispose()
        {
            messenger.Unregister<ProcessingCompletedMessage>(this);

            messenger.Unregister<SingleScanEndMessage>(this);
        }
    }
}
