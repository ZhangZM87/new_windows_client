using System;
using System.Collections.Generic;

namespace CustomControlLibrary.Events
{
    public class PhotoCopyItemEvent : EventArgs
    {
        public List<string> Images { get; set; }

        public string Key { get; set; }

        public string Title { get; set; }
    }
}
