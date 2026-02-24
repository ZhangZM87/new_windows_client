using System;

namespace Printer.Event
{
    public class CustomEventArgs : EventArgs
    {
        public CustomEventArgs(string value)
        {
            Value = value;
        }

        public string Value { get; }
    }
}
