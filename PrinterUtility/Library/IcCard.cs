using HFrfid;
using PrinterUtility.Enums;
using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace PrinterUtility.Library;

public class IcCard
{
    public event Action<string> ReadCardErrEvent;
    //public event Action<string> ReadCardSuccessEvent;
    public event Func<string, Task> AsyncReadCardSuccessEvent;
    private static SerialPort _yserial;
    private readonly byte[] _revDataBuffer = new byte[30];
    public byte[] RxBuffer = new byte[64];
    private static string _port;
    private string _cardNo;
    private const byte Addr = (byte)32;

    /// <summary>
    /// 获取余额
    /// </summary>
    [Obsolete]
    public void GetBalance()
    {

        // 搜索端口
        if (!SearchPort())
        {
            return;
        }
        RfidReader reader = new RfidReader();

        bool flg = reader.Connect(_port, 9600);
        if (flg)
        {
            byte[] array = new byte[8];
            array[0] = 1;
            array[1] = 8;
            if ("KeyA" == "KeyA")
            {
                reader.Cmd = Cmd.M1_KeyA_ReadBlock;
            }
            else if ("KeyB" == "KeyB")
            {
                reader.Cmd = Cmd.M1_KeyB_ReadBlock;
            }
            else
            {
                if (!("KeyB" == "KeyB"))
                {
                    return;
                }
            }
            reader.Addr = Convert.ToByte("20", 16); //读写器地址
            reader.M1Block = Convert.ToByte("62", 10);//数据块块号

            var status = reader.M1_Operation();

            byte[] blockade = new byte[16];
            if (status == 0)//读成功
            {
                for (int i = 0; i < 16; i++)
                {
                    blockade[i] = reader.RxBuffer[i];//获取读到的数据，将读到的数据拷贝到blockdata数组
                }

                byte[] balanceBytes = new[] { blockade[0], blockade[1], blockade[2], blockade[3] };
                int balance = ConvertersUtil.ToInt32LittleEndian(balanceBytes);

                Console.WriteLine($"读指定块数据成功{balance}");

            }
            else
            {
                Console.WriteLine(("错误码：" + status.ToString() + "\r\n"));
            }
        }


    }

    private bool SearchPort()
    {
        if (_yserial == null)
        {
            string[] ports = SerialPort.GetPortNames();

            if (ports.Length > 0)
            {
                foreach (var item in ports)
                {
                    var reader = new RfidReader
                    {
                        Beep = Beep.Off
                    };
                    try
                    {
                        bool flg = reader.Connect(item, 9600);

                        if (flg)
                        {
                            var id = reader.Get_ProductID();
                            Console.WriteLine($"id {id}");
                            if (id == 0)
                            {
                                reader.DisConnect();
                                _port = item;
                                Console.WriteLine($"可用端口 {item}");
                                _yserial = new SerialPort();
                                _yserial.PortName = _port;
                                _yserial.BaudRate = 9600;
                                _yserial.DataBits = 8;
                                _yserial.Parity = Parity.None;
                                _yserial.StopBits = StopBits.One;
                                _yserial.ReadBufferSize = 1024;
                                _yserial.Open();
                                return true;
                            }
                        }
                    }
                    finally
                    {
                        reader.DisConnect();
                    }
                }
            }
            //没有发现可用端口
            ReadCardErrEvent?.Invoke(nameof(ICCardErrCodes.NoAvailablePort));
            return false;
        }
        else
        {

            try
            {
                if (!_yserial.IsOpen)
                {
                    _yserial.Open();
                }
                Get_ProductID(_yserial);
            }
            catch (Exception ex)
            {
                // 端口打开失败
                ReadCardErrEvent?.Invoke(nameof(ICCardErrCodes.PortOpenFailed));
                return false;
            }
        }

        return true;
    }

    private void CheckSumOut(byte[] buf, byte len)
    {
        byte b = 0;
        for (byte b2 = 0; b2 < len - 1; b2++)
        {
            b ^= buf[b2];
        }
        buf[len - 1] = (byte)(~b);
    }
    private int Get_ProductID(SerialPort serialP)
    {
        byte[] numArray1 = new byte[30];
        byte[] numArray2 = new byte[30];
        if (!serialP.IsOpen)
            return -6;
        numArray1[0] = (byte)2;
        numArray1[1] = (byte)8;
        numArray1[2] = (byte)249;
        numArray1[3] = Addr;
        numArray1[4] = (byte)0;
        numArray1[5] = (byte)1;
        numArray1[6] = (byte)0;
        CheckSumOut(numArray1, numArray1[1]);
        int bytesToRead1 = serialP.BytesToRead;
        if (bytesToRead1 > 0)
            serialP.Read(new byte[bytesToRead1], 0, bytesToRead1);
        serialP.Write(numArray1, 0, (int)numArray1[1]);
        Thread.Sleep(120);
        if (serialP.BytesToRead < 8)
            Thread.Sleep(50);
        int bytesToRead2 = serialP.BytesToRead;
        if (bytesToRead2 >= 8 && bytesToRead2 < 30)
        {
            serialP.Read(numArray2, 0, bytesToRead2);
            if (numArray2[1] >= (byte)30 || !CheckSumIn(numArray2, numArray2[1]))
                return -3;
            if (numArray2[0] == (byte)2 && numArray2[1] == (byte)14 && numArray2[2] == (byte)249 && (int)numArray2[3] == (int)Addr && numArray2[4] == (byte)0)
            {
                for (int index = 0; index < 8; ++index)
                    this.RxBuffer[index] = numArray2[5 + index];
                return 0;
            }
            if (numArray2[0] == (byte)2 && numArray2[1] == (byte)8 && numArray2[2] == (byte)249 && (int)numArray2[3] == (int)Addr && numArray2[4] == (byte)1)
                return -4;
        }
        return -5;
    }

    public void AutoReadCard(CancellationToken token = default)
    {
        // 搜索端口
        if (!SearchPort())
        {
            return;
        }

        Task.Run(async () =>
        {
            try
            {
                while (true)
                {
                    token.ThrowIfCancellationRequested();
                    byte[] cardType = new byte[2];
                    byte[] cardId = new byte[4];
                    byte[] cardBlockData = new byte[16];

                    if (_yserial.IsOpen)
                    {
                        var revenuer = _yserial.BytesToRead;
                        var revflag = revenuer > 0;

                        var revDataBufferCount = 0;
                        while (revflag) //从串口缓冲区把数据读入到RevDataBufferCount数组中
                        {
                            _revDataBuffer[revDataBufferCount] = (byte)_yserial.ReadByte();
                            revDataBufferCount = revDataBufferCount + 1;
                            if (revDataBufferCount >= 30) //防止缓冲区溢出
                            {
                                revDataBufferCount = 0;
                            }

                            await Task.Delay(2, token);
                            revenuer = _yserial.BytesToRead;
                            revflag = revenuer > 0;
                        }

                        if ((_revDataBuffer[1] <= revDataBufferCount) && (revDataBufferCount != 0x0)) //判断是否接收到一帧数据
                        {
                            revDataBufferCount = 0x0;
                            var status = CheckSumIn(_revDataBuffer, _revDataBuffer[1]);
                            if (status == false)
                            {
                                return;
                            }

                            var pkttype = _revDataBuffer[0]; //获取包类型
                            var pktlength = _revDataBuffer[1]; //获取包长度
                            var cmd = _revDataBuffer[2];
                            var err = _revDataBuffer[4];

                            if (err != 0)
                            {
                                return;
                            }

                            for (var i = 0; i < pktlength - 5; i++) //获取数据
                            {
                                _revDataBuffer[i] = _revDataBuffer[i + 5];
                            }

                            if (pkttype == 0x04)
                            {
                                string strString;
                                switch (cmd)
                                {
                                    case 0x02: //自动读卡号
                                        for (int i = 0; i < 2; i++) //获取卡类型
                                        {
                                            cardType[i] = _revDataBuffer[i];
                                        }

                                        for (int i = 0; i < 4; i++) //获取卡号
                                        {
                                            cardId[i] = _revDataBuffer[i + 2];
                                        }

                                        string typeStr = ConvertersUtil.ByteToHexStr(cardType, 2);
                                        var cardNo = ConvertersUtil.ByteToHexStr(cardId, 4);
                                        Console.WriteLine(cardNo);
                                        // 读卡成功，触发事件
                                        token.ThrowIfCancellationRequested();
                                        AsyncReadCardSuccessEvent?.Invoke(cardNo);
                                        break;
                                    case 0x03: //自动读卡数据块
                                        strString = ConvertersUtil.ByteToHexStr(_revDataBuffer, pktlength - 6);
                                        Console.WriteLine("块数据：" + strString + "\n");
                                        break;
                                    case 0x04: //自动读卡号 + 数据块
                                        for (int i = 0; i < 2; i++) //获取卡类型
                                        {
                                            cardType[i] = _revDataBuffer[i];
                                        }

                                        for (int i = 0; i < 4; i++) //获取卡号
                                        {
                                            cardId[i] = _revDataBuffer[i + 2];
                                        }

                                        for (int i = 0; i < 16; i++) //获取数据块数据
                                        {
                                            cardBlockData[i] = _revDataBuffer[i + 6];
                                        }

                                        strString = ConvertersUtil.ByteToHexStr(cardType, 2);
                                        Console.WriteLine("卡类型：" + strString.ToString() + "\n");
                                        strString = ConvertersUtil.ByteToHexStr(cardId, 4);
                                        Console.WriteLine("卡号：" + strString.ToString() + "\n");
                                        strString = ConvertersUtil.ByteToHexStr(cardBlockData, 16);
                                        Console.WriteLine("块数据：" + strString.ToString() + "\n");
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("端口关闭");
                        _yserial.Open();
                    }
                    await Task.Delay(1000, token);
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("操作已取消");
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                {
                    ReadCardErrEvent?.Invoke(ex.Message);
                }
            }

        }, token);


    }


    public static bool CheckSumIn(byte[] buf, byte len)
    {
        byte i;
        byte checksum = 0;
        for (i = 0; i < (len - 1); i++)
        {
            checksum ^= buf[i];
        }
        return buf[len - 1] == (byte)~checksum;
    }
}