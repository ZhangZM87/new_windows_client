using System;

namespace NamedPipe.Messages;

[Serializable]
public class SettingChangeMessage
{
    public string Sn
    {
        get;
        set;
    }

    public bool IsAutoClose
    {
        get;
        set;
    }


    public bool OperationQueue
    {
        get;
        set;
    }


    public bool PluginQueueShow
    {
        get;
        set;
    }


    public bool AutoReboot
    {
        get;
        set;
    }

    public bool UseAdobe
    {
        get;
        set;
    }
}