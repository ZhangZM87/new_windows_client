using HandyControl.Data;
using log4net;
using System.Windows;

namespace CustomControlLibrary.Factory;

public class GrowlInfoFactory
{
    public static int Count;
    private static GrowlInfo _growlInfo;
    private static readonly ILog Log = LogManager.GetLogger(typeof(GrowlInfoFactory));

    private GrowlInfoFactory()
    {
    }

    public static GrowlInfo Create(string text, int waitTime)
    {
        _growlInfo ??= new GrowlInfo();
        _growlInfo.WaitTime = waitTime;
        _growlInfo.Message = text;
        Count++;
        Log.Info($"生成通知数据 count{Count}条 text :{text}waitTime :{waitTime}");
        return _growlInfo;
    }

    public static GrowlInfo Create(string text, int waitTime, string token)
    {
        _growlInfo ??= new GrowlInfo();
        _growlInfo.WaitTime = waitTime;
        _growlInfo.Message = text;
        _growlInfo.Token = token;
        Count++;
        Log.Info($"生成通知数据 count{Count}条 text :{text}waitTime :{waitTime}");
        return _growlInfo;
    }


    public static GrowlInfo LeftToRightMessage(string message, string token)
    {
        var growlInfo = new GrowlInfo
        {
            Message = message,
            Token = token,
            FlowDirection = FlowDirection.LeftToRight,
            IsCustom = true
        };

        return growlInfo;
    }
}