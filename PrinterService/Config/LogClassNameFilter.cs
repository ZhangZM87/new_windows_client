using log4net.Core;
using log4net.Filter;

namespace PrinterService.Config;

internal class LogClassNameFilter : FilterSkeleton
{
    public string TargetClassName { get; set; }
    public string StringToMatch { get; set; }


    public override FilterDecision Decide(LoggingEvent loggingEvent)
    {
        var className = loggingEvent.LocationInformation.ClassName;

        // 如果指定了类名但不匹配，拒绝日志
        if (!string.IsNullOrEmpty(TargetClassName) && !className.Contains(TargetClassName))
        {
            return FilterDecision.Deny;
        }

        // 如果指定了消息字符串但不匹配，拒绝日志
        if (!string.IsNullOrEmpty(StringToMatch) && !loggingEvent.RenderedMessage.Contains(StringToMatch))
        {
            return FilterDecision.Deny;
        }
        return FilterDecision.Accept; // 允许记录日志

    }
}