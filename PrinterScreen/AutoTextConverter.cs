using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace PrinterScreen
{
    public class AutoTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 检查输入值是否为 TextBlock 控件
            if (!(value is TextBlock textBlock))
                return DependencyProperty.UnsetValue;

            // 获取 TextBlock 的容器大小
            var container = textBlock.Parent as FrameworkElement;
            if (container == null)
                return DependencyProperty.UnsetValue;

            var containerWidth = container.ActualWidth;
            var containerHeight = container.ActualHeight;

            // 创建 FormattedText 对象
#pragma warning disable CS0618 // 类型或成员已过时
            var formattedText = new FormattedText(
                textBlock.Text,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(textBlock.FontFamily, textBlock.FontStyle, textBlock.FontWeight, textBlock.FontStretch),
                textBlock.FontSize,
                Brushes.Black,
                new NumberSubstitution(),
                TextFormattingMode.Display);
#pragma warning restore CS0618 // 类型或成员已过时

            // 计算文本的宽度和高度
            var textWidth = formattedText.WidthIncludingTrailingWhitespace;
            var textHeight = formattedText.Height;

            // 计算适合的文本大小
            var fontSize = Math.Min(containerWidth / textWidth, containerHeight / textHeight) * textBlock.FontSize;

            // 返回计算出的适合的文本大小
            return fontSize;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}