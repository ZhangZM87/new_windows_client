using CommunityToolkit.Mvvm.Input;
using CustomControlLibrary.Events;
using System;
using System.Windows.Input;

namespace CustomControlLibrary.ViewModel
{
    public class PhotoCopyItemViewModel : ViewModelBase
    {

        public string Key { get; set; }

        private string title;

        public string Title
        {
            get => title;
            set => SetProperty(ref title, value, nameof(Title));
        }


        private string _imageSource;
        public string ImageSource { get => _imageSource; set => SetProperty(ref _imageSource, value, nameof(ImageSource)); }

        // 1. 定义一个委托类型
        public event EventHandler<PhotoCopyItemEvent> OnLeftClick;

        public EventHandler<PhotoCopyItemEvent> OnClickProperty
        {
            set
            {
                OnLeftClick += value;
            }
        }


        public ICommand ClickCommand { get; }

        public PhotoCopyItemViewModel()
        {
            ClickCommand = new RelayCommand(Clicked);
        }

        private void Clicked()
        {
            OnLeftClick?.Invoke(this, new PhotoCopyItemEvent() { Key = this.Key, Title = title });
        }
    }
}
