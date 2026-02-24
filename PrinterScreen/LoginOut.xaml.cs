using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using PrinterScreen.Properties;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace PrinterScreen
{
    /// <summary>
    ///     LoginOut.xaml 的交互逻辑
    /// </summary>
    public partial class LoginOut : IDisposable
    {
        private readonly List<int> NumbersArray = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
        private string password;
        private readonly List<string> SetBtns = new List<string> { "退格", "确定" };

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
            foreach (var number in NumbersArray)
            {
                var customBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f7f7f7"));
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

            for (var i = 0; i < SetBtns.Count; i++)
            {
                var index = i;
                var customBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f7f7f7"));
                var button = new Button
                {
                    Content = SetBtns[i],
                    Width = 200,
                    Height = 70,
                    Margin = new Thickness(5),
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontSize = 40,
                    Background = customBrush
                };
                button.Click += (sender, e) => { BtnClick(SetBtns[index]); };
                numberGrid.Children.Add(button);
            }
        }

        private void BtnClick(string str)
        {
            var data = Settings.Default.DeviceInfo;
            var pwd = Settings.Default.Password;
            pwd = string.IsNullOrEmpty(pwd) ? "888" : pwd.Trim();
            switch (str)
            {
                case "退格":
                    if (!string.IsNullOrEmpty(password))
                    {
                        Pword.Text = Pword.Text.Substring(0, password.Length - 1);
                        password = password.Substring(0, password.Length - 1);
                    }

                    break;
                case "确定":
                    if (password == pwd)
                    {
                        Pword.Text = "";
                        Quit?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        MessageBox.Show("密码错误，请重新输入");
                    }

                    break;
                default:
                    Pword.Text += "*";
                    password += str;
                    break;
            }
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
}