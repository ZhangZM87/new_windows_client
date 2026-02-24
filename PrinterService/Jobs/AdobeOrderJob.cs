using Autofac;
using log4net;
using PrinterCommon.Models.DbModel;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Listener;
using PrinterService.Properties;
using PrinterService.Services;
using PrinterUtility.Util;
using System.Threading;
using System.Threading.Tasks;

namespace PrinterService.Jobs
{
    //[Components]
    internal class AdobeOrderJob
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PrintOrderJob));

        private static readonly PrinterJobService JobService = AutofacConfig.Container.Resolve<PrinterJobService>();
        private static readonly NewPrintJobRemoveListener RemoveListener = AutofacConfig.Container.Resolve<NewPrintJobRemoveListener>();
        private static readonly PrinterJobsSyncListener SyncListener = AutofacConfig.Container.Resolve<PrinterJobsSyncListener>();
        private readonly PrintJobs _printJob;
        private int _copies;

        /// <summary>
        ///     已打印份数
        /// </summary>
        private int _printedCopies;


        public AdobeOrderJob(PrintJobs job)
        {
            _printJob = job;
        }

        public async Task StatPrint()
        {
            if (!_printJob.Copies.HasValue)
            {
                _copies = 1;
            }
            else
            {
                _copies = _printJob.Copies.Value;
            }
            string printName = _printJob.DeviceName;
            for (int i = 0; i < _copies; i++)
            {
                var result = AdobeAcrobatPrintJob.PrintPdf(_printJob.LocalPath, printName);
                if (result)
                {

                    RemoveListener.RegisterHandler(_printJob.Id, SuccessAction, TimeoutAction);
                    if (_printedCopies == 0)
                    {

                        _printJob.TaskStatus = PrinterCommon.Models.DbModel.TaskStatus.BeginPrint;
                        NamedPipeService.UpdatePendingPrintTask(_printJob);
                        // 打印任务发送至打印机时
                        NamedPipeService.SendQueueNewJob(_printJob.DeviceName);
                        Log.Info("BeginPrintHandler：" + _printJob.Id);
                        await JobService.UpdateStatusBeginPrint(_printJob.Id);
                    }
                    else
                    {
                        #region 打印份数
                        _printJob.TaskStatus = PrinterCommon.Models.DbModel.TaskStatus.Printing;
                        _printJob.PrintedCopies = _printedCopies;
                        NamedPipeService.UpdatePendingPrintTask(_printJob);
                        #endregion
                    }
                    _printedCopies++;
                }
            }
        }

        private void TimeoutAction(string jobId)
        {
            #region 打印超时
            _printJob.TaskStatus = PrinterCommon.Models.DbModel.TaskStatus.Timeout;
            //printJob.Information = LangHelper.GetLocalizedString("PrintTimeout");
            NamedPipeService.UpdatePendingPrintTask(_printJob);
            #endregion
        }

        private async void SuccessAction(string jobId)
        {
            #region 打印份数更新

            Interlocked.Increment(ref _printedCopies);
            _printJob.PrintedCopies = _printedCopies;
            NamedPipeService.UpdatePendingPrintTask(_printJob);

            #endregion

            // 队列任务完成后再变更状态完成
            if (_printedCopies >= _copies)
            {
                RemoveListener.UnRegisterHandler(jobId);
                // 取消打印任务状态监听
                //PrintJobStatusChangeListener.UnRegisterHandler(jobId);

                #region 打印完成

                _printJob.TaskStatus = PrinterCommon.Models.DbModel.TaskStatus.Printed;
                _printJob.Information = LangHelper.GetLocalizedString(nameof(Lang.TaskStatus_Printed));
                _printJob.Status = 1;
                NamedPipeService.UpdatePendingPrintTask(_printJob);

                #endregion

                if (!await JobService.UpdateStatusEndPrint(_printJob.Id))
                {
                    SyncListener.RegisterJob(_printJob.Id);
                }
                Log.Info("EndPrintHandler：" + _printJob.Id);
            }

            if (RemoveListener.IsEmpty)
            {
                #region

                await NamedPipeService.AllJobCompleted(_printJob.DeviceId);

                #endregion
            }


        }
    }
}
