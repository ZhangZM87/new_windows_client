using System;

namespace CustomControlLibrary.Message;

public class CloseDialogMessage
{
    public WeakReference? Sender { get; set; }
}