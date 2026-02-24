using CustomControlLibrary.ViewModel;

namespace CustomControlLibrary.Message
{
    public class SingleScanEndMessage
    {
        public PhotoItemVo Item { get; set; }
    }

    public class ProcessingCompletedMessage
    {
        public PhotoItemVo Item { get; set; }

        /// <summary>
        /// 合并处理过之后的图
        /// </summary>
        public string MerageImagePath { get; set; }

        /// <summary>
        /// 扫描王处理过之后的图
        /// </summary>
        public string ProcessingCompletedImageFile { get; set; }

    }
}
