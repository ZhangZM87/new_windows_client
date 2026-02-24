using System.Windows.Input;
using System.Windows.Media;
using System.Windows;
using Microsoft.Xaml.Behaviors;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace CustomControlLibrary.Behavior
{
    /// <summary>
    /// 支持 ListBox 鼠标左键按住拖动滚动
    /// </summary>
    public class ListBoxMouseLeftMove : Behavior<ListBox>
    {
        private Point _startMousePosition;
        private double _startHorizontalOffset;
        private double _startVerticalOffset;
        private bool _isDragging;

        protected override void OnAttached()
        {
            base.OnAttached();

            // 订阅鼠标事件
            AssociatedObject.MouseLeftButtonDown += OnMouseLeftButtonDown;
            AssociatedObject.PreviewMouseMove += OnMouseMove;
            AssociatedObject.PreviewMouseLeftButtonUp += OnMouseLeftButtonUp;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();

            // 取消订阅鼠标事件
            AssociatedObject.MouseLeftButtonDown -= OnMouseLeftButtonDown;
            AssociatedObject.PreviewMouseMove -= OnMouseMove;
            AssociatedObject.PreviewMouseLeftButtonUp -= OnMouseLeftButtonUp;
        }

        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (AssociatedObject != null)
            {
                // 获取 ListBox 内部的 ScrollViewer
                var scrollViewer = FindScrollViewer(AssociatedObject);
                if (scrollViewer == null) return;

                // 检测鼠标是否按在滚动条上
                var hitTestResult = VisualTreeHelper.HitTest(scrollViewer, e.GetPosition(scrollViewer));
                if (hitTestResult != null)
                {
                    DependencyObject element = hitTestResult.VisualHit;

                    // 如果点击的是滚动条，直接返回，不触发拖动
                    while (element != null && element != scrollViewer)
                    {
                        if (element is ScrollBar)
                        {
                            return;
                        }
                        element = VisualTreeHelper.GetParent(element);
                    }
                }

                // 记录起始位置和偏移
                _startMousePosition = e.GetPosition(scrollViewer);
                _startHorizontalOffset = scrollViewer.HorizontalOffset;
                _startVerticalOffset = scrollViewer.VerticalOffset;

                _isDragging = true;
                scrollViewer.CaptureMouse();
            }
            e.Handled = false;
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && AssociatedObject != null)
            {
                // 获取 ListBox 内部的 ScrollViewer
                var scrollViewer = FindScrollViewer(AssociatedObject);
                if (scrollViewer == null) return;

                // 计算偏移并滚动
                Point currentMousePosition = e.GetPosition(scrollViewer);
                double deltaX = _startMousePosition.X - currentMousePosition.X;
                double deltaY = _startMousePosition.Y - currentMousePosition.Y;

                scrollViewer.ScrollToHorizontalOffset(_startHorizontalOffset + deltaX);
                scrollViewer.ScrollToVerticalOffset(_startVerticalOffset + deltaY);
            }
        }

        private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging && AssociatedObject != null)
            {
                // 获取 ListBox 内部的 ScrollViewer
                var scrollViewer = FindScrollViewer(AssociatedObject);
                if (scrollViewer == null) return;

                _isDragging = false;
                scrollViewer.ReleaseMouseCapture();
            }
        }

        /// <summary>
        /// 查找 ListBox 内部的 ScrollViewer
        /// </summary>
        /// <param name="listBox">目标 ListBox 控件</param>
        /// <returns>返回 ListBox 内部的 ScrollViewer 或 null</returns>
        private ScrollViewer FindScrollViewer(DependencyObject listBox)
        {
            // 遍历 ListBox 的视觉树，找到内部的 ScrollViewer
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(listBox); i++)
            {
                var child = VisualTreeHelper.GetChild(listBox, i);
                if (child is ScrollViewer scrollViewer)
                {
                    return scrollViewer;
                }
                var result = FindScrollViewer(child);
                if (result != null)
                {
                    return result;
                }
            }
            return null;
        }
    }
}
