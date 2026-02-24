namespace CustomControlLibrary.ViewModel;

/// <summary>
///     证件照身份证
/// </summary>
public class PhotoUploadPageViewModel : ViewModelBase
{
    private bool frontIsLoading;

    private bool reverseIsLoading;

    /// <summary>
    ///     正面图片加载中
    /// </summary>
    public bool FrontIsLoading
    {
        get => frontIsLoading;
        set => SetProperty(ref frontIsLoading, value, nameof(frontIsLoading));
    }

    /// <summary>
    ///     国徽面图片加载中
    /// </summary>
    public bool ReverseIsLoading
    {
        get => reverseIsLoading;
        set => SetProperty(ref reverseIsLoading, value);
    }
}