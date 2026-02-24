using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PrinterScreen
{
    public class PrintTextBox : TextBox
    {
        private double MeasureTextWidth(double fontSize)
        {
            var formattedText = new FormattedText(
                Text,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(FontFamily, FontStyle, FontWeight, FontStretch),
                fontSize,
                Foreground,
                VisualTreeHelper.GetDpi(this).PixelsPerDip);

            return formattedText.WidthIncludingTrailingWhitespace;
        }

        private double CalculateMaxWidthFontSize()
        {
            var boxWidth = Width;
            MessageBox.Show(boxWidth + "");
            for (var size = FontSize; size > 0; size--)
                if (MeasureTextWidth(size) < boxWidth)
                    return size;
            return FontSize;
        }

        // 在这里可以添加其他自定义方法和属性

        // 重写 OnRenderSizeChanged 方法，以在大小更改时重新计算字体大小
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);

            // 重新计算适合宽度的最大字体大小
            FontSize = CalculateMaxWidthFontSize();
        }
    }
}