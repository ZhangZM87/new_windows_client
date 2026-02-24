using System;

namespace NamedPipe.Messages
{
    [Serializable]
    public class FaceDetectionMessage
    {
        public string MapName { get; set; }
    }
    [Serializable]
    public class FaceDetectionSuccessMessage
    {
        public FaceRectanglesSuccessMessage[] Rectangles { get; set; }

        public string MapName { get; set; }
    }
    [Serializable]
    public class FaceRectanglesSuccessMessage
    {
        public int Left { get; set; }
        public int Top { get; set; }
        public uint Width { get; set; }
        public uint Height { get; set; }
    }
}
