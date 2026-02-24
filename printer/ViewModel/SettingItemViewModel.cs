using CustomControlLibrary.ViewModel;

namespace Printer.ViewModel
{
    internal class SettingItemViewModel : ViewModelBase
    {
        private string title;
        public string Title
        {
            get => title;
            set => SetProperty(ref title, value, nameof(Title));
        }


        private string desc;
        public string Desc
        {
            get => desc;
            set => SetProperty(ref desc, value, nameof(Desc));
        }
        public string IconSource { get; set; }
    }
}
