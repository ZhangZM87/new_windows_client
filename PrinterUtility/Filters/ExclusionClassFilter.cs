using log4net.Core;
using log4net.Filter;
using PrinterCommon.Attributes;
using System;
using System.Linq;

namespace PrinterUtility.Filters;

public class ExclusionClassFilter : FilterSkeleton
{

    public override FilterDecision Decide(LoggingEvent loggingEvent)
    {
        // 获取日志记录的类类型
        var loggerType = loggingEvent.LocationInformation.ClassName;
        var type = Type.GetType(loggerType);
        if (type == null)
        {
            // 如果无法获取类型，默认为接受
            return FilterDecision.Accept;
        }

        // 检查类是否应用了 IgnoreClassLogAttribute 特性
        var hasIgnoreAttribute = type.GetCustomAttributes(typeof(IgnoreClassLogAttribute), true).Any();

        // 如果有 IgnoreClassLogAttribute 特性，拒绝记录日志
        return hasIgnoreAttribute ? FilterDecision.Deny :
            // 没有 IgnoreClassLogAttribute 特性，接受日志
            FilterDecision.Accept;
    }
}

