using Autofac;
using log4net;
using Newtonsoft.Json;
using PrinterService.Config;
using PrinterService.Helper;
using PrinterService.Models.Dto;
using PrinterUtility.Config;
using PrinterUtility.Enums;
using PrinterUtility.Factorys;
using PrinterUtility.Library;
using System;
using System.Threading.Tasks;

namespace PrinterService.Services;

internal class LockService
    : IInitialize
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(LockService));
    private static readonly LockController LockController = new LockController();
    static LockService()
    {
        LockController.InitLock();
        LockController.LockErrEvent += LockError;
        LockController.LockReportEvent += LockStatusReport;
    }
    public static async void LockStatusReport(int lockAddress, LockStatus lockStatus)
    {
        var mqttService = AutofacConfig.Container.Resolve<MqttService>();
        var topic = TopicHelper.MapperTopic;
        var reportData = new LockReportDto
        {
            Sn = Properties.Settings.Default.DeviceSn,
            LockAddress = lockAddress,
            UnLock = lockStatus == LockStatus.Unlock
        };

        await RetryPolicyFactory.RetryPolicy.ExecuteAsync(async () =>
        {
            await mqttService.PublishAsync(topic, new PrinterUtility.Mqtt.DefaultPayload<LockReportDto>(reportData)
            {
                Sn = Properties.Settings.Default.DeviceSn,
                Url = "/cloud/win/mqttOpenLockRes"
            },
            qos: MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce);
        });
    }

    private static async void LockError(string errorMessage)
    {
        try
        {
            Log.Error(errorMessage);
            var topic = TopicHelper.MapperTopic;
            var mqttService = AutofacConfig.Container.Resolve<MqttService>();
            var reportData = new LockReportDto
            {
                Sn = Properties.Settings.Default.DeviceSn,
                HasError = true,
                ErrorMessage = !string.IsNullOrEmpty(LangHelper.GetLocalizedString(errorMessage)) ? LangHelper.GetLocalizedString(errorMessage) : errorMessage
            };
            await RetryPolicyFactory.RetryPolicy.ExecuteAsync(async () =>
            {
                await mqttService.PublishAsync(topic, new PrinterUtility.Mqtt.DefaultPayload<LockReportDto>(reportData)
                {
                    Sn = Properties.Settings.Default.DeviceSn,
                    Url = "/cloud/win/mqttOpenLockRes"
                },
                    qos: MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce);
            });
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }
    }

    internal static async Task Execute(object message)
    {
        try
        {
            var lockCommand = JsonConvert.DeserializeObject<LockCommandDto>(message.ToString());
            // 发送自定义命令
            if (lockCommand.Command is not null && lockCommand.Command.Length > 0)
            {
                LockController.SendCommandWithChecksum(lockCommand.Command);
                return;
            }
            switch (lockCommand.CommandType)
            {
                case 0:
                    LockController.OpenAllLocks(0x01);
                    break;
                case 1:
                    LockController.OpenLock(0x01, lockCommand.LockAddress);
                    break;
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }

    }

    public async void Initialize()
    {
        try
        {
            LockController.QuerySingleLockStatus(1, 1);
            await Task.Delay(1000);
            LockController.QuerySingleLockStatus(1, 2);
        }
        catch (Exception ex)
        {
            Log.Error(ex);
        }
    }

    public int Order()
    {
        return -1;
    }
}
