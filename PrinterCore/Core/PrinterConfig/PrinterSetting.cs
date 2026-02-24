namespace PrinterCore.Core.PrinterConfig;

public class PrinterSetting
{
    /// <summary>
    ///     打印机名称
    /// </summary>
    public string PrinterName { get; set; } = "";

    /// <summary>
    ///     文件名称
    /// </summary>
    public string FileName { get; set; } = "";

    /// <summary>
    ///     顺序打印 分页打印
    /// </summary>
    public bool Collate { get; set; } = false;

    /// <summary>
    ///     份数
    /// </summary>
    public int Copies { get; set; } = 1;

    /// <summary>
    ///     双面打印
    /// </summary>
    public string Duplex { get; set; } = "TwoSidedLongEdge";

    /// <summary>
    ///     用于控制页面在打印时是横向（landscape）打印还是纵向（portrait）打印。
    ///     如果将其设置为 true，则表示页面应以横向方式打印，即页面的宽度较长，高度较短。
    ///     如果将其设置为 false，则表示页面应以纵向方式打印，即页面的高度较长，宽度较短。
    /// </summary>
    public bool Landscape { get; set; } = false;

    /// <summary>
    ///     是否彩色
    /// </summary>
    public bool Color { get; set; } = false;

    /// <summary>
    ///     控制打印页面的方向，具体取决于另一个设置的值（IsAutoRotate），并提供了不设置时使用打印机默认设置的选项。
    ///     如果将其设置为 true，且 IsAutoRotate 设置为 false，则表示打印页面将以横向方式打印（landscape）。
    ///     如果将其设置为 false，且 IsAutoRotate 设置为 false，则表示打印页面将以纵向方式打印（portrait）。
    ///     如果不进行设置，则会使用打印机的默认设置。
    /// </summary>
    public bool PrintOrientation { get; set; } = false;

    public bool RbLandscape { get; set; } = false;
    public bool RbPortrait { get; set; } = false;

    /// <summary>
    ///     该设置控制打印机纸张大小是否根据 PDF 中每页的页面大小自动调整。如果打印机支持该纸张大小，则会设置纸张大小。如果成功设置，将覆盖 PaperSize 属性的值。默认值为 false。在使用 PrintWithAdobe
    ///     时，此设置无效。
    ///     将其设置为 true，则打印机的纸张大小将根据 PDF 中每页的页面大小自动调整。
    ///     设置为 false，则不会自动调整纸张大小。
    ///     设置的目的是根据 PDF 页面的大小自动调整打印机的纸张大小，以确保打印效果最佳。
    /// </summary>
    public bool AutoPaperSize { get; set; } = false;

    /// <summary>
    ///     打印时所使用的纸张来源
    /// </summary>
    public string PaperSource { get; set; } = "";

    /// <summary>
    ///     打印时所使用的纸张大小
    /// </summary>
    public string PaperSize { get; set; } = "";

    /// <summary>
    ///     打印机分辨率
    /// </summary>
    public string PrinterResolution { get; set; } = "";

    /// <summary>
    ///     使用.NET内置的打印API来进行打印。对于某些打印机，这种方式可能会比较慢，但对于某些打印机而言，
    ///     这可能是唯一可行的方式。默认情况下，该设置的值为 false
    /// </summary>
    public bool UseOldPrintingSystem { get; set; } = false;

    /// <summary>
    ///     当设置为 true 时，在标准的打印方法中，打印的内容将被居中显示，即水平和垂直方向上都会居中对齐
    /// </summary>
    public bool IsContentCentered { get; set; } = true;

    /// <summary>
    ///     当设置为 true 时，程序将根据内容的宽度和高度自动选择页面的方向，以确保内容的最佳呈现效果。如果内容更适合横向显示，则页面方向将被设置为横向（landscape），否则将设置为纵向（portrait）。
    ///     如果未设置此选项，则会使用先前选择的 IsLandscape 值，即手动选择的页面方向。
    ///     在使用 PrintWithAdobe 方法时，此设置不会生效，即使设置为 true，也不会改变页面的方向。
    /// </summary>
    public bool IsAutoRotate { get; set; } = true;

    /// <summary>
    ///     打印时不进行缩放，并且由于打印机的硬页边距限制，位于硬页边距内的内容将无法被打印
    /// </summary>
    public bool RbScaleActualSize { get; set; } = true;

    /// <summary>
    ///     这两个描述表明内容将按比例缩放以适应打印机的硬页边距内，以确保内容被完整地打印，而不会被裁剪或超出边距
    /// </summary>
    public bool RbScaleFit { get; set; } = false;

    /// <summary>
    ///     内容在打印时会被缩放以适应页面边距，但在第一个描述中只有当内容过大时才会进行缩小，
    ///     而在第二个描述中则无论内容大小都会进行缩放以适应打印机的硬页边距内。
    /// </summary>
    public bool RbScaleShrink { get; set; } = false;

    /// <summary>
    ///     这段描述指定了要打印的页面范围。可以通过以下方式指定页面和页面间隔：
    ///     明确指定页面（例如：1,2,3,4）、
    ///     使用范围（例如：1-4）、
    ///     以及前向顺序（例如：1-4,5,6）、
    ///     反向顺序（例如：6,5,4-1）
    ///     或混合顺序（例如：5,1-4,6）。
    ///     如果未设置，则会打印所有页面
    /// </summary>
    public string Pages { get; set; } = "1";

    /// <summary>
    ///     所选范围内打印偶数页和奇数页。
    /// </summary>
    public bool RbPrintEvenOdd { get; set; } = true;

    /// <summary>
    ///     所选范围内仅打印偶数页
    /// </summary>
    public bool RbPrintEven { get; set; } = false;

    /// <summary>
    ///     所选范围内仅打印奇数页
    /// </summary>
    public bool RbPrintOdd { get; set; } = false;

    public string Password { get; set; } = "";
}