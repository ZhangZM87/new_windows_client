namespace CustomControlLibrary.ViewModel;

public class SelectableViewModel : ViewModelBase
{
    private bool _isSelected;

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value, nameof(IsSelected));
    }
}