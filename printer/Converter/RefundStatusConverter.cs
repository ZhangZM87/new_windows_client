using Printer.Library;
using System.Globalization;
using System;
using System.Windows.Data;

namespace Printer.Converter
{
    internal class RefundStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int refundStatus)
            {
                return refundStatus switch
                {
                    1 => LangHelper.GetLocalizedString("RefundCompleted"),
                    _ => LangHelper.GetLocalizedString("RefundPending")
                };
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
