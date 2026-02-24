using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace CustomControlLibrary.Behavior;

/// <summary>
/// DragScroll 附加行为：
/// 让包含 ScrollViewer 的 ItemsControl 支持“按住并拖动空白区域以滚动”。
/// - 仅在点击到空白区域时启动（可配置）。
/// - 默认使用中键激活，避免影响左键点击/选择等交互（可配置）。
/// - 自动查找内部 ScrollViewer，无需额外代码。
/// 用法示例见文件末尾注释。
/// </summary>
public static class DragScroll
{
    #region Public Attached Properties
    public static readonly DependencyProperty EnabledProperty =
        DependencyProperty.RegisterAttached(
            "Enabled", typeof(bool), typeof(DragScroll),
            new PropertyMetadata(false, OnEnabledChanged));

    public static void SetEnabled(DependencyObject element, bool value) => element.SetValue(EnabledProperty, value);
    public static bool GetEnabled(DependencyObject element) => (bool)element.GetValue(EnabledProperty);

    /// <summary>
    /// 激活拖拽的按键。默认 MouseButton.Middle（中键），避免影响左键点选。
    /// 可改为 MouseButton.Left。
    /// </summary>
    public static readonly DependencyProperty ActivationButtonProperty =
        DependencyProperty.RegisterAttached(
            "ActivationButton", typeof(MouseButton), typeof(DragScroll),
            new PropertyMetadata(MouseButton.Middle));

    public static void SetActivationButton(DependencyObject element, MouseButton value) => element.SetValue(ActivationButtonProperty, value);
    public static MouseButton GetActivationButton(DependencyObject element) => (MouseButton)element.GetValue(ActivationButtonProperty);

    /// <summary>
    /// 仅在空白区域（不在任何项容器上）按下时才启用拖拽。
    /// 默认 true。
    /// </summary>
    public static readonly DependencyProperty OnlyBlankAreaProperty =
        DependencyProperty.RegisterAttached(
            "OnlyBlankArea", typeof(bool), typeof(DragScroll),
            new PropertyMetadata(true));

    public static void SetOnlyBlankArea(DependencyObject element, bool value) => element.SetValue(OnlyBlankAreaProperty, value);
    public static bool GetOnlyBlankArea(DependencyObject element) => (bool)element.GetValue(OnlyBlankAreaProperty);
    #endregion

    #region State Storage
    private class PanState
    {
        public ScrollViewer? ScrollViewer;
        public bool IsPanning;
        public Point StartPoint; // in ScrollViewer coords
        public double StartHorizOffset;
        public double StartVertOffset;
        public Cursor? OriginalCursor;
    }

    private static readonly DependencyProperty PanStateProperty =
        DependencyProperty.RegisterAttached("_PanState", typeof(PanState), typeof(DragScroll));

    private static void SetPanState(DependencyObject d, PanState? s) => d.SetValue(PanStateProperty, s);
    private static PanState? GetPanState(DependencyObject d) => (PanState?)d.GetValue(PanStateProperty);
    #endregion

    #region Attach / Detach
    private static void OnEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not FrameworkElement fe)
            return;

        if ((bool)e.NewValue)
        {
            fe.Loaded += OnLoaded;
            fe.Unloaded += OnUnloaded;

            fe.PreviewMouseDown += OnPreviewMouseDown;
            fe.PreviewMouseMove += OnPreviewMouseMove;
            fe.PreviewMouseUp += OnPreviewMouseUp;
            fe.LostMouseCapture += OnLostMouseCapture;
            fe.PreviewMouseWheel += OnPreviewMouseWheel; // 不中断滚轮
        }
        else
        {
            fe.Loaded -= OnLoaded;
            fe.Unloaded -= OnUnloaded;

            fe.PreviewMouseDown -= OnPreviewMouseDown;
            fe.PreviewMouseMove -= OnPreviewMouseMove;
            fe.PreviewMouseUp -= OnPreviewMouseUp;
            fe.LostMouseCapture -= OnLostMouseCapture;
            fe.PreviewMouseWheel -= OnPreviewMouseWheel;

            SetPanState(fe, null);
        }
    }

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement fe)
            return;

        var state = GetPanState(fe) ?? new PanState();
        state.ScrollViewer = FindDescendant<ScrollViewer>(fe);
        SetPanState(fe, state);
    }

    private static void OnUnloaded(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement fe)
        {
            var s = GetPanState(fe);
            if (s?.ScrollViewer != null && fe.IsMouseCaptured)
                fe.ReleaseMouseCapture();
        }
    }
    #endregion

    #region Event Handlers
    private static void OnPreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        var state = GetPanState(fe);
        if (state?.ScrollViewer is null) return;

        var requiredButton = GetActivationButton(fe);
        if (e.ChangedButton != requiredButton) return; // 只响应配置的按键

        // 不在滚动条上启动
        if (FindAncestor<ScrollBar>(e.OriginalSource as DependencyObject) != null) return;

        // 仅空白区：若点击在某个 Item 容器内，则不拦截
        if (GetOnlyBlankArea(fe))
        {
            if (FindOwningItemContainer(fe, e.OriginalSource as DependencyObject) != null)
                return;
        }

        // 开始拖拽滚动
        state.IsPanning = true;
        state.StartPoint = e.GetPosition(state.ScrollViewer);
        state.StartHorizOffset = state.ScrollViewer.HorizontalOffset;
        state.StartVertOffset = state.ScrollViewer.VerticalOffset;
        state.OriginalCursor = fe.Cursor;
        fe.Cursor = Cursors.SizeAll; // 或 Hand
        fe.CaptureMouse();
        //e.Handled = true; // 防止产生选择框等副作用
    }

    private static void OnPreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        var state = GetPanState(fe);
        if (state?.ScrollViewer is null || !state.IsPanning) return;

        var pos = e.GetPosition(state.ScrollViewer);
        var dx = pos.X - state.StartPoint.X;
        var dy = pos.Y - state.StartPoint.Y;

        var targetH = state.StartHorizOffset - dx;
        var targetV = state.StartVertOffset - dy;

        // 限制在可滚动范围内
        targetH = Math.Max(0, Math.Min(targetH, state.ScrollViewer.ScrollableWidth));
        targetV = Math.Max(0, Math.Min(targetV, state.ScrollViewer.ScrollableHeight));

        state.ScrollViewer.ScrollToHorizontalOffset(targetH);
        state.ScrollViewer.ScrollToVerticalOffset(targetV);
    }

    private static void OnPreviewMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        var state = GetPanState(fe);
        if (state is null) return;

        if (state.IsPanning)
        {
            state.IsPanning = false;
            fe.Cursor = state.OriginalCursor;
            if (fe.IsMouseCaptured) fe.ReleaseMouseCapture();
            //e.Handled = true;
        }
    }

    private static void OnLostMouseCapture(object sender, MouseEventArgs e)
    {
        if (sender is not FrameworkElement fe) return;
        var state = GetPanState(fe);
        if (state is null) return;

        state.IsPanning = false;
        fe.Cursor = state.OriginalCursor;
    }

    private static void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        // 不拦截滚轮，交给 ScrollViewer 默认行为
    }
    #endregion

    #region Helpers
    private static T? FindDescendant<T>(DependencyObject? root) where T : DependencyObject
    {
        if (root == null) return null;

        if (root is T self)
            return self;

        for (int i = 0, n = VisualTreeHelper.GetChildrenCount(root); i < n; i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T t)
                return t;

            var deep = FindDescendant<T>(child);
            if (deep != null)
                return deep;
        }
        return null;
    }

    private static T? FindAncestor<T>(DependencyObject? node) where T : DependencyObject
    {
        while (node != null)
        {
            if (node is T t) return t;
            node = VisualTreeHelper.GetParent(node);
        }
        return null;
    }

    /// <summary>
    /// 若 OriginalSource 在某个 ItemsControl 的项容器内，返回该容器；否则返回 null。
    /// 使用 ItemsControl.ContainerFromElement 兼容各类控件（ListBoxItem、ListViewItem、DataGridRow 等）。
    /// </summary>
    private static DependencyObject? FindOwningItemContainer(FrameworkElement root, DependencyObject? original)
    {
        if (original == null) return null;

        // 自底向上找最近的 ItemsControl
        var ic = FindAncestor<ItemsControl>(original);
        if (ic == null) ic = FindDescendant<ItemsControl>(root); // 兜底
        if (ic == null) return null;

        var container = ItemsControl.ContainerFromElement(ic, original);
        return container; // 命中则表示点在某个 Item 上
    }
    #endregion
}

/* ======================== 用法示例（XAML） ========================
<ListBox
xmlns:h="clr-namespace:CustomControlLibrary.Behavior"
h:DragScroll.Enabled="True"
h:DragScroll.ActivationButton="Middle"
h:DragScroll.OnlyBlankArea="True">
<!-- 你的 Items -->
</ListBox>

// 若想用左键拖拽（类似设计软件的手型拖动），但不影响项点击与选择，保持 OnlyBlankArea=True：
<ListView
xmlns:h="clr-namespace:CustomControlLibrary.Behavior"
h:DragScroll.Enabled="True"
h:DragScroll.ActivationButton="Left"
h:DragScroll.OnlyBlankArea="True" />

// 该行为也可用于任意包含 ScrollViewer 的面板或控件，挂在外层容器上即可。

============================================================== */
