using CustomControlLibrary.Model.Vo;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CampusPassViewModel = PrinterFeeder.ViewModel.CampusPassViewModel;
using ScrollViewer = System.Windows.Controls.ScrollViewer;


namespace PrinterFeeder.Views
{
    /// <summary>
    /// CampusPassPage.xaml 的交互逻辑
    /// </summary>
    public partial class CampusPassPage : Page
    {
        private readonly CampusPassViewModel _viewModel;

        private bool _isLoading = false;   // 防止重复加载数据

        public event EventHandler<CampusPassVo> SelectedItemChanged;
        private event EventHandler<CoverEntryViewModel> GoPrintEvent;

        public CampusPassPage(CampusPassViewModel viewModel)
        {
            _viewModel = viewModel;
            InitializeComponent();
            this.DataContext = viewModel;
        }

        private async void TreeView_OnSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is not CampusPassVo selectedNode) return;

            //ScrollViewerDemo.ScrollToVerticalOffset(0);
            SelectedItemChanged?.Invoke(this, selectedNode);
        }


        public void GoPrint(EventHandler<CoverEntryViewModel> handler)
        {
            GoPrintEvent += handler;
            _viewModel.GoPrintEvent += GoPrintEvent;
        }


        public void SelectedItem(CampusPassVo selectedNode)
        {
            _viewModel.ChangeSelectItems(selectedNode);
        }

        public void InitData(List<CampusPassVo> data)
        {
            _viewModel.InitData(data);
        }


        // 滚动监听
        private async void ScrollViewer_Scroll(object sender, ScrollChangedEventArgs e)
        {
            var scrollViewer = sender as ScrollViewer;

            // 检查是否接近底部
            if (scrollViewer == null || !(scrollViewer.VerticalOffset >= scrollViewer.ScrollableHeight - 50) ||
                _isLoading) return;
            try
            {
                _isLoading = true; // 标记为正在加载
                await _viewModel.LoadData();  // 加载更多数据
            }
            finally
            {
                _isLoading = false;
            }
        }

        private ScrollViewer GetScrollViewer(DependencyObject obj)
        {
            // 遍历视觉树，找到 ScrollViewer
            if (obj is ScrollViewer viewer)
                return viewer;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                var child = VisualTreeHelper.GetChild(obj, i);
                var result = GetScrollViewer(child);
                if (result != null)
                    return result;
            }
            return null;
        }


        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            foreach (var item in e.RemovedItems)
            {
                if (item is CoverEntryViewModel view)
                {
                    view.IsSelected = false;
                }
            }

            foreach (var item in e.AddedItems)
            {
                if (item is CoverEntryViewModel view)
                {
                    view.IsSelected = true;
                }
            }
        }


        private void DataList_OnLayoutUpdated(object sender, EventArgs e)
        {
            // 获取内部的 ScrollViewer
            var scrollViewer = GetScrollViewer(DataList);
            if (scrollViewer == null) return;
            DataList.LayoutUpdated -= DataList_OnLayoutUpdated;

            // 订阅 ScrollChanged 事件
            scrollViewer.ScrollChanged += ScrollViewer_Scroll;
            //CustomControlLibrary.Attach.ManipulationBoundaryFeedback.SetIsFeedback(scrollViewer, false);
            GotoTop.CreateGotoAction(scrollViewer);
        }
    }
}
