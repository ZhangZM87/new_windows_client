using System.Runtime.InteropServices;

namespace PrinterCore.Model.WinModel;

[StructLayout(LayoutKind.Sequential)]
public struct DEVMODE
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
    public string dmDeviceName; // 设备名称

    public short dmSpecVersion; // 版本号
    public short dmDriverVersion; // 驱动程序版本
    public short dmSize; // 结构体的大小
    public short dmDriverExtra; // 驱动程序额外数据的字节数
    public int dmFields; // 设置字段的掩码

    public short dmOrientation; // 页面方向（DM_ORIENTATION_PORTRAIT 或 DM_ORIENTATION_LANDSCAPE）
    public short dmPaperSize; // 纸张大小索引
    public short dmPaperLength; // 纸张长度
    public short dmPaperWidth; // 纸张宽度
    public short dmScale; // 缩放比例
    public short dmCopies; // 复印份数
    public short dmDefaultSource; // 默认输入源
    public short dmPrintQuality; // 打印质量

    public short dmColor; // 颜色模式（黑白或彩色）
    public short dmDuplex; // 双面打印模式
    public short dmYResolution; // 水平分辨率
    public short dmTTOption; // 字体选项
    public short dmCollate; // 排序打印

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
    public string dmFormName; // 表格名称

    public short dmLogPixels; // 逻辑像素密度
    public short dmBitsPerPel; // 每像素位数
    public int dmPelsWidth; // 水平像素数
    public int dmPelsHeight; // 垂直像素数

    public int dmDisplayFlags; // 显示标志
    public int dmDisplayFrequency; // 显示频率
    public int dmICMMethod; // 色彩管理方法
    public int dmICMIntent; // 色彩管理意图
    public int dmMediaType; // 媒体类型
    public int dmDitherType; // 颤色类型
    public int dmReserved1; // 保留字段
    public int dmReserved2; // 保留字段
    public int dmPanningWidth; // 水平平移宽度
    public int dmPanningHeight; // 垂直平移高度
}