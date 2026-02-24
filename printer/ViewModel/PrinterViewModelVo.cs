using CustomControlLibrary.ViewModel;

namespace Printer.ViewModel
{
    internal class PrinterViewModelVo : PrinterVirtualViewModel
    {
        public PrinterConfigVo A3 { get; set; }

        public PrinterConfigVo A4 { get; set; }

        public PrinterConfigVo Image { get; set; }

        public PrinterConfigVo SeventImage { get; set; }
    }


    internal class PrinterConfigVo : ViewModelBase
    {
        private string _bin;
        public string Bin
        {
            get => _bin;
            set => SetProperty(ref _bin, value);
        }

        private string _paper;
        public string Paper
        {
            get => _paper;
            set => SetProperty(ref _paper, value);
        }

        private string _mediaType;
        public string MediaType
        {
            get => _mediaType;
            set => SetProperty(ref _mediaType, value);
        }

        private bool _defaultSetting;
        public bool DefaultSetting
        {
            get => _defaultSetting;
            set => SetProperty(ref _defaultSetting, value);
        }
    }


}
