using log4net.Core;
using log4net.Filter;

namespace PrinterService.Config
{
    internal class ILogClassNameFilter : FilterSkeleton
    {
        public string TargetClassName { get; set; }


        public override FilterDecision Decide(LoggingEvent loggingEvent)
        {
            var className = loggingEvent.LocationInformation.ClassName;

            // 检查 logger 类型的名字是否为指定的类名
            if (className.Contains(TargetClassName))
            {
                return FilterDecision.Accept; // 允许记录日志
            }

            return FilterDecision.Deny; // 拒绝记录日志
        }
    }

}
