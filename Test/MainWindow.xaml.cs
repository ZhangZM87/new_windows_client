using CustomControlLibrary.View.Controls;
using CustomControlLibrary.View.Dialogs;
using HandyControl.Controls;
using HandyControl.Tools;
using HandyControl.Tools.Extension;
using log4net;
using Saraff.Tiff;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Test.Printer;
using ComboBox = System.Windows.Controls.ComboBox;
//using Test.Printer;
using Window = System.Windows.Window;

namespace Test;

/// <summary>
///     MainWindow.xaml 的交互逻辑
/// </summary>
public partial class MainWindow : Window
{
    private readonly ILog log = LogManager.GetLogger(typeof(MainWindow));


    public MainWindow()
    {
        InitializeComponent();


        //var icCard = new IcCard();
        //icCard.GetBalance();


        Console.WriteLine();

        //var service = new TencentCloudService();

        //service.TestSend();
        //Task.Run(async () =>
        //{
        //    var faceRecognition = new FaceRecognition();

        //    //await Task.Delay(1000);
        //    //faceRecognition.DeleteAllUser();
        //    await Task.Delay(5000);
        //    faceRecognition.SetAutoRecognition();

        //    await Task.Delay(-1);
        //    //faceRecognition.SetExportPicture();

        //    //while (true)
        //    //{
        //    //    await Task.Delay(5000);
        //    //    faceRecognition.Register();
        //    //    await Task.Delay(15000);
        //    //    faceRecognition.ToImage();
        //    //}
        //    //faceRecognition.ExportPicture();
        //});

        //faceRecognition.ExportPicture();



        //this.Loaded += MainWindow_Loaded;

        //        string[] images = [
        //            //@"C:\Users\MC\Desktop\test1.jpg",
        //            @"C:\Users\MC\Desktop\test6.jpeg"
        //            //@"C:\Users\MC\Desktop\test2.jpg"
        ////,@"C:\Users\MC\Desktop\test3.jpg"
        //];
        //        ImageUtil.CreateA4Composition(images, 143, 105, @"C:\Users\MC\Desktop\test4.jpg");


        //Task.Run(() =>
        //{
        //    var printerName = "Brother DCP-T820DW Printer";

        //    PrinterWindowUtil.OpenPrinterQueue(printerName);
        //    string pcName = Environment.MachineName;
        //    var windowTitle = $"{pcName} 上的 {printerName}";
        //    var windows = new List<(IntPtr hWnd, string Title)>();

        //    // 定义一个回调方法，添加可见窗口及其标题
        //    bool Callback(IntPtr hWnd, IntPtr lParam)
        //    {
        //        int length = Win32Api.GetWindowTextLength(hWnd);
        //        if (length > 0)
        //        {
        //            var builder = new StringBuilder(length + 1);
        //            Win32Api.GetWindowText(hWnd, builder, builder.Capacity);
        //            windows.Add((hWnd, builder.ToString()));
        //        }
        //        return true; // 返回 true 继续枚举下一个窗口
        //    }

        //    Win32Api.EnumWindows(Callback, IntPtr.Zero);

        //    var findWindow = Win32Api.FindWindow(null, windowTitle);
        //});

        #region Ip 获取

        //Task.Run(async () =>
        //    {
        //        var stopwatch = new Stopwatch();
        //        while (true)
        //        {
        //            stopwatch.Restart();
        //            stopwatch.Start();
        //            // 平均运行时间6秒
        //            var ip = PrinterIp.GetIpAddressByPrintName("Canon GX4000 series");
        //            stopwatch.Stop();
        //            Console.WriteLine($"运行时间{stopwatch.ElapsedMilliseconds}");
        //            await Task.Delay(500);
        //        }
        //    });

        #endregion


        // 使用 printui.dll 打开打印机属性窗口
        //var printerName = "Canon GX4000 series";
        //Process.Start("rundll32.exe", $"printui.dll,PrintUIEntry /p /n \"{printerName}\" /m \"Maintenance\"");
        //Process.Start("rundll32.exe", $"printui.dll,PrintUIEntry /p /n \"{printerName}\" /m \"维护\"");

        //var fileDownloader = new FileDownloader(new HttpClient());
        //_ = fileDownloader.DownloadFileAsync(
        //    "https://pcdayin.jingdayin.cn/api/uploadfile/20241016/705045020191629312.zip",
        //    @"fC:\\Users\\MC\\Desktop\\test.zip");

        //ImageUtil.AddShadowAndCombineOnA4(
        //    @"C:\Users\MC\Desktop\17276018078981ff2f.bmp",
        //    @"C:\Users\MC\Desktop\17276018078981ff2.bmp",
        //    @"C:\Users\MC\Desktop\id_card_background.png",
        //    "C:\\Users\\MC\\Desktop\\test3.jpg", 1000
        //);
        //var image1 = @"C:\Users\Administrator\Desktop\test5.jpg";
        //var image2 = @"C:\Users\Administrator\Desktop\17276018078981ff2f.jpg";
        //var image3 = @"C:\Users\Administrator\Desktop\id_card_rounded_gradient_background.png";
        //var image4 = @"C:\Users\Administrator\Desktop\tset6.png";

        //var bitmap = ImageUtil.OverlayImages(image1, image3, 5, 5);
        //ImageUtil.DrawBlackBorders(image1).Save("C:\\Users\\Administrator\\Desktop\\test8.jpg"); ;
        //bitmap.Save(image4);
        //ImageUtil.InertLine(@"C:\Users\MC\Desktop\1727252163940.bmp", "C:\\Users\\MC\\Desktop\\test1.jpg",60*3);
        //ImageUtil.CreateIDCardSizeImage("C:\\Users\\MC\\Desktop\\test1.jpg", "C:\\Users\\MC\\Desktop\\test2.jpg");
        //var domian = ParseIpToDomain.ResolveIpToDomain("36.153.16.18");
        //WaitOrderListener.StartListening(true);
        //var listener = new AllAddPrintJobListener(LocalPrintUtil.LocalPrints());
        //listener.StartListener();

        #region 打印pdf文件测试

        //  ok
        //new PrinterPdf().DefaultPdf(@"C:\无人自助打印\Downloads\20240826\686561144745193472.pdf");

        //new PrinterPdf().DefaultPdfPrint(@"C:\无人自助打印\Downloads\20240826\686561144745193472.pdf");

        #endregion

        #region 获取所有打印机名称-->ip

        //DnsServiceDiscovery.GetPrinterIPsAsync();
        //Printer.Naps2.Ip();

        //var enumPorts = Class1.GetPortNames();

        //var printerNamesAndIpAddresses = PrinterAddress.GetPrinterNamesAndIPAddresses();
        //foreach (var item in printerNamesAndIpAddresses)
        //{
        //    Debug.WriteLine($"printerName{item.Key},printerIp{item.Value}");
        //}

        #endregion

        #region 获取打印失败状态

        //var bitmapImage = new BitmapImage(new Uri("http://ccdn.jingdayin.cn/terminal/print_fail.png"));
        //pictureBox.Source = bitmapImage;
        //State.Text = "打印失败";
        //State.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF7F7F"));
        //Console.WriteLine(bitmapImage);

        #endregion
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {


    }

    private void MainForm_Load(object sender, RoutedEventArgs e)
    {
        var tipPopup = new QrSaveDialog();
        var dialog = HandyControl.Controls.Dialog.Show(tipPopup);

        //scanner = new TwainScanner();
        //scanner.ScanFileEnd += Scanner_ScanFileEnd;
        //scanner.ScannerEnd += Scanner_ScannerEnd;
    }

    //private void PrintNet()
    //{

    //    PrinterInfo printerInfo = PdfPrinterInfo.GetPrinterInfo("Brother DCP-T820DW");
    //    MessageBox.Show(JsonConvert.SerializeObject(printerInfo));

    //    string basedirectory = AppDomain.CurrentDomain.BaseDirectory;
    //    string pdffile = Path.Combine(basedirectory, "test1.pdf");
    //    var pdfPrint = new PdfPrint("", "");
    //    PdfPrinterInfo.SetPrinterSetting(pdfPrint, new PrinterSetting());
    //    PdfPrint.TaskStatus result = pdfPrint.Print(pdffile, "", "12345656788");

    //    if (result == PdfPrint.TaskStatus.const_0)
    //        MessageBox.Show("Done successfully.");
    //    else
    //        MessageBox.Show("Error. " + PdfPrinterInfo.DecodeStatusCode(result));
    //}

    //private void PrintImage()
    //{
    //    // 假设传入的图片路径是 args[0]
    //    string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
    //    string imagePath = Path.Combine(baseDirectory, "test_00.jpg");
    //    PrintDocument pd = new PrintDocument();
    //    pd.PrinterSettings.PrinterName = "Brother DCP-T820DW";
    //    pd.OriginAtMargins = true;
    //    pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
    //    pd.PrintPage += (sender, e) => PrintImage(sender, e, imagePath);
    //    // 开始打印
    //    pd.Print();
    //}

    //static void PrintImage(object sender, PrintPageEventArgs e, string imagePath)
    //{
    //    // 加载本地图片
    //    Bitmap bitmap = new Bitmap(imagePath);

    //    // 获取打印机的 DPI
    //    int widthDPI = (int)e.Graphics.DpiX;
    //    int heightDPI = (int)e.Graphics.DpiY;
    //    e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
    //    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
    //    MessageBox.Show($"widthDPI:{widthDPI};heightDPI:{heightDPI}");
    //    // 将图片大小转换为打印机的像素
    //    int actualWidth = bitmap.Width * widthDPI / 100;
    //    int actualHeight = bitmap.Height * heightDPI / 100;
    //    MessageBox.Show($"actualWidth:{actualWidth};actualHeight:{actualHeight}");
    //    // 绘制图片到打印文档
    //    e.Graphics.DrawImage(bitmap, new Rectangle(0, 0, 600, 400), new Rectangle(0, 0, bitmap.Width, bitmap.Height), GraphicsUnit.Pixel);
    //}

    //private void ConverPdf()
    //{
    //    // 获取默认打印机
    //    PrinterSettings printerSettings = new PrinterSettings();
    //    printerSettings.PrinterName = "Brother DCP-T820DW";
    //    // 获取打印机的水平和垂直分辨率
    //    int widthDPI = printerSettings.DefaultPageSettings.PrinterResolution.X;
    //    int heightDPI = printerSettings.DefaultPageSettings.PrinterResolution.Y;
    //    MessageBox.Show($"widthDPI:{widthDPI}; heightDPI: {heightDPI}");
    //    // 读取图片文件
    //    string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
    //    string imagePath = Path.Combine(baseDirectory, "test_00.jpg");
    //    Bitmap bitmap = (Bitmap)Image.FromFile(imagePath);
    //    int actualWidth = bitmap.Width * widthDPI / 100;
    //    int actualHeight = bitmap.Height * heightDPI / 100;
    //    // 创建 PDF 文档
    //    PdfSharp.Pdf.PdfDocument document = new PdfSharp.Pdf.PdfDocument();
    //    PdfPage page = document.AddPage();
    //    MessageBox.Show($"width:{actualWidth}; height: {actualHeight}");
    //    // 设置页面大小为图片大小
    //    page.Width = XUnit.FromMillimeter(actualWidth);
    //    page.Height = XUnit.FromMillimeter(actualWidth);

    //    // 在页面上绘制图片
    //    XGraphics gfx = XGraphics.FromPdfPage(page);
    //    XImage image = XImage.FromFile(imagePath);
    //    gfx.DrawImage(image, 0, 0, page.Width.Value, page.Height.Value);

    //    // 保存 PDF 文件
    //    string pdfPath = Path.Combine(baseDirectory, "output.pdf");
    //    document.Save(pdfPath);
    //}

    //// 打印pdf
    //private bool PrintPdf()
    //{
    //    string basedirectory = AppDomain.CurrentDomain.BaseDirectory;
    //    string pdffile = Path.Combine(basedirectory, "test1.pdf");
    //    string fullPath = System.IO.Path.GetFullPath(pdffile);
    //    using (PdfiumPrinter.PdfDocument document = PdfiumPrinter.PdfDocument.Load(fullPath))
    //    {
    //        var printDocument = document.CreatePrintDocument();
    //        printDocument.PrinterSettings = GetPrinterSettings();
    //        printDocument.Print();
    //    }
    //    return true;
    //}

    //private PrinterSettings GetPrinterSettings()
    //{
    //    var printerSettings = new PrinterSettings();
    //    printerSettings.PrinterName = "Brother DCP-T820DW";
    //    printerSettings.Duplex = Duplex.Simplex;
    //    printerSettings.FromPage = 1;
    //    printerSettings.ToPage = 1;
    //    printerSettings.Copies = 1;
    //    return printerSettings;
    //}
    private void ComboBox_Loaded(object sender, RoutedEventArgs e)
    {

    }

    private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox comboBox)
        {
            var lang = comboBox.SelectedValue.ToString();
            ConfigHelper.Instance.SetLang(lang);
        }

    }


    private void Button_Click(object sender, RoutedEventArgs e)
    {
        try
        {
    
            MessageManage.Warning("点击了测试", "MainMessageToken");

        }
        catch (Exception ex)
        {
            
        }
    }

    private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
    {
       MessageManage.Clear();
    }
}

public class Source
{
    public const string x86Aux = "Saraff.Twain.Aux_x86.exe";
    public const string msilAux = "Saraff.Twain.Aux_MSIL.exe";

    public static readonly DependencyProperty CurrentProperty;

    static Source()
    {
        CurrentProperty = DependencyProperty.RegisterAttached(
            "Current",
            typeof(Source),
            typeof(Source),
            new FrameworkPropertyMetadata(
                null,
                FrameworkPropertyMetadataOptions.AffectsRender
                | FrameworkPropertyMetadataOptions.AffectsMeasure
            )
        );
    }

    public string Visual => ToString();

    public int Id { get; set; }

    public string ExecFileName => !IsX64Platform && !IsTwain2 ? x86Aux : msilAux;

    public string Name { get; set; }

    public bool IsX64Platform { get; set; }
    public bool IsTwain2 { get; set; }
    public bool IsDefault { get; set; }

    public override bool Equals(object obj)
    {
        for (var _val = obj as Source; _val != null;)
            return _val.IsX64Platform == IsX64Platform
                   && _val.IsTwain2 == IsTwain2
                   && _val.Id == Id;
        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public override string ToString()
    {
        return string.Format(
            "[{0}.x; {1}]: {2}",
            IsTwain2 ? "2" : "1",
            IsX64Platform ? "x64" : "x86",
            Name
        );
    }
}

public sealed class TiffMemXfer
{
    public static TiffMemXfer Current { get; private set; }

    public TiffHandle Handle { get; set; }

    public TiffWriter Writer { get; private set; }

    public List<TiffHandle> Strips { get; private set; }

    public List<uint> StripByteCounts { get; private set; }

    public ushort[] ColorMap { get; set; }

    public static void Create(int bufferSize)
    {
        Current = new TiffMemXfer
        {
            Writer = TiffWriter.Create(
                File.Create(
                    string.Format(
                        "MemXferTransfer_{0}.tif",
                        DateTime.Now.ToString("yyyyMMddHHmmss")
                    ),
                    bufferSize
                )
            ),
            Strips = new List<TiffHandle>(),
            StripByteCounts = new List<uint>()
        };
        Current.Handle = Current.Writer.WriteHeader();
    }

    public static void Dispose()
    {
        if (Current != null) Current = null;
    }
}

public sealed class MemFileXfer
{
    public static MemFileXfer Current { get; private set; }

    public BinaryWriter Writer { get; private set; }

    public static void Create(int bufferSize, string ext)
    {
        if (Current != null && Current.Writer != null) Current.Writer.BaseStream.Dispose();
        Current = new MemFileXfer
        {
            Writer = new BinaryWriter(
                File.Create(
                    string.Format(
                        "MemFileXferTransfer_{0}.{1}",
                        DateTime.Now.ToString("yyyyMMddHHmmss"),
                        ext
                    ),
                    bufferSize
                )
            )
        };
    }

    public static void Dispose()
    {
        if (Current == null) Current = null;
    }
}