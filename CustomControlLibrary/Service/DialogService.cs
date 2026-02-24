using System.Windows;

namespace CustomControlLibrary.Service
{
    internal class DialogService
    {
        public bool ShowConfirmation(string message)
        {
            var result = MessageBox.Show(message, "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }
    }
}
