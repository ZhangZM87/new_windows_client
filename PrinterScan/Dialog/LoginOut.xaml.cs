using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CustomControlLibrary.Library;
using PrinterScan.Library;
using PrinterScan.Properties;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace PrinterScan.Dialog;

/// <summary>
///     LoginOut.xaml 的交互逻辑
/// </summary>
public partial class LoginOut : IDisposable
{
    private readonly List<int> NumbersArray = new() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
    private string password;


    public LoginOut()
    {
        InitializeComponent();
        GenerateNumberButtons();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler Quit;

    private void GenerateNumberButtons()
    {
        var customBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f7f7f7"));
        foreach (var number in NumbersArray)
        {
            var button = new Button
            {
                Content = number.ToString(),
                Width = 190,
                Height = 80,
                Margin = new Thickness(5),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                FontSize = 40,
                Background = customBrush
            };
            button.Click += (sender, e) => { BtnClick(number.ToString()); };
            numberGrid.Children.Add(button);
        }

       
        var button1 = new Button
        {
            Content = LangHelper.GetLocalizedString("backspace"),
            Width = 200,
            Height = 70,
            Margin = new Thickness(5),
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 40,
            Background = customBrush
        };
     
        button1.Click += Button1_Click;
        numberGrid.Children.Add(button1);

        var button2 = new Button
        {
            Content = LangHelper.GetLocalizedString("Confirm"),
            Width = 200,
            Height = 70,
            Margin = new Thickness(5),
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 40,
            Background = customBrush
        };
        button2.Click += Button2_Click;
        numberGrid.Children.Add(button2);

    }

    private void Button2_Click(object sender, RoutedEventArgs e)
    {
        var pwd = Settings.Default.Password;
        pwd = string.IsNullOrEmpty(pwd) ? "888" : pwd;
        if (password == pwd)
        {
            Pword.Text = "";
            Quit?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            MessageBox.Show(LangHelper.GetLocalizedString("password_is_incorrect_please_re_enter"));
        }

    }

    private void Button1_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(password))
        {
            Pword.Text = Pword.Text.Substring(0, password.Length - 1);
            password = password.Substring(0, password.Length - 1);
        }

    }

    private void BtnClick(string str)
    {
        Pword.Text += "*";
        password += str;
    }

    private void ClosePopup(object sender, MouseButtonEventArgs e)
    {
        Pword.Text = "";
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    ~LoginOut()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose();
    }
}