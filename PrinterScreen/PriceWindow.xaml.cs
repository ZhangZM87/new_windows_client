using log4net;
using Newtonsoft.Json;
using PrinterScreen.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace PrinterScreen
{
    /// <summary>
    ///     PriceWindow.xaml 的交互逻辑
    /// </summary>
    public partial class PriceWindow : Window
    {
        private readonly ILog log = LogManager.GetLogger(typeof(MainWindow));

        public PriceWindow()
        {
            InitializeComponent();
            InitPrice();
            Topmost = true;
        }

        private void GoHome(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void InitPrice()
        {
            if (MainWindow.VerticalScreen)
            {
                WaterfallPanelGroup.Groups = 1;
            }
            WindowState = WindowState.Maximized;
            //代码在这
            Height = SystemParameters.MaximizedPrimaryScreenHeight;
            Width = SystemParameters.MaximizedPrimaryScreenWidth;
            var price = Settings.Default.Price;
            await Task.Run(() => setCountdown());
            if (price == null)
            {
                GetPrice();
            }
            else
            {
                var priceDto = JsonConvert.DeserializeObject<PriceDTO>(price);
                FormatPriceTable(priceDto);
            }
        }

        private async void setCountdown()
        {
            try
            {
                var i = 30;
                while (i > 0)
                {
                    Dispatcher.Invoke(() => { countdown.Text = $"{i}秒"; });
                    i--;
                    await Task.Delay(1000);
                }

                Dispatcher.Invoke(() => { Close(); });
            }
            catch
            {
            }
        }

        private async void GetPrice()
        {
            var url = $"/{Properties.Settings.Default.API_Route}/windows/price";
            var deviceId = Settings.Default.DeviceId;
            var postData = new { device_id = deviceId };
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<PriceDTO>>(url, postData);
                if (result.code == 200)
                {
                    var price = result.data;
                    Settings.Default.Price = JsonConvert.SerializeObject(price);
                    Settings.Default.Save();
                    FormatPriceTable(price);
                }
            }
            catch (Exception ex)
            {
                log.Error("GetPrice", ex);
            }
        }


        private List<string> GetCapacitys()
        {
            var capacity = MainWindow._deviceInfo?.Capacity;
            var paperKeys = new List<string>();
            if (capacity is null)
            {
                return paperKeys;
            }
            // 检查是否包含 a3 和 a4
            bool hasA4 = capacity.Contains("a4");
            bool hasA3 = capacity.Contains("a3");

            // 获取颜色选项（black/color）
            var colors = capacity.Intersect(new[] { "black", "color" }).ToList();

            // 获取打印方式（one/double）
            var sides = capacity.Intersect(new[] { "one", "double" }).ToList();

            // 生成 a4 的组合
            if (hasA4)
            {
                foreach (var color in colors)
                {
                    foreach (var side in sides)
                    {
                        paperKeys.Add($"a4_{color}_{side}");
                    }
                }
            }

            // 生成 a3 的组合（如果存在）
            if (hasA3)
            {
                foreach (var color in colors)
                {
                    foreach (var side in sides)
                    {
                        paperKeys.Add($"a3_{color}_{side}");
                    }
                }
            }

            return paperKeys;
        }

        private void FormatPriceTable(PriceDTO priceDto)
        {

            var list = GetCapacitys();
            var copyPaper = priceDto.copy_paper.Where(x =>
            {
                //a4_black_one
                //a4_black_double
                //a4_color_one
                //a4_color_double
                //a3_black_one
                //a3_black_double
                //a3_color_one
                //a3_color_double
                foreach (var item in list)
                {
                    if (item == x.Key)
                    {
                        return true;
                    }
                }

                return false;
            }
            ).ToDictionary((x) => x.Key, x => x.Value);
            FormatPriceTable(copyPaper, "");
            var scanDocument = priceDto.scan_document.Where(x =>
            {
                //a4_black_one
                //a4_black_double
                //a4_color_one
                //a4_color_double
                //a3_black_one
                //a3_black_double
                //a3_color_one
                //a3_color_double
                foreach (var item in list)
                {
                    if (item == x.Key)
                    {
                        return true;
                    }
                }

                return false;
            }
            ).ToDictionary((x) => x.Key, x => x.Value);
            FormatPriceTable(scanDocument, "scan");
        }

        private void FormatPriceTable(Dictionary<string, List<PriceConfig>> list, string prefix)
        {
            try
            {
                foreach (var kvp in list)
                {
                    var key = kvp.Key;
                    var name = prefix == "" ? key : prefix + "_" + key;
                    var priceConfigs = kvp.Value;
                    var text = "";
                    foreach (var priceConfig in priceConfigs)
                        text += $"> {priceConfig.Number}页 ￥{priceConfig.Price}/页{Environment.NewLine}";
                    var ctr = FindName(name);
                    if (ctr is TextBlock textBlock)
                    {
                        textBlock.Visibility = Visibility.Visible;
                        textBlock.Text = text.TrimEnd();
                    }
                    var panelName = name.Replace("black_", "").Replace("color", "") + "_panel";
                    var panel = FindName(panelName);
                    if (panel is StackPanel stackPanel)
                    {
                        stackPanel.Visibility = Visibility.Visible;
                    }
                }
            }
            catch
            {
            }
        }
    }
}