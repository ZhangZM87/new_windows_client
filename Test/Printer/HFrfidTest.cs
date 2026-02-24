using System;
using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using HandyControl.Controls;
using HFrfid;
using ZXing;
using MessageBox = System.Windows.MessageBox;

namespace Test.Printer;

internal class HFrfidTest
{
    public int BaudRate;
    private string port;

    public async Task ReadCard(CancellationToken token)
    {

        SearchPort();
        RfidReader Reader = new RfidReader();
        try
        {
            bool flg = Reader.Connect(port, 9600);
            
            if (flg)
            {
                int status = 0;
                Reader.Cmd = Cmd.M1_ReadId; //读卡号操作
                Reader.Addr = 0x20;
                //读写器地址
                Reader.Beep = Beep.On; //读卡号成功蜂鸣器发声提示

                while (!token.IsCancellationRequested)
                {
                    byte[] type = new byte[2];
                    byte[] id = new byte[4];
                    status = Reader.M1_Operation(); // 调用M1_Operation方法
                    if (status == 0) //判断读卡是否成功
                    {
                        for (int i = 0; i < 2; i++)
                        //获取2字节卡类型
                        {
                            type[i] = Reader.RxBuffer[i];
                        }

                        for (int i = 0; i < 4; i++) //获取4字节卡号
                        {
                            id[i] = Reader.RxBuffer[i + 2];
                        }

                        string ss = ByteToHexStr(type, 2);

                        Console.WriteLine($"卡类型 type:{ss}");
                        ss = ByteToHexStr(id, 4);
                        Console.WriteLine($"卡号 Id:{ss}");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("错误码：" + status.ToString() + "\r\n");
                    }

                    await Task.Delay(1000, token);
                }

            }
            else
            {
                Console.WriteLine("连接读卡器失败，端口无法打开");
            }
        }
        finally
        {
            Reader.DisConnect();
        }



    }


    public string ByteToHexStr(byte[] bytes, int len)  //数组转十六进制字符
    {
        string returnStr = "";
        if (bytes != null)
        {
            for (int i = 0; i < len; i++)
            {
                returnStr += bytes[i].ToString("X2");
            }
        }
        return returnStr;
    }


    public void SearchPort()
    {
        string[] ports = SerialPort.GetPortNames();

        if (ports.Length > 0)
        {
            port = ports[0]; //comboBox1.Items[0].ToString();
            //comboBox1.Items.Remove(3);
        }
        else
        {
            MessageBox.Show("没有发现可用端口");
        }
    }


    public string ByteToHexStrH(byte[] bytes, int len)  //数组转十六进制字符显示
    {
        string returnStr = "";
        if (bytes != null)
        {
            for (int i = 0; i < len; i++)
            {
                returnStr += bytes[i].ToString("X2");
                returnStr += ' ';
            }
        }
        return returnStr;
    }
}
