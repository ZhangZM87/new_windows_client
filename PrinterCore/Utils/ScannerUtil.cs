//using log4net;
//using NAPS2.Images.Gdi;
//using NAPS2.Scan;
//using PrinterCommon.Enum;
//using PrinterCommon.Models.Dto;
//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Threading.Tasks;

//namespace PrinterCore.Utils;

//public class ScannerUtil
//{
//    private static readonly ILog Log = LogManager.GetLogger(typeof(ScannerUtil));
//    public static async Task<List<Scanner>> GetAllScanner()
//    {
//        var scannerList = new List<Scanner>();

//        try
//        {
//            var scanDevices = await GetAllScanDevice();

//            // 为每个设备获取其分辨率并添加到列表中
//            var tasks = scanDevices.Select(async x =>
//            {
//                var scanner = new Scanner()
//                {
//                    Name = x.Name,
//                    Id = x.ID,

//                    DpiCaps = new List<int>()
//                };

//                switch (x.Driver)
//                {
//                    case Driver.Default:
//                        scanner.Driver = ScanDriver.Default;
//                        break;
//                    case Driver.Wia:
//                        scanner.Driver = ScanDriver.Wia;
//                        break;
//                    case Driver.Twain:
//                        scanner.Driver = ScanDriver.Twain;
//                        break;
//                    case Driver.Apple:
//                        scanner.Driver = ScanDriver.Apple;
//                        break;
//                    case Driver.Sane:
//                        scanner.Driver = ScanDriver.Sane;
//                        break;
//                    case Driver.Escl:
//                        scanner.Driver = ScanDriver.Escl;
//                        break;
//                    default:
//                        break;
//                }
//                Log.Info(scanner.ToString());
//                try
//                {
//                    //todo
//                    var values = new int[] { 100, 150, 200, 300, 400, 600, 800, 1200 };
//                    scanner.DpiCaps.AddRange(values);
//                    //var getCapsTask = controller.GetCaps(scanOptions
//                    //     );
//                    //// 使用 WhenAny 来决定是否超时
//                    //// 每个扫描任务单独设置超时，例如5秒
//                    //var timeoutTask = Task.Delay(5000);
//                    //var completedTask = await Task.WhenAny(getCapsTask, timeoutTask);
//                    //if (completedTask == timeoutTask)
//                    //{
//                    //    Debug.WriteLine($"获取扫描仪 {x.Name} 功能超时");
//                    //    Log.Warn($"获取扫描仪 {x.Name} 功能超时");
//                    //    return; // 超时则退出当前任务
//                    //}
//                    //var scanCaps = await getCapsTask;

//                    //var scanCapsDuplexCaps = scanCaps.FlatbedCaps;

//                    //if (scanCapsDuplexCaps?.DpiCaps is { Values: not null })
//                    //{

//                    //    var dpis = scanCapsDuplexCaps.DpiCaps.Values;
//                    //    foreach (var value in values)
//                    //    {
//                    //        if (dpis.Contains(value))
//                    //        {
//                    //            scanner.DpiCaps.Add(value);
//                    //        }
//                    //    }
//                    //}
//                }
//                catch (Exception ex)
//                {
//                    Debug.WriteLine($"获取分辨率失败: {ex.Message}");
//                }

//                scannerList.Add(scanner);
//            });

//            await Task.WhenAll(tasks);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"扫描仪获取失败: {ex.Message}");
//            Log.Error($"扫描仪获取失败: {ex.Message}");
//        }

//        return scannerList;

//    }


//    public static async Task<List<ScanDevice>> GetAllScanDevice()
//    {
//        using var scanningContext = new ScanningContext(new GdiImageContext());
//        //if (Environment.Is64BitProcess)
//        //{
//        scanningContext.SetUpWin32Worker();
//        //}
//        var controller = new ScanController(scanningContext);
//        List<ScanDevice> result = new List<ScanDevice>();
//        try
//        {
//            // 使用 Task.WhenAll 正确地并行执行两个获取设备的任务
//            var twainTask = controller.GetDeviceList(Driver.Twain);
//            var wiaTask = controller.GetDeviceList();
//            var devices = await Task.WhenAll(twainTask, wiaTask);

//            // 合并结果
//            result.AddRange(devices[0]);
//            result.AddRange(devices[1]);
//            return result;
//        }
//        catch (Exception ex)
//        {
//            Log.Error($"扫描仪获取失败: {ex.Message}");
//        }

//        return result;

//    }
//}