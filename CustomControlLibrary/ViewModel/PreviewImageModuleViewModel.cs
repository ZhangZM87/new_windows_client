namespace CustomControlLibrary.ViewModel;

/// <summary>
///     预览图片视图模型
/// </summary>
public class PreviewImageModuleViewModel : ViewModelBase
{
    private bool loading;
    private string tagPath;

    public PreviewImageModuleViewModel(string tag)
    {
        TagPath = tag;
        loading = true;
    }

    public PreviewImageModuleViewModel()
    {
        loading = true;
    }

    /// <summary>
    ///     图片是否加载中
    /// </summary>
    public bool Loading
    {
        get => loading;
        set => SetProperty(ref loading, value);
    }

    public string TagPath
    {
        get => tagPath;
        set => SetProperty(ref tagPath, value);
    }
}