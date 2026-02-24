using CommunityToolkit.Mvvm.ComponentModel;

namespace Printer.ViewModel
{
    public class PrinterVirtualViewModel : ObservableObject
    {
        private string printName;
        public string PrinterName { get => printName; set => SetProperty(ref printName, value, nameof(PrinterName)); }

        private bool isA3;
        public bool IsA3 { get => isA3; set => SetProperty(ref isA3, value, nameof(IsA3)); }

        private bool isA4;
        public bool IsA4 { get => isA4; set => SetProperty(ref isA4, value, nameof(IsA4)); }

        private bool isImage;
        public bool IsImage { get => isImage; set => SetProperty(ref isImage, value, nameof(IsImage)); }

        private bool isSixImage;
        public bool IsSixImage { get => isSixImage; set => SetProperty(ref isSixImage, value, nameof(IsSixImage)); }

        private bool isBlack;
        public bool IsBlack { get => isBlack; set => SetProperty(ref isBlack, value, nameof(IsBlack)); }

        private bool isColor;
        public bool IsColor { get => isColor; set => SetProperty(ref isColor, value, nameof(IsColor)); }

        private bool isOne;
        public bool IsOne { get => isOne; set => SetProperty(ref isOne, value, nameof(IsOne)); }

        private bool isDouble;
        public bool IsDouble { get => isDouble; set => SetProperty(ref isDouble, value, nameof(IsDouble)); }
    }
}
