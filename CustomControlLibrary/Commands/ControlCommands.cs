using System.Windows.Input;

namespace CustomControlLibrary.Commands;

/// <summary>
///     控件库使用的所有命令（为了统一，不使用wpf自带的命令）
/// </summary>
public static class ControlCommands
{

    /// <summary>
    ///     关闭
    /// </summary>
    public static RoutedCommand Close { get; } = new(nameof(Close), typeof(ControlCommands));
}