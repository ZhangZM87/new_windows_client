using CustomControlLibrary.ViewModel;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CustomControlLibrary.View.Pages;

/// <summary>
/// TipsImagePage.xaml 的交互逻辑
/// </summary>
public partial class TipsImagePage : Page
{
    public event EventHandler<RoutedEventArgs> GoBack;
    public TipsImagePage()
    {
        InitializeComponent();
        this.DataContext = new BaseImageViewModel();
    }

    public void ShowImage(string imagePath)
    {
        if (this.DataContext is BaseImageViewModel imageViewModel)
        {
            imageViewModel.ImagePath = imagePath;
        }
    }

    public void GoToBack()
    {
        GoBack?.Invoke(this,null);
    }
}
