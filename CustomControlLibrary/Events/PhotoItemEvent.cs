using CustomControlLibrary.ViewModel;
using System;

namespace CustomControlLibrary.Events
{
    public class PhotoItemEvent : EventArgs
    {
        public string Title { get; set; }

        public PhotoItemVo Item { get; set; }

    }
}
