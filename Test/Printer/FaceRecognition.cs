using PrinterUtility.Extend;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO.Ports;
using System.Linq;
using System.Threading.Tasks;

namespace Test.Printer;

internal class FaceRecognition
{
    private string _port;

    private bool _canSend = true;
    private bool _isFace;

    private List<byte> faceData = new();
    // 发送的消息内容
    private readonly byte[] _syncWord = new byte[] { 0xEF, 0xAA }; // SyncWord
    private const int TimeOut = 5000;

    public event Action<string> RecognitionErrEvent;
    public event Func<string, Task> RecognitionSuccessEvent;

    private SerialPort _serialPort;
    public FaceRecognition()
    {
        _ = SearchPort();
    }
    private async Task SearchPort()
    {

        string[] ports = SerialPort.GetPortNames();

        if (ports.Length > 0)
        {
            byte msgId = 0x30; // MsgID, 例如 0x01 为 Recognition
            byte[] size = new byte[] { 0x00, 0x00, 0x00, 0x00 };  // Size (4 bytes，表示数据长度 18)
            byte checksum = 0x30;

            byte[] message = BuildMessage(_syncWord, msgId, size, checksum);


            foreach (var port in ports)
            {
                // 发送消息
                await GetVersion(message, port);
            }

        }
        else
        {
            Debug.WriteLine("没有发现可用端口");
        }
    }

    #region 获取版本号

    private async Task GetVersion(byte[] message, string port)
    {
        var timeOut = TimeOut;
        var serialPort = BuildSerialPort(port);
        try
        {

            // 注册 DataReceived 事件
            serialPort.DataReceived += GetVersionMessage;
            // 打开串口
            // 打开串口
            if (!serialPort.IsOpen)
            {
                serialPort.Open();
                Debug.WriteLine("串口已打开，准备发送和接收数据");
            }

            // 发送消息
            serialPort.Write(message, 0, message.Length);
            Debug.WriteLine($"消息已发送: {message.ToHexString()}");
            //不加延时线程结束后无法接收到消息
            await Task.Delay(timeOut);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发送失败: {ex.Message}");
        }
        finally
        {
            if (serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }

    }

    private void GetVersionMessage(object sender, SerialDataReceivedEventArgs e)
    {
        if (sender is not SerialPort serialPort)
        {
            return;
        }
        serialPort.DataReceived -= GetVersionMessage;
        this._port = serialPort.PortName;
        this._serialPort = serialPort;

        // 注册 DataReceived 事件
        this._serialPort.DataReceived += SerialPort_DataReceived;
        var serialPortBytesToRead = serialPort.BytesToRead;


        byte[] data = new byte[serialPortBytesToRead];
        var read = serialPort.Read(data, 0, serialPortBytesToRead);
        var byteArrayToHexString = data.ToHexString();
        Debug.WriteLine($"读取消息 GetVersionMessage {byteArrayToHexString}");
    }

    #endregion


    /// <summary>
    /// 
    /// </summary>
    /// <param name="auto"></param>
    [Description("TX510特制固件/AI10/FM888")]
    public void SetAutoRecognition(bool auto = true)
    {
        if (string.IsNullOrEmpty(_port))
        {
            Debug.WriteLine("没有发现可用端口");
            return;
        }
        try
        {

            byte[] msgId = [0xD1]; // MsgID, 例如 0x01 为 Recognition
            byte[] size = new byte[] { 0x00, 0x00, 0x00, 0x0B };
            byte[] detectEnable = new byte[] { 0x00 };
            if (auto)
            {
                detectEnable = new byte[] { 0x01 };
            }

            byte[] drawFrame = new byte[] { 0x01 };
            byte[] autoEnable = new byte[] { 0x00 };
            byte[] autoInterval = new byte[] { 0x00, 0xFF };
            byte[] uartEnable = new byte[] { 0x01 };
            byte[] uartInterval = new byte[] { 0x00,0xFF };
            byte[] backlightEnable = new byte[] { 0x01 };
            byte[] backlightDelay = new byte[] { 0x00, 0xFF };


            // 计算校验码：把 SyncWord、MsgID、Size、Data 的字节相加并计算校验和
            //CalculateChecksum(syncWord, msgId, size);

            // 构建完整的消息
            byte[] message = DefaultBuildMessage(_syncWord, msgId, size, detectEnable, drawFrame, autoEnable, autoInterval, uartEnable, uartInterval, backlightEnable, backlightDelay);

            // 发送消息
            _ = SendMessage(message);

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发生错误: {ex.Message}");
        }
    }


    /// <summary>
    /// 识别
    /// </summary>
    public void Recognition()
    {
        if (string.IsNullOrEmpty(_port))
        {
            Debug.WriteLine("没有发现可用端口");
            return;
        }
        try
        {

            byte msgId = 0x12; // MsgID, 例如 0x01 为 Recognition
            byte[] size = new byte[] { 0x00, 0x00, 0x00, 0x00 };  // Size (4 bytes，表示数据长度 18)
            byte checksum = 0x12;

            // 构建完整的消息
            byte[] message = BuildMessage(_syncWord, msgId, size, checksum);

            // 发送消息
            _ = SendMessage(message);

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发生错误: {ex.Message}");
        }
    }



    /// <summary>
    /// 人脸识别通知
    /// </summary>
    public void FaceDetectionNotification()
    {
        if (string.IsNullOrEmpty(_port))
        {
            Debug.WriteLine("没有发现可用端口");
            return;
        }
        try
        {

            byte msgId = 0xD2; // MsgID, 例如 0x01 为 Recognition
            byte[] size = new byte[] { 0x00, 0x00, 0x00, 0x01 };  // Size (4 bytes，表示数据长度 18)
            byte checksum = 0x12;

            // 构建完整的消息
            byte[] message = BuildMessage(_syncWord, msgId, size, checksum);

            // 发送消息
            _ = SendMessage(message);

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发生错误: {ex.Message}");
        }
    }


    /// <summary>
    /// 注册
    /// </summary>
    public void Register()
    {
        if (string.IsNullOrEmpty(_port))
        {
            Debug.WriteLine("没有发现可用端口");
            return;
        }

        if (!_canSend)
        {
            Debug.WriteLine("接收人脸数据中，无法发送消息");
            return;
        }
        try
        {
            Debug.WriteLine("注册。。。");
            byte msgId = 0x13; // MsgID, 例如 0x01 为 Recognition
            byte[] size = new byte[] { 0x00, 0x00, 0x00, 0x00 };  // Size (4 bytes，表示数据长度 18)
            // 构建完整的消息
            byte[] message = DefaultBuildMessage(_syncWord, [msgId], size);
            // 发送消息
            _ = SendMessage(message);

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发生错误: {ex.Message}");
        }
    }



    /// <summary>
    /// 删除全部用户
    /// </summary>
    public void DeleteAllUser()
    {
        if (string.IsNullOrEmpty(_port))
        {
            Debug.WriteLine("没有发现可用端口");
            return;
        }
        try
        {
            Debug.WriteLine("删除全部用户。。。");
            byte msgId = 0x21;
            byte[] size = new byte[] { 0x00, 0x00, 0x00, 0x00 };  // Size (4 bytes，表示数据长度 18)
            // 构建完整的消息
            byte[] message = DefaultBuildMessage(_syncWord, [msgId], size);
            // 发送消息
            _ = SendMessage(message);

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发生错误: {ex.Message}");
        }
    }


    /// <summary>
    /// 导出图片
    /// </summary>
    public void ExportPicture()
    {
        if (string.IsNullOrEmpty(_port))
        {
            Debug.WriteLine("没有发现可用端口");
            return;
        }
        try
        {

            byte[] replyMsgId = [0x00];
            byte[] size = new byte[] { 0x00, 0x00, 0x00, 0xFF };  // Size (4 bytes，表示数据长度 18)
            byte[] msgId = [0xCB];
            byte[] result = [0x00];
            byte[] rawW = [0x00, 0xFF];
            byte[] rawY = [0x00, 0xFF];
            byte[] data = [0x00];
            // 构建完整的消息
            byte[] message = DefaultBuildMessage(_syncWord, replyMsgId, size, msgId, result, rawW, rawY, data);

            // 发送消息
            _ = SendMessage(message);

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发生错误: {ex.Message}");
        }
    }


    /// <summary>
    /// 启用导出图片
    /// </summary>
    /// <param name="enabled"></param>
    public void SetExportPicture(bool enabled = true)
    {
        if (string.IsNullOrEmpty(_port))
        {
            Debug.WriteLine("没有发现可用端口");
            return;
        }
        try
        {

            byte[] msgId = [0xCD];
            byte[] size = new byte[] { 0x00, 0x00, 0x00, 0x01 };  // Size (4 bytes，表示数据长度 18)
            byte[] jpgEnable = [0x00];
            if (enabled)
            {
                jpgEnable = [0x01];
            }
            // 构建完整的消息
            byte[] message = DefaultBuildMessage(_syncWord, msgId, size, jpgEnable);

            // 发送消息
            _ = SendSetExportPictureMessage(message);

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发生错误: {ex.Message}");
        }
    }

    private async Task SendSetExportPictureMessage(byte[] message)
    {
        var timeOut = TimeOut;
        var serialPort = _serialPort;
        try
        {
            // 打开串口
            if (!serialPort.IsOpen)
            {
                serialPort.Open();
                Debug.WriteLine("串口已打开，准备发送和接收数据");
            }

            // 发送消息
            serialPort.Write(message, 0, message.Length);

            Debug.WriteLine($"消息已发送: {message.ToHexString()}");
            //不加延时线程结束后无法接收到消息
            await Task.Delay(timeOut);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发送失败: {ex.Message}");
        }
        //finally
        //{
        //    if (serialPort.IsOpen)
        //    {
        //        serialPort.Close();
        //    }
        //}

    }

    // 构建完整的消息
    static byte[] BuildMessage(byte[] syncWord, byte msgId, byte[] size, byte checksum)
    {
        // 拼接所有的部分：SyncWord + MsgID + Size + Data + Checksum
        byte[] message = syncWord.Concat(new byte[] { msgId })
            .Concat(size)              // 直接将 size 字节数组拼接
            .Concat(new byte[] { checksum })  // 拼接校验码
            .ToArray();
        return message;
    }


    /// <summary>
    /// 构建完整的消息
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    static byte[] DefaultBuildMessage(params byte[][] bytes)
    {
        var messageList = new List<byte>();

        foreach (var item in bytes)
        {

            messageList.AddRange(item);
        }
        var num = 0;
        for (var i = 1; i < bytes.Length; i++)
        {
            var item = bytes[i];
            var int32 = item.ToInt32();
            num += int32;
        }

        var checksum = (byte)(num % 256);
        messageList.Add(checksum);
        return messageList.ToArray();


    }


    private SerialPort BuildSerialPort(string port)
    {
        var timeOut = TimeOut;
        // 创建串口对象
        SerialPort serialPort = new SerialPort();
        serialPort.PortName = port; // 设置实际端口
        serialPort.BaudRate = 115200; // 设置波特率
        serialPort.Parity = Parity.None; // 设置奇偶校验
        serialPort.DataBits = 8; // 数据位
        serialPort.StopBits = StopBits.One; // 停止位
        serialPort.Handshake = Handshake.None; // 禁用软件流控制（XON/XOFF）
        serialPort.RtsEnable = false; // 禁用硬件流控制
        serialPort.DtrEnable = false; // 禁用 DTR（数据终端准备）
        // 设置超时
        serialPort.ReadTimeout = timeOut; // 读取超时
        serialPort.WriteTimeout = timeOut; // 写入超时

        return serialPort;
    }

    // 通过串口发送消息
    private async Task SendMessage(byte[] message)
    {
        var timeOut = TimeOut;
        var serialPort = _serialPort;
        try
        {
            // 打开串口
            if (!serialPort.IsOpen)
            {
                serialPort.Open();
                Debug.WriteLine("串口已打开，准备发送和接收数据");
            }

            // 发送消息
            serialPort.Write(message, 0, message.Length);

            Debug.WriteLine($"消息已发送: {message.ToHexString()}");
            //不加延时线程结束后无法接收到消息
            await Task.Delay(timeOut);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"发送失败: {ex.Message}");
        }
        //finally
        //{
        //    if (serialPort.IsOpen)
        //    {
        //        serialPort.Close();
        //    }
        //}

    }

    private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (sender is not SerialPort serialPort)
        {
            return;
        }
        Debug.WriteLine($"消息长度 {serialPort.BytesToRead}");
        var serialPortBytesToRead = serialPort.BytesToRead;
        byte[] data = new byte[serialPortBytesToRead];
        var read = serialPort.Read(data, 0, serialPortBytesToRead);

        var byteArrayToHexString = data.ToHexString();

        if (read >= 8)
        {
            if (data[7] == 0xCB)
            {
                Debug.WriteLine("人脸数据");
                _canSend = false;
                _isFace = true;
            }
        }

        if (_isFace)
        {
            faceData.AddRange(data);
        }
        Debug.WriteLine($"读取消息 {byteArrayToHexString}");
    }


    public void ToImage()
    {
        if (faceData.Count <= 0) return;
        faceData.RemoveRange(0, 13);
        faceData.RemoveRange(faceData.Count - 1, 1);
        try
        {
            var imagePath = @"C:\Users\MC\Desktop\face.jpg";
            using var image = faceData.ToBitMap(imagePath);
            var base64 = image.ToBase64(ImageFormat.Jpeg);
            Debug.WriteLine(base64);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }

    }
}