using System;
using System.Windows;

namespace CustomControlLibrary.View.Dialogs;

public partial class LoadingPopup
{
    public LoadingPopup()
    {
        InitializeComponent();
    }

    public event EventHandler ChildWindowCancel;

    private void Close_Dialog(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }
}