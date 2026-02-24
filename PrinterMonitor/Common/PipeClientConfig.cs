
using NamedPipe;
using NamedPipe.Messages;
using PrinterMonitor;
using System.Reflection;
using System.Threading.Tasks;
using TRTCCSharpDemo;
using TRTCCSharpDemo.Common;



namespace MonitorFromClient.Common
{
    internal class PipeClientConfig
    {
        public static PipeClient Client { get; private set; }

        public static void Init()
        {
            Client = new PipeClient(PipeNames.PrinterService);
            Task.Run(() =>
            {
                Client.MessageHandler += Client_MessageHandler;
                Client.ClientConnectionEvent += Client_ClientConnectionEvent;
                Client.WaitForConnection();
                Log.I("Client.SendMessage(PipeNames.Printer)");
                //Client.SendMessage(PipeNames.Printer);
            });
        }

        private static void Client_ClientConnectionEvent()
        {
            Client.SendMessage(PipeNames.PrinterVideo, new PipeClienSettingMessage() { Name = PipeNames.PrinterVideo });
            if (Program.form is not null)
            {
                Client.SendMessage(PipeNames.PrinterVideo, new RecordDeviceMessage() { CanRecord = Program.form.CanRecord });
            }
        }

        private static void Client_MessageHandler(IMessage message)
        {
            Log.I(message.ToString());
            if (message is NamedPipe.Message<EnterRoomMessage> enterRoomMessage)
            {
                Log.I("message is NamedPipe.Message<EnterRoomMessage> enterRoomMessage");
                var data = enterRoomMessage.Data;

                if (Program.form is not null)
                {
                    Log.I("Program.form is not null");
                    Log.I($"data.RoomId{data.RoomId} data.UserId{data.UserId} data.SdkAppId {data.SdkAppId} data.UserSig {data.UserSig}");
                    DataManager.GetInstance().strRoomId = data.RoomId;
                    DataManager.GetInstance().userId = data.UserId;
                    GenerateTestUserSig.SDKAPPID = data.SdkAppId;
                    GenerateTestUserSig.USERSIG = data.UserSig;
                    Program.form.EnterRoom();
                    return;
                }
            }

            if (message is NamedPipe.Message<RecordMessage> recordMessage)
            {
                var data = recordMessage.Data;

                if (Program.form is not null)
                {
                    Log.I("Program.form is not null");
                    switch (data.RecordType)
                    {
                        case "Start":
                            Program.form.StartPrintRecord(data);
                            break;
                        case "Stop":
                            Program.form.StopPrintRecord(data);
                            break;
                        default:
                            break;
                    }
                    return;
                }
            }


            if (message is NamedPipe.Message<PrinterMonitorMessage> printMoitorMessage)
            {
                var data = printMoitorMessage.Data;
                var executingAssembly = Assembly.GetExecutingAssembly();
                var assemblyName = executingAssembly.GetName();
                var version = assemblyName.Version;
                PipeClientConfig.Client.SendMessage(PipeNames.PrinterVideo, new PrinterMonitorStatusMessage() { MonitorVersion = version.ToString() });
                return;
            }

            if (message is NamedPipe.Message<PrinterMonitorUpdateMessage> updateMessage)
            {
                var data = updateMessage.Data;
                Updater.Update(data.ConfigFile, data.AutoUpdate);
                return;
            }

        }
    }
}
