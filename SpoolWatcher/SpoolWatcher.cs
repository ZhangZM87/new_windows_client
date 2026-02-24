using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using SpoolerWatcher.Events;
using SpoolerWatcher.Handles;
using SpoolerWatcher.Helpers;
using SpoolerWatcher.Native.Structures;

namespace SpoolerWatcher
{
    public class SpoolWatcher : ISpoolWatcher
    {
        private const uint PRINTER_NOTIFY_INFO_DISCARDED = 1;
        private const uint PRINTER_NOTIFY_OPTIONS_REFRESH = 1;

        private readonly CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        private readonly string printerName;
        private readonly PrinterNotifyCategory printerNotifyCategory;
        private readonly ManualResetEventSlim stopEvent = new ManualResetEventSlim();
        private bool disposed;
        private SafeHPrinter hPrinter;
        private SafeNotificationHandle notificationHandle;
        private Task tNotifications;

        public SpoolWatcher(string printerName) : this(printerName, PrinterNotifyCategory.Category2D)
        {
        }

        public SpoolWatcher(string printerName, PrinterNotifyCategory printerNotifyCategory)
        {
            this.printerName = printerName;
            this.printerNotifyCategory = printerNotifyCategory;
        }

        public PrinterChange PrinterChange { get; set; }
        public PrinterNotifyFilters PrinterNotifyFilter { get; set; }
        public JobNotifyFilters JobNotifyFilter { get; set; }

        public event EventHandler<SpoolNotificationEventArgs> SpoolerNotificationReached;

        public void Start()
        {
            if (!WinSpool.OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
            {
                var errorCode = Marshal.GetLastWin32Error();

                throw new SpoolWatcherException($"Error in OpenPrinter: {errorCode}");
            }

            var printerNotifyOptions = new PrinterNotifyOptions();

            printerNotifyOptions.Version = 2;

            var optionsType = CreateOptionsType();

            var printerNotifyOptionsTypes = optionsType as PrinterNotifyOptionsType[] ?? optionsType.ToArray();
            printerNotifyOptions.Count = (uint)printerNotifyOptionsTypes.Count();

            var pNotifyOptionsSz = Marshal.SizeOf<PrinterNotifyOptions>();

            printerNotifyOptions.pTypes = Marshal.AllocHGlobal(pNotifyOptionsSz * printerNotifyOptionsTypes.Count());

            for (var i = 0; i < printerNotifyOptionsTypes.Count(); i++)
            {
                var ptr = IntPtr.Add(printerNotifyOptions.pTypes, i * pNotifyOptionsSz);

                Marshal.StructureToPtr(printerNotifyOptionsTypes.ElementAt(i), ptr, false);
            }

            notificationHandle = WinSpool.FindFirstPrinterChangeNotification(hPrinter, PrinterChange,
                (uint)printerNotifyCategory, ref printerNotifyOptions);

            foreach (var optionType in printerNotifyOptionsTypes) Marshal.FreeHGlobal(optionType.pFields);

            Marshal.FreeHGlobal(printerNotifyOptions.pTypes);

            if (notificationHandle.IsInvalid)
            {
                var errorCode = Marshal.GetLastWin32Error();

                throw new SpoolWatcherException($"Error in FindFirstPrinterChangeNotification: {errorCode}");
            }

            stopEvent.Reset();

            tNotifications = Task.Run(() => WaitForNotifications(cancellationTokenSource.Token),
                cancellationTokenSource.Token);
            //tNotifications = new Thread();

            //tNotifications.Start();
        }

        public void Stop()
        {
            stopEvent.Set();

            //tNotifications.Join();
            // 请求取消任务
            cancellationTokenSource?.Cancel();
            // 等待任务完成
            tNotifications?.Wait();

            notificationHandle.Close();

            hPrinter.Close();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private Task WaitForNotifications(CancellationToken token = default)
        {
            var handles = new[] { notificationHandle, stopEvent.WaitHandle };

            while (WaitHandle.WaitAny(handles) == 0 && !token.IsCancellationRequested)
            {

                if (!WinSpool.FindNextPrinterChangeNotification(notificationHandle, out var change, IntPtr.Zero,
                        out var pNotifyInfo)) continue;
                PrinterNotifyInfo printerNotifyInfo = pNotifyInfo;

                while ((printerNotifyInfo.Flags & PRINTER_NOTIFY_INFO_DISCARDED) == PRINTER_NOTIFY_INFO_DISCARDED)
                {
                    pNotifyInfo.Close();

                    var notifyOptions = new PrinterNotifyOptions
                    {
                        Flags = PRINTER_NOTIFY_OPTIONS_REFRESH
                    };

                    var nextRet = WinSpool.FindNextPrinterChangeNotification(notificationHandle, out change,
                        notifyOptions, out pNotifyInfo);

                    printerNotifyInfo = pNotifyInfo;

                    if (!nextRet)
                        break;
                }

                if (SpoolerNotificationReached != null)
                {
                    var datas = new List<NotificationInfo>();

                    for (uint i = 0; i < printerNotifyInfo.Count; i++)
                    {
                        var notificationInfo = new NotificationInfo();

                        notificationInfo.Id = printerNotifyInfo.aData[i].Id;

                        switch (printerNotifyInfo.aData[i].Type)
                        {
                            case NotifyType.Job:
                                notificationInfo.Type = NotifyType.Job;
                                notificationInfo.InfoData = DataFieldParser.GetJobTypeData(printerNotifyInfo.aData[i]);
                                break;
                            case NotifyType.Printer:
                                notificationInfo.Type = NotifyType.Printer;
                                notificationInfo.InfoData =
                                    DataFieldParser.GetPrinterTypeData(printerNotifyInfo.aData[i]);
                                break;
                        }

                        datas.Add(notificationInfo);
                    }


                    var evArgs = new SpoolNotificationEventArgs
                    {
                        PrinterChange = change,
                        PrinterName = printerName,
                        NotificationInfos = datas.ToArray()
                    };

                    SpoolerNotificationReached(this, evArgs);
                }

                pNotifyInfo.Close();
            }

            return Task.CompletedTask;
        }

        private IEnumerable<PrinterNotifyOptionsType> CreateOptionsType()
        {
            var printerNotifyOptionsTypes = new List<PrinterNotifyOptionsType>();

            var sz = sizeof(ushort);

            var printerFields = PrinterNotifyFilter.ToPrinterNotifyFields();

            if (printerFields.Any())
            {
                var pOptionType = new PrinterNotifyOptionsType();

                pOptionType.Type = NotifyType.Printer;

                pOptionType.Count = (uint)printerFields.Count();

                pOptionType.pFields = Marshal.AllocHGlobal(printerFields.Count() * sz);

                var ofs = 0;

                foreach (var field in printerFields)
                {
                    Marshal.WriteInt16(pOptionType.pFields, ofs, (short)field);

                    ofs += sz;
                }

                printerNotifyOptionsTypes.Add(pOptionType);
            }

            var jobFields = JobNotifyFilter.ToJobNotifyFields();

            if (jobFields.Any())
            {
                var jOptionType = new PrinterNotifyOptionsType();

                jOptionType.Type = NotifyType.Job;

                jOptionType.Count = (uint)jobFields.Count();

                jOptionType.pFields = Marshal.AllocHGlobal(jobFields.Count() * sz);

                var ofs = 0;

                foreach (var field in jobFields)
                {
                    Marshal.WriteInt16(jOptionType.pFields, ofs, (short)field);
                    ofs += sz;
                }

                printerNotifyOptionsTypes.Add(jOptionType);
            }

            return printerNotifyOptionsTypes;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            stopEvent.Set();

            if (disposing)
            {
                stopEvent.Dispose();

                notificationHandle?.Dispose();

                hPrinter?.Dispose();
            }

            disposed = true;
        }
    }
}