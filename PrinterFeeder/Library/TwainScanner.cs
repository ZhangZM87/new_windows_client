using log4net;
using PrinterFeeder.Properties;
using Saraff.Tiff;
using Saraff.Twain;
using Scaner;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using System.Windows;
using static Saraff.Twain.Twain32;

namespace PrinterFeeder.Library;

internal class TwainScanner
    //: IScan
//, IDisposable
{
    private static readonly ILog log = LogManager.GetLogger(typeof(TwainScanner));

    private readonly Dictionary<TwCap, object> _capSetting = new()
    {
        { TwCap.XResolution, null },
        { TwCap.YResolution, null },
        { TwCap.IPixelType, null },
        { TwCap.IXferMech, null },
        //{TwCap.SupportedSizes,null},
        { TwCap.ImageFileFormat, null },
        { TwCap.FeederEnabled, null },
        { TwCap.FeederLoaded, null }
    };

    private readonly Dictionary<TwCap, Enumeration> _capValues = new()
    {
        { TwCap.XResolution, null },
        { TwCap.YResolution, null },
        { TwCap.IPixelType, null },
        { TwCap.IXferMech, null },
        { TwCap.ImageFileFormat, null },
        //{TwCap.SupportedSizes,null},
        { TwCap.FeederEnabled, null },
        { TwCap.FeederLoaded, null }
    };

    private Twain32 _twain;
    private int defaultSource;

    public event EventHandler<ScanEventArgs> ScanFileEnd;
    public event EventHandler ScannerEnd;
    public event EventHandler<ScannerFailEventArgs> ScannerFail;

    [HandleProcessCorruptedStateExceptions]
    public async Task<bool> StartConsoleScan(bool feederEnabled, bool pdf = false, bool isA3 = false)
    {
        try
        {
            log.Info($"StartConsoleScan:{feederEnabled}");
            _twain = new Twain32();

            _twain.OpenDSM();

            _twain.AcquireCompleted += _twain_AcquireCompleted;
            _twain.AcquireError += _twain_AcquireError;
            _twain.SetupFileXferEvent += _twain_SetupFileXferEvent;
            _twain.FileXferEvent += _twain_FileXferEvent;
            _twain.TwainStateChanged += twain_TwainStateChanged;
        
            _twain.ShowUI = false;
            //twain.CloseDataSource();
            var sourceIndex = Settings.Default.SourceIndex;
            var resolution = Settings.Default.Resolution;
            var XResolution = string.IsNullOrEmpty(resolution) ? 100f : float.Parse(resolution);
            log.Info($"XResolution:{XResolution}");
            var errMessage = string.Empty;

            if (!string.IsNullOrEmpty(sourceIndex))
            {
                if (int.TryParse(sourceIndex, out int index))
                {
                    _twain.SourceIndex = index;
                }
                else
                {
                    _twain.SourceIndex = 1;
                }
            }
            _twain.OpenDataSource();
            //  调整亮度
            try
            {
                //_twain.SetConstraintCap(TwCap.Brightness, 20);
                _twain.SetCap(TwCap.Brightness, (float)100);
            }
            catch (Exception ex)
            {
                log.Error($" StartConsoleScan 不支持亮度调整， ex{ex}");
            }


            log.Info($"TwCap.XResolution: {_twain.IsCapSupported(TwCap.XResolution)}");
            _twain.SetCap(TwCap.XResolution, XResolution);
            _twain.SetCap(TwCap.YResolution, XResolution);
            _twain.SetCap(TwCap.IPixelType, TwPixelType.RGB);
            _twain.SetCap(TwCap.IXferMech, TwSX.File);
            _twain.SetCap(TwCap.ImageFileFormat, TwFF.Bmp);
            _twain.Capabilities.Indicators.Set(false);
            _twain.Capabilities.XferCount.Set(-1);
            _twain.SetCap(TwCap.FeederEnabled, feederEnabled);




            // 开始扫描
            try
            {
                //if (feederEnabled)
                //{
                //    var feederLoaded = _twain.GetCap(TwCap.FeederLoaded).ToString();
                //    log.Info($"feederLoaded:{feederLoaded} GlobalScanStatus.IsScaning = {GlobalScanStatus.IsScaning}");
                //    if (feederLoaded == "False")
                //    {
                //        log.Info(":扫描失败，请检查输搞器中是否放入纸张");
                //        //Application.Current.Dispatcher.Invoke(() =>
                //        //{
                //        //    if (Application.Current.MainWindow != null)
                //        //        Application.Current.MainWindow.Topmost = true;
                //        //    Growl.Warning("扫描失败，请检查输搞器中是否放入纸张");
                //        //});
                //        errMessage = "扫描失败，请检查输搞器中是否放入纸张";
                //        log.Error(errMessage);
                //        ScannerFail?.Invoke(this, new ScannerFailEventArgs(errMessage));
                //        //_twain.CloseDataSource();
                //        //_twain.CloseDSM();
                //        return false;
                //    }
                //}

                _twain.Acquire();
            }
            catch (TwainException ex)
            {
                log.Info($"扫描错误: {ex.Message}");
            }
            catch (Exception ex)
            {
                log.Info($"一般错误: {ex.Message}");
            }
            finally
            {
                log.Info("ImageCount:" + _twain.ImageCount + "");
                // 关闭数据源
                _twain.CloseDataSource();
                _twain.CloseDSM();
            }

            return true;
        }
        catch (TwainException ex)
        {
            ScannerFail?.Invoke(this, new ScannerFailEventArgs($"扫描仪连接异常，请检查机器状态 {ex} "));
            //Growl.Warning("扫描仪连接异常，请检查机器状态");
            log.Error($"扫描仪连接异常，请检查机器状态 {ex} ");
            return false;
        }
        catch (Exception ex)
        {
            ScannerFail?.Invoke(this, new ScannerFailEventArgs(ex.Message));
            log.Error("StartConsoleScan", ex);
            return false;
        }
    }

    public Task<bool> StopConsoleScan()
    {
        // 关闭数据源
        _twain?.CloseDataSource();
        _twain?.CloseDSM();
        return Task.FromResult(true);
    }

    public bool Scaning()
    {
        return false;
    }

    public void InitTwain()
    {
        _twain = new Twain32();
        _twain.OpenDSM();
        _twain.AcquireCompleted += _twain_AcquireCompleted;
        _twain.AcquireError += _twain_AcquireError;
        _twain.TwainStateChanged += twain_TwainStateChanged;
        _twain.EndXfer += _twain_EndXfer;
        //this._twain.XferDone += new System.EventHandler<Saraff.Twain.Twain32.XferDoneEventArgs>(this._twain_XferDone);
        //this._twain.SetupMemXferEvent += new System.EventHandler<Saraff.Twain.Twain32.SetupMemXferEventArgs>(this._twain_SetupMemXferEvent);
        //this._twain.MemXferEvent += new System.EventHandler<Saraff.Twain.Twain32.MemXferEventArgs>(this._twain_MemXferEvent);
        _twain.SetupFileXferEvent += _twain_SetupFileXferEvent;
        _twain.FileXferEvent += _twain_FileXferEvent;
        //this._twain.DeviceEvent += new System.EventHandler<Saraff.Twain.Twain32.DeviceEventEventArgs>(this._twain_DeviceEvent);
        InitSetting();
    }

    public async void InitSetting()
    {
        //_twain.SelectSource();
        var _sources = await Task.Run(GetSourcesCore);
        for (var j = 0; j < _sources.Count; j++)
        {
            log.Info(
                $"Source Name: {_sources[j].Name};Source ID: {_sources[j].Id};Is 64-bit Platform: {_sources[j].IsX64Platform};Is Twain2 Supported: {_sources[j].IsTwain2};Is Default: {_sources[j].IsDefault}");
            if (_sources[j].IsDefault && GetCapsCore(_sources[j]))
            {
                defaultSource = j;
                log.Info($"defaultSource:{defaultSource}");
                for (var i = 0; i < _capValues[TwCap.XResolution].Count; i++)
                    //log.Info($"XResolution：{_capValues[TwCap.XResolution][i].ToString()}");
                    if (_capValues[TwCap.XResolution][i].ToString() == "300")
                    {
                        _capSetting[TwCap.XResolution] = _capValues[TwCap.XResolution][i];
                        break;
                    }
                    else if (_capValues[TwCap.XResolution][i].ToString() == "200")
                    {
                        _capSetting[TwCap.XResolution] = _capValues[TwCap.XResolution][i];
                        break;
                    }
                    else if (_capValues[TwCap.XResolution][i].ToString() == "100")
                    {
                        _capSetting[TwCap.XResolution] = _capValues[TwCap.XResolution][i];
                        break;
                    }
                    else
                    {
                        _capSetting[TwCap.XResolution] = _capValues[TwCap.XResolution][i];
                    }

                for (var i = 0; i < _capValues[TwCap.YResolution].Count; i++)
                    // log.Info($"YResolution：{_capValues[TwCap.YResolution][i].ToString()}");
                    if (_capValues[TwCap.YResolution][i].ToString() == "300")
                    {
                        _capSetting[TwCap.YResolution] = _capValues[TwCap.YResolution][i];
                        break;
                    }
                    else if (_capValues[TwCap.YResolution][i].ToString() == "200")
                    {
                        _capSetting[TwCap.YResolution] = _capValues[TwCap.YResolution][i];
                        break;
                    }
                    else if (_capValues[TwCap.YResolution][i].ToString() == "100")
                    {
                        _capSetting[TwCap.YResolution] = _capValues[TwCap.YResolution][i];
                        break;
                    }
                    else
                    {
                        _capSetting[TwCap.YResolution] = _capValues[TwCap.YResolution][i];
                    }

                for (var i = 0; i < _capValues[TwCap.IPixelType].Count; i++)
                    if (_capValues[TwCap.IPixelType][i].ToString() == "RGB")
                        _capSetting[TwCap.IPixelType] = _capValues[TwCap.IPixelType][i];
                // log.Info($"IPixelType：{_capValues[TwCap.IPixelType][i].ToString()}");
                for (var i = 0; i < _capValues[TwCap.IXferMech].Count; i++)
                {
                    if (_capValues[TwCap.IXferMech][i].ToString() == "File")
                        _capSetting[TwCap.IXferMech] = _capValues[TwCap.IXferMech][i];
                    log.Info($"IXferMech：{_capValues[TwCap.IXferMech][i]}");
                }

                //MessageBox.Show(_capValues[TwCap.ImageFileFormat].Count.ToString());

                for (var i = 0; i < _capValues[TwCap.ImageFileFormat].Count; i++)
                    if (_capValues[TwCap.ImageFileFormat][i].ToString() == "Bmp")
                        _capSetting[TwCap.ImageFileFormat] = _capValues[TwCap.ImageFileFormat][i];
                // log.Info($"ImageFileFormat：{_capValues[TwCap.ImageFileFormat][i].ToString()}");
                //for (int i = 0; i < _capValues[TwCap.SupportedSizes].Count; i++)
                //{
                //    if (_capValues[TwCap.SupportedSizes][i].ToString().Contains("A4"))
                //    {
                //        _capSetting[TwCap.SupportedSizes] = _capValues[TwCap.SupportedSizes][i];
                //    }
                //    log.Info($"SupportedSizes：{_capValues[TwCap.SupportedSizes][i].ToString()}");
                //}
                _capSetting[TwCap.FeederEnabled] = false;
                if (_capValues[TwCap.FeederEnabled] != null)
                    for (var i = 0; i < _capValues[TwCap.FeederEnabled].Count; i++)
                    {
                        log.Info($"FeederEnabled：{_capValues[TwCap.FeederEnabled][i]}");
                        _capSetting[TwCap.FeederEnabled] = _capValues[TwCap.FeederEnabled][i];
                    }

                if (_capValues[TwCap.FeederLoaded] != null)
                    for (var i = 0; i < _capValues[TwCap.FeederLoaded].Count; i++)
                        log.Info($"FeederLoaded：{_capValues[TwCap.FeederLoaded][i]}");
            }
        }
    }

    //feederEnabled=false 单页面扫描
    //feederEnabled=true 输稿器扫描
    public void StartScan(bool feederEnabled)
    {
        log.Info($"StartScan:{feederEnabled}");
        try
        {
            _twain.ShowUI = false;
            _twain.CloseDataSource();
            _twain.SourceIndex = defaultSource;
            _twain.OpenDataSource();

            log.Info($"_capSetting[TwCap.XResolution]:{_capSetting[TwCap.XResolution]}");
            log.Info($"_capSetting[TwCap.YResolution]:{_capSetting[TwCap.YResolution]}");
            log.Info($"_capSetting[TwCap.IPixelType]:{_capSetting[TwCap.IPixelType]}");
            log.Info($"_capSetting[TwCap.IXferMech]:{_capSetting[TwCap.IXferMech]}");
            log.Info($"_capSetting[TwCap.ImageFileFormat]:{_capSetting[TwCap.ImageFileFormat]}");

            _twain.SetCap(TwCap.XResolution, _capSetting[TwCap.XResolution]);
            _twain.SetCap(TwCap.YResolution, _capSetting[TwCap.YResolution]);
            _twain.SetCap(TwCap.IPixelType, _capSetting[TwCap.IPixelType]);
            _twain.SetCap(TwCap.IXferMech, _capSetting[TwCap.IXferMech]);
            _twain.SetCap(TwCap.ImageFileFormat, _capSetting[TwCap.ImageFileFormat]);
            _twain.Capabilities.Indicators.Set(false);
            _twain.Capabilities.XferCount.Set(-1);
            // 设置自动文档供稿器（ADF）模式
            _twain.SetCap(TwCap.FeederEnabled, feederEnabled);
            //_twain.SetCap(TwCap.DuplexEnabled, true);
            // 开始扫描
            _twain.Acquire();
            log.Info("ImageCount:" + _twain.ImageCount + "");
            // 关闭数据源
            _twain.CloseDataSource();
        }
        catch (Exception ex)
        {
            log.Error("StartScan", ex);
        }
    }

    private Collection<Source> GetSourcesCore()
    {
        var _result = new Collection<Source>();
        for (var i = 0; i < _twain.SourcesCount; i++)
            _result.Add(new Source
            {
                Id = i,
                Name = _twain.GetSourceProductName(i),
                IsX64Platform = false,
                IsTwain2 = _twain.IsTwain2Supported,
                IsDefault = _twain.SourceIndex == i
            });
        return _result;
    }

    private bool GetCapsCore(Source source)
    {
        try
        {
            _twain.CloseDataSource();
            _twain.SourceIndex = source.Id;
            _twain.OpenDataSource();
            // this._capValues[TwCap.SupportedSizes] = twain.Capabilities.SupportedSizes.Get();
            _capValues[TwCap.XResolution] = _twain.Capabilities.XResolution.Get();
            _capValues[TwCap.YResolution] = _twain.Capabilities.YResolution.Get();
            _capValues[TwCap.IPixelType] = _twain.Capabilities.PixelType.Get();
            _capValues[TwCap.IXferMech] = _twain.Capabilities.XferMech.Get();
            _capValues[TwCap.ImageFileFormat] = _twain.Capabilities.ImageFileFormat.Get();
            if (_twain.Capabilities.FeederEnabled.IsSupported(TwQC.Get))
                _capValues[TwCap.FeederEnabled] = _twain.Capabilities.FeederEnabled.Get();
            if (_twain.Capabilities.FeederLoaded.IsSupported(TwQC.Get))
                _capValues[TwCap.FeederLoaded] = _twain.Capabilities.FeederLoaded.Get();
            _twain.CloseDataSource();
            return true;
        }
        catch (Exception ex)
        {
            log.Error(ex);
            return false;
        }
    }

    /// <summary>
    ///     Occurs when acquire completed.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _twain_AcquireCompleted(object sender, EventArgs e)
    {
        try
        {
            log.Info(" ScannerEnd?.Invoke(this, EventArgs.Empty);");
            ScannerEnd?.Invoke(this, EventArgs.Empty);
            //_twain.CloseDSM();
            //if(this._twain.ImageCount>0) {
            //    this.CurrentBitmap=this._twain.GetImage(0) as Bitmap;
            //}
            //if (TiffMemXfer.Current != null)
            //{
            //    try
            //    {
            //        TiffMemXfer.Current.Writer.BaseStream.Seek(0, SeekOrigin.Begin);
            //        Bitmap CurrentBitmap = Image.FromStream(TiffMemXfer.Current.Writer.BaseStream) as Bitmap;
            //        log.Info($"_twain_AcquireCompleted:CurrentBitmap：{CurrentBitmap}");
            //    }
            //    finally
            //    {
            //        TiffMemXfer.Dispose();
            //    }
            //}
            //if (MemFileXfer.Current != null)
            //{
            //    try
            //    {
            //        MemFileXfer.Current.Writer.BaseStream.Seek(0, SeekOrigin.Begin);
            //        Bitmap CurrentBitmap = Image.FromStream(MemFileXfer.Current.Writer.BaseStream) as Bitmap;
            //        log.Info($"_twain_AcquireCompleted:CurrentBitmap：{CurrentBitmap}");
            //    }
            //    finally
            //    {
            //        MemFileXfer.Dispose();
            //    }
            //}
        }
        catch (Exception ex)
        {
            log.Info("_twain_AcquireCompleted", ex);
        }
    }

    private void _twain_AcquireError(object sender, AcquireErrorEventArgs e)
    {
        try
        {
            _twain.CloseDataSource();
            _twain.CloseDSM();
            log.Info(string.Format("{4}{0}: {1}{4}{5}{4} ConditionCode = {2}; ReturnCode = {3};",
                e.Exception.GetType().Name, e.Exception.Message, e.Exception.ConditionCode, e.Exception.ReturnCode,
                Environment.NewLine, e.Exception.StackTrace));
            for (var _ex = e.Exception.InnerException; _ex != null; _ex = _ex.InnerException)
                log.Info(string.Format("{2}{0}: {1}{2}{3}", _ex.GetType().Name, _ex.Message, Environment.NewLine,
                    _ex.StackTrace));
            //Growl.Warning(GrowlInfoFactory.Create("扫描失败，请检查扫描仪状态", 10));

            var errMessage = "扫描失败，请检查扫描仪状态";
            log.Error(errMessage);
            ScannerFail?.Invoke(this, new ScannerFailEventArgs(errMessage));
        }
        catch (Exception ex)
        {
            //Growl.Warning(GrowlInfoFactory.Create("扫描失败，请检查扫描仪状态", 10));
            log.Error("AcquireError", ex);
            var errMessage = "扫描失败，请检查扫描仪状态";
            ScannerFail?.Invoke(this, new ScannerFailEventArgs(errMessage));
        }
    }

    private void twain_TwainStateChanged(object sender, TwainStateEventArgs e)
    {
        // 根据当前状态执行相应操作
        log.Info($"当前状态: {e.TwainState}");
    }

    /// <summary>
    ///     Occurs at the end of every transfer when the application has received all the data it expected.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _twain_EndXfer(object sender, EndXferEventArgs e)
    {
        try
        {
            //Bitmap CurrentBitmap = e.Image as Bitmap;
            //BitmapSource bitmapSource = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
            //    CurrentBitmap.GetHbitmap(),
            //    IntPtr.Zero,
            //    System.Windows.Int32Rect.Empty,
            //    BitmapSizeOptions.FromEmptyOptions()
            //);
            //pictureBox.Source = bitmapSource;
            // OR
            //Bitmap CurrentBitmap = e.CreateImage(this.GetImageFactory<Bitmap>());
        }
        catch (Exception ex)
        {
            log.Info("_twain_EndXfer", ex);
        }
    }

    /// <summary>
    ///     Occurs when the image is completely transferred.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void _twain_XferDone(object sender, XferDoneEventArgs e)
    {
        try
        {
            var _isSupported = (_twain.Capabilities.ExtImageInfo.IsSupported() & TwQC.Get) != 0;
            var _isExtImageInfoAllowed = _isSupported && _twain.Capabilities.ExtImageInfo.GetCurrent();
        }
        catch (Exception ex)
        {
            log.Info("_twain_XferDone", ex);
        }
    }

    private void _twain_SetupMemXferEvent(object sender, SetupMemXferEventArgs e)
    {
        try
        {
            if (_twain.Capabilities.XferMech.GetCurrent() == TwSX.Memory)
            {
                if (TiffMemXfer.Current == null) TiffMemXfer.Create((int)e.BufferSize);
                if (e.ImageInfo.PixelType == TwPixelType.Palette)
                {
                    var _palette = _twain.Palette.Get();
                    TiffMemXfer.Current.ColorMap = new ushort[_palette.Colors.Length * 3];
                    for (var i = 0; i < _palette.Colors.Length; i++)
                    {
                        TiffMemXfer.Current.ColorMap[i] = _palette.Colors[i].R;
                        TiffMemXfer.Current.ColorMap[i + _palette.Colors.Length] = _palette.Colors[i].G;
                        TiffMemXfer.Current.ColorMap[i + (_palette.Colors.Length << 1)] = _palette.Colors[i].B;
                    }
                }
            }
            else
            {
                // MemFile
                MemFileXfer.Create((int)e.BufferSize,
                    _twain.Capabilities.ImageFileFormat.GetCurrent().ToString().ToLower());
            }
        }
        catch (Exception ex)
        {
            log.Info("_twain_SetupMemXferEvent", ex);
        }
    }

    private void _twain_MemXferEvent(object sender, MemXferEventArgs e)
    {
        try
        {
            if (TiffMemXfer.Current != null)
            {
                var _bitsPerRow = e.ImageInfo.BitsPerPixel * e.ImageMemXfer.Columns;
                var _bytesPerRow = Math.Min(e.ImageMemXfer.BytesPerRow,
                    (_bitsPerRow >> 3) + ((_bitsPerRow & 0x07) != 0 ? 1 : 0));
                using (var _stream = new MemoryStream())
                {
                    for (var i = 0; i < e.ImageMemXfer.Rows; i++)
                    {
                        _stream.Position = 0;
                        _stream.Write(e.ImageMemXfer.ImageData, (int)(e.ImageMemXfer.BytesPerRow * i),
                            (int)_bytesPerRow);
                        TiffMemXfer.Current.Strips.Add(TiffMemXfer.Current.Writer.WriteData(_stream.ToArray()));
                        TiffMemXfer.Current.StripByteCounts.Add((uint)_stream.Length);
                    }
                }
            }
            else
            {
                MemFileXfer.Current.Writer.Write(e.ImageMemXfer.ImageData);
            }
        }
        catch (Exception ex)
        {
            log.Info("_twain_MemXferEvent", ex);
        }
    }

    private void _twain_SetupFileXferEvent(object sender, SetupFileXferEventArgs e)
    {
        try
        {
            var filepath = DrawingImage.GetFileDir();
            var filename = string.Format(@"{0}.{1}", DateTime.Now.ToString("yyyyMMddHHmmss"),
                _twain != null ? _twain.Capabilities.ImageFileFormat.GetCurrent().ToString().ToLower() : "bmp");
            e.FileName = Path.Combine(filepath, filename);
        }
        catch (Exception ex)
        {
            log.Error("_twain_SetupFileXferEvent", ex);
        }
    }

    private void _twain_FileXferEvent(object sender, FileXferEventArgs e)
    {
        try
        {
            var CurrentBitmap = Image.FromFile(e.ImageFileXfer.FileName) as Bitmap;
            var filePath = e.ImageFileXfer.FileName.Replace(".bmp", ".jpeg");
            CurrentBitmap.Save(filePath, ImageFormat.Jpeg);
            CurrentBitmap = null;
            log.Info($" ScanFileEnd {filePath}");
            ScanFileEnd?.Invoke(this, new ScanEventArgs(filePath));
        }
        catch (Exception ex)
        {
            log.Error("_twain_FileXferEvent", ex);
        }
    }

    private void _twain_DeviceEvent(object sender, DeviceEventEventArgs e)
    {
        try
        {
            log.Info($"DeviceName: {e.DeviceName}, {e.Event}");
        }
        catch (Exception ex)
        {
            log.Info("_twain_DeviceEvent", ex);
        }
    }

    ~TwainScanner()
    {
        Dispose();
    }

    public void Dispose()
    {
        try
        {
            if (_twain != null) _twain.Dispose();
        }
        catch (Exception ex)
        {
            log.Error(ex);
        }
        finally
        {
            GC.SuppressFinalize(this);
        }
    }
}

public class Source
{
    public const string x86Aux = "Saraff.Twain.Aux_x86.exe";
    public const string msilAux = "Saraff.Twain.Aux_MSIL.exe";

    public static readonly DependencyProperty CurrentProperty;

    static Source()
    {
        CurrentProperty = DependencyProperty.RegisterAttached("Current", typeof(Source), typeof(Source),
            new FrameworkPropertyMetadata(null,
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));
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
            return _val.IsX64Platform == IsX64Platform && _val.IsTwain2 == IsTwain2 && _val.Id == Id;
        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public override string ToString()
    {
        return string.Format("[{0}.x; {1}]: {2}", IsTwain2 ? "2" : "1", IsX64Platform ? "x64" : "x86", Name);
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
            Writer = TiffWriter.Create(File.Create(
                string.Format("MemXferTransfer_{0}.tif", DateTime.Now.ToString("yyyyMMddHHmmss")), bufferSize)),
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
            Writer = new BinaryWriter(File.Create(
                string.Format("MemFileXferTransfer_{0}.{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), ext), bufferSize))
        };
    }

    public static void Dispose()
    {
        if (Current == null) Current = null;
    }
}