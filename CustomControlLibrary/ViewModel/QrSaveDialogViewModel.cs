using CustomControlLibrary.Util;
using System;

namespace CustomControlLibrary.ViewModel
{
    public class QrSaveDialogViewModel : ViewModelBase
    {
        private string _formattedTime;
        public event EventHandler CountdownFinished;
        public string FormattedTime { get => _formattedTime; set => SetProperty(ref _formattedTime, value, nameof(FormattedTime)); }

        private string _imagePath;

        /// <summary>
        ///     图片路径
        /// </summary>
        public string ImagePath
        {
            get => _imagePath;
            set => SetProperty(ref _imagePath, value);
        }

        public CountdownTimer Timer { get; }

        public QrSaveDialogViewModel(TimeSpan countdownDuration)
        {
            Timer = new CountdownTimer(countdownDuration, TimeSpan.FromSeconds(1));
            Timer.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(CountdownTimer.TimeLeft))
                {
                    // 这里更新为纯秒格式
                    FormattedTime = ((int)Timer.TimeLeft.TotalSeconds).ToString() + "s";
                }
            };
            Timer.CountdownFinished += (s, e) =>
            {
                CountdownFinished?.Invoke(s, e);
            };
            Timer.Start();
        }
    }
}
