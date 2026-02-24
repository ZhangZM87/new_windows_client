namespace PrinterCommon.Enum;

public enum ScanDriver
{
    Default,

    Wia,

    Twain,

    Apple,

    Sane,

    Escl,
}

public enum ScanCommand
{
    Auto,
    Flatbed,
    Feeder,
    Duplex
}