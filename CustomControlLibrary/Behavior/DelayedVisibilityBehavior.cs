using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using CustomControlLibrary.ViewModel;
using Microsoft.Xaml.Behaviors;

namespace CustomControlLibrary.Behavior;

public class DelayedVisibilityBehavior : Behavior<Button>
{
    public static readonly DependencyProperty ProgressProperty =
        DependencyProperty.Register(nameof(Progress), typeof(RangeBase), typeof(DelayedVisibilityBehavior),
            new PropertyMetadata(null));

    private DispatcherTimer _timer;

    public RangeBase Progress
    {
        get => (RangeBase)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }


    public int DelayTime { get; set; } = 3; // 3 seconds default

    protected override void OnAttached()
    {

        StartTimer(this, EventArgs.Empty);
        AssociatedObject.Click += (s, e) =>
        {
            if (AssociatedObject.Tag is ViewModelBase associated)
                associated.IsVisibility = false;
            StartTimer(s, e);
        };
    }

    protected override void OnDetaching()
    {
        AssociatedObject.Click -= StartTimer;
        _timer?.Stop();
    }

    private void StartTimer(object sender, EventArgs e)
    {
        // Delay fetching Progress to allow for data binding
        Dispatcher.BeginInvoke(new Action(() =>
        {
            var progress = Progress;

            if (progress == null)
            {
                Debug.WriteLine("Progress is null");
                return;
            }

            if (progress.Tag is ViewModelBase view)
            {
                if (view.IsVisibility)
                {
                    return;
                }
            }
            // Log the tag to check if it's been set
            Debug.WriteLine($"Progress Tag: {progress.Tag}");

            if (AssociatedObject.Tag is ViewModelBase associated)
                associated.IsVisibility = false;
            else
                progress.Visibility = Visibility.Collapsed;
            progress.Maximum = DelayTime;
            StartCountdown(progress);
        }), DispatcherPriority.Loaded);
    }

    private void StartCountdown(RangeBase progress)
    {
        var totalTime = DelayTime;
        _timer ??= new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };


        _timer.Tick += (_, _) =>
        {
            totalTime--;
            if (totalTime == 0)
            {
                _timer.Stop();

                if (progress.Tag is ViewModelBase view)
                    view.IsVisibility = false;
                else
                    progress.Visibility = Visibility.Collapsed;

                if (AssociatedObject.Tag is ViewModelBase associated)
                    associated.IsVisibility = true;
                else
                    progress.Visibility = Visibility.Visible;
                progress.Value = 0;
            }
            else
            {
                progress.Value = DelayTime - totalTime;
                Debug.WriteLine(
                    $"Progress Value: {progress.Value}, Button ID: {AssociatedObject.Tag}, Progress Tag: {progress.Tag}");
            }
        };

        _timer.Start();
    }
}