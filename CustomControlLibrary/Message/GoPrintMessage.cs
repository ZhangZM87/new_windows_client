using Microsoft.Xaml.Behaviors.Media;
using System;

namespace CustomControlLibrary.Message
{
    public class GoPrintMessage : EventArgs
    {
        public GoPrintMessage(string order, string image)
        {
            Order = order;
            MerImage = image;
        }

        public string Order { get; set; }

        public string MerImage { get; set; }
    }
}
