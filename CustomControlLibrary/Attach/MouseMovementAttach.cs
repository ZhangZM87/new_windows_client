using System.Windows;
using System.Windows.Input;

namespace CustomControlLibrary.Attach
{
    /// <summary>
    ///  阻止鼠标按下后拖动导致的选项变更 适用于 listBox ...
    /// </summary>
    public class MouseMovementAttach
    {

        // 定义依赖属性，设置默认值为 false
        public static readonly DependencyProperty DisableMouseMovementSwitch =
            DependencyProperty.RegisterAttached(
                "DisableMouseMovementSwitch",
                typeof(bool),
                typeof(MouseMovementAttach),
                new PropertyMetadata(false, OnDisableMouseMovementSwitchChanged));

        // 处理附加属性值改变时的逻辑
        private static void OnDisableMouseMovementSwitchChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UIElement element)
            {
                bool disable = (bool)e.NewValue;

                // 根据附加属性的值添加或移除事件
                if (disable)
                {
                    element.GotMouseCapture += Element_GotMouseCapture;
                }
                else
                {
                    element.GotMouseCapture -= Element_GotMouseCapture;
                }
            }
        }

        // 鼠标捕获事件的处理
        private static void Element_GotMouseCapture(object sender, MouseEventArgs e)
        {
            if (sender is UIElement uiElement && uiElement.IsMouseCaptured)
            {
                uiElement.ReleaseMouseCapture();
            }
        }

        // 设置附加属性值
        public static void SetDisableMouseMovementSwitch(UIElement element, bool value)
        {
            element.SetValue(DisableMouseMovementSwitch, value);
        }

        // 获取附加属性值
        public static bool GetDisableMouseMovementSwitch(UIElement element)
        {
            return (bool)element.GetValue(DisableMouseMovementSwitch);
        }
    }
}
