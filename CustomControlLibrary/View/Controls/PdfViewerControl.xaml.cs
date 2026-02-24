using PdfiumViewer;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Shapes;

namespace CustomControlLibrary.View.Controls;

/// <summary>
///     PdfViewerControl.xaml 的交互逻辑
/// </summary>
public partial class PdfViewerControl
{
    private readonly PdfViewer _pdfViewer;
    private string _filePath;
    public PdfViewerControl()
    {
        InitializeComponent();
        _pdfViewer = new PdfViewer();
        _pdfViewer.ShowToolbar = false;
        _pdfViewer.Dock = DockStyle.Fill;
        _pdfViewer.ZoomMode = PdfViewerZoomMode.FitWidth;
        // 计算缩放比例，使得页面宽度适应控件的宽度
        WindowsFormsHost.Child = _pdfViewer;
    }


    public void LoadPdf(string path)
    {
        if (!File.Exists(path))
            return;
        try
        {
            _filePath = path;
            using var fileStream = new FileStream(path, FileMode.Open);
            // 创建一个内存流
            var memoryStream = new MemoryStream();
            fileStream.CopyTo(memoryStream);
            memoryStream.Seek(0, SeekOrigin.Begin);
            var document = PdfDocument.Load(memoryStream);
            _pdfViewer.Document = document;
        }
        catch (Exception e)
        {
            Debug.WriteLine(e);
        }
    }


}