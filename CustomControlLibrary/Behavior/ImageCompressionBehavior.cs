using Microsoft.Xaml.Behaviors;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace CustomControlLibrary.Behavior;
/// <summary>
/// 行为 压缩图像
/// </summary>
public class ImageCompressionBehavior : Behavior<Image>
{
    public static readonly DependencyProperty MaxWidthProperty =
        DependencyProperty.Register("MaxWidth", typeof(int), typeof(ImageCompressionBehavior),
            new PropertyMetadata(300, OnCompressionPropertyChanged));

    public int MaxWidth
    {
        get => (int)GetValue(MaxWidthProperty);
        set => SetValue(MaxWidthProperty, value);
    }

    public static readonly DependencyProperty MaxHeightProperty =
        DependencyProperty.Register("MaxHeight", typeof(int), typeof(ImageCompressionBehavior),
            new PropertyMetadata(75, OnCompressionPropertyChanged));

    public int MaxHeight
    {
        get => (int)GetValue(MaxHeightProperty);
        set => SetValue(MaxHeightProperty, value);
    }

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.Loaded += OnImageLoaded;
        AssociatedObject.DataContextChanged += OnDataContextChanged;
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.Loaded -= OnImageLoaded;
        AssociatedObject.DataContextChanged -= OnDataContextChanged;
    }

    private void OnImageLoaded(object sender, RoutedEventArgs e)
    {
        UpdateCompressedImage();
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        UpdateCompressedImage();
    }

    private static void OnCompressionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ImageCompressionBehavior behavior)
        {
            behavior.UpdateCompressedImage();
        }
    }

    private void UpdateCompressedImage()
    {
        if (AssociatedObject?.DataContext == null) return;

        var imagePath = AssociatedObject.Tag as string;
        if (string.IsNullOrEmpty(imagePath)) return;

        AssociatedObject.Source = LoadCompressedImage(imagePath, MaxWidth, MaxHeight);
    }

    private BitmapImage LoadCompressedImage(string path, int maxWidth, int maxHeight)
    {
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.UriSource = new Uri(path, UriKind.Absolute);
        // 设置最大宽度，保持宽高比
        if (maxWidth > 0)
        {
            bitmap.DecodePixelWidth = maxWidth;
        }
        if (maxHeight > 0)
        {
            bitmap.DecodePixelHeight = maxHeight;
        }
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }
}
