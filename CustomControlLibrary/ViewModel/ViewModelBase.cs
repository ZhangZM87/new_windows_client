using CommunityToolkit.Mvvm.ComponentModel;

namespace CustomControlLibrary.ViewModel;

public class ViewModelBase : ObservableObject
{
    private bool isVisibility;

    public bool IsVisibility
    {
        get => isVisibility;
        set => SetProperty(ref isVisibility, value, nameof(IsVisibility));
    }
}