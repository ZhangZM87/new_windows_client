namespace CustomControlLibrary.ViewModel;

internal class LoadingGifImageControlViewModel : ViewModelBase
{
    private string _imagePath;
    private bool _isLoading;

    public LoadingGifImageControlViewModel(string imagePath)
    {
        ImagePath = imagePath;
        IsLoading = true;
    }

    /// <summary>
    ///     加载中
    /// </summary>
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    /// <summary>
    ///     图片路径
    /// </summary>
    public string ImagePath
    {
        get => _imagePath;
        set => SetProperty(ref _imagePath, value);
    }
}