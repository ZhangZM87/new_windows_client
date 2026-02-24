//using PrinterUtility.Event;
//using System;
//using System.Threading.Tasks;

//namespace PrinterUtility.Scan;

//public interface IScan
//{
//    event EventHandler ScannerEnd;
//    event EventHandler<ScannerFailEventArgs> ScannerFail;
//    event EventHandler<ScanEventArgs> ScanFileEnd;

//    /// <summary>
//    ///     扫描状态
//    /// </summary>
//    /// <returns></returns>
//    bool Scaning();

//    /// <summary>
//    ///     开始扫描
//    /// </summary>
//    /// <param name="enabled"></param>
//    Task<bool> StartConsoleScan(bool enabled, bool pdf = false);

//    Task<bool> StopConsoleScan();
//}