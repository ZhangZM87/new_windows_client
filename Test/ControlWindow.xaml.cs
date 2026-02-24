using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace Test;

/// <summary>
///     ControlWindow.xaml 的交互逻辑
/// </summary>
public partial class ControlWindow : Page
{
    private List<string> imagePaths = new();

    //随机对象
    private readonly Random random = new();

    public ControlWindow()
    {
        InitializeComponent();
        //LoadImages();
        //StartCarousel();
        //DisplayCurrentImage();

        //// 设置定时器，每隔5秒切换图片
        //timer = new Timer();
        //timer.Interval = 5000;
        //timer.Elapsed += Timer_Elapsed;
        //timer.Start();
        var thread = new Thread(Start);
        ;
        thread.Start();
    }

    //图片序号
    public int i { get; set; } = 1;

    //启动状态
    public bool flag { get; set; }

    /// <summary>
    ///     线程
    /// </summary>
    public void Start()
    {
        while (true)
            if (flag)
            {
                var num = random.Next(1, 3);
                if (i == num)
                {
                    if (num == 5)
                        num = 1;
                    else
                        num += 1;
                }

                i = num;
                ChangeImage change = SetImage;
                //异步给Image1赋值
                image1.Dispatcher.BeginInvoke(change);
                Delay(1000);
            }
    }

    /// <summary>
    ///     Image的动画效果
    /// </summary>
    public void SetImage()
    {
        var daV2 = new DoubleAnimation(1, 0, new Duration(TimeSpan.FromSeconds(1)));
        var daV = new DoubleAnimation(1, 1, new Duration(TimeSpan.FromSeconds(1)));
        image1.BeginAnimation(OpacityProperty, daV2);
        Delay(500);
        var basedirectory = AppDomain.CurrentDomain.BaseDirectory;
        var filepath = Path.Combine(basedirectory, "/Downloads/" + i + ".png");
        image1.Source = new BitmapImage(new Uri(filepath, UriKind.RelativeOrAbsolute));
        image1.BeginAnimation(OpacityProperty, daV);
        Delay(500);
    }

    /// <summary>
    ///     设置延迟方法
    /// </summary>
    /// <param name="mm"></param>
    public void Delay(int mm)
    {
        var current = DateTime.Now;
        while (current.AddMilliseconds(mm) > DateTime.Now) DispatcherHelper.DoEvents();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        flag = true;
    }

    private void Button_Click_1(object sender, RoutedEventArgs e)
    {
        flag = false;
    }

    /// <summary>
    ///     委托实现修改图片的地址
    /// </summary>
    private delegate void ChangeImage();
    //private void LoadImages()
    //    {
    //        string basedirectory = AppDomain.CurrentDomain.BaseDirectory;
    //        imagePaths.Add(Path.Combine(basedirectory, "619566333149360128_min.png"));
    //        imagePaths.Add(Path.Combine(basedirectory, "ad3_min.png"));
    //    }

    //    private void StartCarousel()
    //    {
    //        image1.Source = new BitmapImage(new Uri(imagePaths[0], UriKind.RelativeOrAbsolute));
    //        // 使用动画实现图片渐变切换
    //        DoubleAnimation fadeOutAnimation = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(5));
    //        fadeOutAnimation.Completed += (sender, e) =>
    //        {
    //            currentIndex = (currentIndex + 1) % imagePaths.Count;
    //            image1.Source = new BitmapImage(new Uri(imagePaths[currentIndex], UriKind.RelativeOrAbsolute));
    //            DoubleAnimation fadeInAnimation = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(5));
    //            image2.BeginAnimation(UIElement.OpacityProperty, fadeInAnimation);
    //        };
    //        image2.BeginAnimation(UIElement.OpacityProperty, fadeOutAnimation);
    //    }

    //    private void DisplayCurrentImage()
    //    {
    //        // 确保索引不超出范围
    //        currentIndex = currentIndex % imagePaths.Count;
    //        // 加载并显示当前索引对应的图片
    //        bool res = File.Exists(imagePaths[currentIndex]);
    //        MessageBox.Show(imagePaths[currentIndex] + ";res:" + res);
    //        BitmapImage bitmap = new BitmapImage(new Uri(imagePaths[currentIndex], UriKind.RelativeOrAbsolute));
    //       // imageControl.Source = bitmap;
    //    }

    //    private void Timer_Elapsed(object sender, ElapsedEventArgs e)
    //    {
    //        // 切换到下一张图片
    //        currentIndex++;
    //        Dispatcher.Invoke(() => DisplayCurrentImage());
    //    }
}