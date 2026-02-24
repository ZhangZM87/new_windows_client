namespace CustomControlLibrary.ViewModel;

internal class BaseImageViewModel : ViewModelBase
{
    private string _imagePath;
    public string ImagePath { get => _imagePath; set => SetProperty(ref _imagePath, value, nameof(ImagePath)); }
}
