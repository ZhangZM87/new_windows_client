using System;

namespace CustomControlLibrary.Message;

public class MyEventArgs : EventArgs
{
    public MyEventArgs(string order)
    {
        Order = order;
    }

    public string Order { get; set; }
}