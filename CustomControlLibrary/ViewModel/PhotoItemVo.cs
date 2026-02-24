using CommunityToolkit.Mvvm.Input;
using CustomControlLibrary.Events;
using System.Windows.Input;
using System;
using CustomControlLibrary.Enums;

namespace CustomControlLibrary.ViewModel
{
    public class PhotoItemVo : ViewModelBase
    {
        public string Type { get; set; }

        private ImageLoadState imageLoadState;
        public ImageLoadState ImageLoadState { get => imageLoadState; set => SetProperty(ref imageLoadState, value, nameof(ImageLoadState)); }

        public string Title { get; set; }

        public string BackroundImage { get; set; }

        public int Width { get; set; }
        public int Heigth { get; set; }

        private string imagePath;
        public string ImagePath { get => imagePath; set => SetProperty(ref imagePath, value, nameof(ImagePath)); }



        // 1. 定义一个委托类型
        public event EventHandler<PhotoItemEvent> OnLeftClick;

        public EventHandler<PhotoItemEvent> OnClickProperty
        {
            set
            {
                OnLeftClick += value;
            }
        }


        public ICommand ClickCommand { get; }

        public PhotoItemVo()
        {
            ClickCommand = new RelayCommand(Clicked);
        }

        private void Clicked()
        {
            OnLeftClick?.Invoke(this, new PhotoItemEvent() { Title = this.Title, Item = this });
        }
    }
}