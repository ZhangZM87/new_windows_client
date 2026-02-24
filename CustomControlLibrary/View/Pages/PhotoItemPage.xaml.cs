using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.ViewModel;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;


namespace CustomControlLibrary.View.Pages;

/// <summary>
///     PhotoUploadWindow.xaml 的交互逻辑
/// </summary>
public partial class PhotoItemPage : Page
{
    private PhotoItemPageViewModel viewModel;
    private readonly IMessenger messenger;

    public PhotoItemPage(PhotoItemPageViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;
        this.DataContext = viewModel;
        this.Loaded += PhotoItemPage_Loaded;
        this.Unloaded += PhotoItemPage_Unloaded;
    }

    private void PhotoItemPage_Unloaded(object sender, RoutedEventArgs e)
    {
        if (viewModel is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    private void PhotoItemPage_Loaded(object sender, RoutedEventArgs e)
    {
        this.NavigationService.Navigated -= NavigationService_Navigated;
        this.NavigationService.Navigated += NavigationService_Navigated;
    }

    private void NavigationService_Navigated(object sender, NavigationEventArgs e)
    {
        viewModel.InitGoPrint();
    }

    public event EventHandler GoOrderIndex;




    public void InitItems(List<PhotoItemVo> items)
    {
        items.ForEach(viewModel.AddItem);
    }
}