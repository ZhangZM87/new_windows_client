using System;

using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CustomControlLibrary.Grids;

/// <summary>
///     Items.xaml 的交互逻辑
/// </summary>
public partial class ItemControl : UserControl
{
    public ItemControl(Product product)
    {
        this.product = product;
        InitializeComponent();
        InitItem();
    }

    private Product product { get; }

    private void InitItem()
    {
        try
        {
            background.ImageSource = new BitmapImage(new Uri(product.MaxBg));
            logo.Source = new BitmapImage(new Uri(product.Logo));
            //title.Source = new BitmapImage(new Uri(product.Title));
            Title.Text = product.Title;
            Title.Foreground = product.Foreground;
            Describe.Text = product.Describe;
            Describe.Foreground = product.Foreground;
            MainGrid.Margin = new System.Windows.Thickness(product.Margin);
        }
        catch (Exception ex)
        {

        }

    }
}

public class Product
{
    public string Code { get; set; }
    public string Title { get; set; }
    public string Logo { get; set; }
    public string MaxBg { get; set; }
    public string MinBg { get; set; }
    public int Margin { get; set; } = 2;
    public string Describe { get; set; }
    public Brush Foreground { get; set; }
}