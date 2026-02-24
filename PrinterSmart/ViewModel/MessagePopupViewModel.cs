using System;
using System.Windows.Input;

namespace PrinterSmart.ViewModel;

public class MessagePopupViewModel : BaseViewModel
{
    private string _message;
    private string _title;

    public MessagePopupViewModel()
    {
        ConfirmCommand = new RelayCommand(Confirm);
    }

    public ICommand ConfirmCommand { get; }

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