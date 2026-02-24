using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace CustomControlLibrary.Behavior
{
    /// <summary>
    /// 支持滚动条鼠标左键按住拖动
    /// </summary>
    public class ScrollViewerMouseLeftMove : Behavior<ScrollViewer>
    {

        private Point _startMousePosition;
        private double _startHorizontalOffset;
        private double _startVerticalOffset;
        private bool _isDragging;

        protected override void OnAttached()
        {
            base.OnAttached();

            // 订阅鼠标事件
            AssociatedObject.PreviewMouseLeftButtonDown += OnMouseLeftButtonDown;
            AssociatedObject.PreviewMouseMove += OnMouseMove;
            AssociatedObject.PreviewMouseLeftButtonUp += OnMouseLeftButtonUp;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();

            // 取消订阅鼠标事件
            AssociatedObject.PreviewMouseLeftButtonDown -= OnMouseLeftButtonDown;
            AssociatedObject.PreviewMouseMove -= OnMouseMove;
            AssociatedObject.PreviewMouseLeftButtonUp -= OnMouseLeftButtonUp;
        }

        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (AssociatedObject != null)
            {
                // 检测鼠标是否按在滚动条上
                var hitTestResult = VisualTreeHelper.HitTest(AssociatedObject, e.GetPosition(AssociatedObject));
                if (hitTestResult != null)
                {
                    DependencyObject element = hitTestResult.VisualHit;

                    // 如果点击的是滚动条，直接返回，不触发拖动
                    while (element != null && element != AssociatedObject)
                    {
                        if (element is ScrollBar)
                        {
                            return;
                        }
                        element = VisualTreeHelper.GetParent(element);
                    }
                }

                // 记录起始位置和偏移
                _startMousePosition = e.GetPosition(AssociatedObject);
                _startHorizontalOffset = AssociatedObject.HorizontalOffset;
                _startVerticalOffset = AssociatedObject.VerticalOffset;

                _isDragging = true;
                AssociatedObject.CaptureMouse();
            }
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && AssociatedObject != null)
            {
                // 计算偏移并滚动
                Point currentMousePosition = e.GetPosition(AssociatedObject);
                double deltaX = _startMousePosition.X - currentMousePosition.X;
                double deltaY = _startMousePosition.Y - currentMousePosition.Y;

                AssociatedObject.ScrollToHorizontalOffset(_startHorizontalOffset + deltaX);
                AssociatedObject.ScrollToVerticalOffset(_startVerticalOffset + deltaY);
            }
        }

        private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging && AssociatedObject != null)
            {
                _isDragging = false;
                AssociatedObject.ReleaseMouseCapture();
            }
        }
    }
}
