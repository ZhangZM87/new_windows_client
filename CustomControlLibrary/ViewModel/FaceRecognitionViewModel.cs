namespace CustomControlLibrary.ViewModel
{
    internal class FaceRecognitionViewModel : ViewModelBase
    {
        private string _imageSource;
        public string ImageSource
        {
            get => _imageSource; set => SetProperty(ref _imageSource, value, nameof(ImageSource));
        }
    }
}
