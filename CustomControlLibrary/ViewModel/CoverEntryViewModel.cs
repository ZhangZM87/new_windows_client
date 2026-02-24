using System.Windows.Media.Imaging;

namespace CustomControlLibrary.ViewModel
{
    public sealed class CoverEntryViewModel : PhotoCopyItemViewModel
    {
        public string Id { get; set; }

        private bool _isSelected;

        public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value, nameof(IsSelected)); }

        public string FileUrl { get; set; }

        public string CoverPath { get; set; }

        private BitmapImage _bitMapSource;
        public BitmapImage BitmapSource { get => _bitMapSource; set => SetProperty(ref _bitMapSource, value, nameof(BitmapSource)); }

    }
}
