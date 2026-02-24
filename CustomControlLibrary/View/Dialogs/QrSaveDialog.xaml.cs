using CustomControlLibrary.ViewModel;
using System;
using System.Windows;

namespace CustomControlLibrary.View.Dialogs;

public partial class QrSaveDialog
{
    private QrSaveDialogViewModel model;
    public QrSaveDialog()
    {
        InitializeComponent();
        model = new QrSaveDialogViewModel(TimeSpan.FromSeconds(90));
        model.CountdownFinished += Model_CountdownFinished;
        this.DataContext = model;
    }

    private void Model_CountdownFinished(object sender, EventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }


    public event EventHandler ChildWindowCancel;

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    public void SetImage(string image)
    {
        if (this.DataContext is QrSaveDialogViewModel viewModel)
        {
            viewModel.ImagePath = image;
        }

    }
}

