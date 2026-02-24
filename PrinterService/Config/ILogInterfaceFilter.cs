using log4net.Core;
using log4net.Filter;
using System;
using PrinterService.Interfaces;

namespace PrinterService.Config
{
    internal class ILogInterfaceFilter : FilterSkeleton
    {
        public override FilterDecision Decide(LoggingEvent loggingEvent)
        {
            // 获取日志记录的类类型
            var loggerType = loggingEvent.LocationInformation.ClassName;
            var type = Type.GetType(loggerType);

            if (type == null)
            {
                return FilterDecision.Deny;  // 如果无法获取类类型，则拒绝日志记录
            }

            // 检查类是否实现了指定的接口
            bool implementsInterface = type.GetInterface(nameof(IPrintJobLogInterface)) != null;

            // 如果实现了接口，允许记录日志，否则拒绝
            return implementsInterface ? FilterDecision.Accept : FilterDecision.Deny;
        }
    }
}
