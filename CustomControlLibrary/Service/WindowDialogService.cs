using CustomControlLibrary.View.Windows;
using System.Linq;
using System.Windows;

namespace CustomControlLibrary.Service
{
    public class WindowDialogService : IDialogService
    {
        public bool ShowConfirmation(string message)
        {
            var owner = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive);
            return ConfirmWindow.ShowDialog(message, owner);
        }
    }
}
