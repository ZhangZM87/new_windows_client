using System;
using System.Windows.Input;

namespace PrinterScan.ViewModel;

public class MessagePopupViewModel : BaseViewModel
{
    private string _filePath;
    private string _message;
    private string _title;
    private Uri _url;

    public MessagePopupViewModel()
    {
        ConfirmCommand = new RelayCommand(Confirm);
    }

    public ICommand ConfirmCommand { get; }

    public Uri Uri
    {
        get => _url;
        set
        {
            _url = value;
            OnPropertyChanged();
        }
    }

    public string Title
    {
        get => _title;
        set
        {
            if (_title == value) return;
            _title = value;
            OnPropertyChanged();
        }
    }

    public string FilePath
    {
        get => _filePath;
        set
        {
            _filePath = value;
            OnPropertyChanged();
        }
    }

    public string Message
    {
        get => _message;
        set
        {
            if (_message == value) return;
            _message = value;
            OnPropertyChanged();
        }
    }

    public event EventHandler ChildWindowCancel;


    private void Confirm()
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    public void ChildWindowCancelInit(EventHandler viewOnChildWindowCancel)
    {
        ChildWindowCancel -= viewOnChildWindowCancel;
        ChildWindowCancel += viewOnChildWindowCancel;
    }
}