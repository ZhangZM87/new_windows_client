using System.Xml;
using log4net.Config;
using PrinterUtility.Config;

namespace PrinterFeeder.Config;

internal class Log4NetConfig : IInitialize
{
    public int Order()
    {
        return 0;
    }

    void IInitialize.Initialize()
    {
        // 构造动态生成的 log4net 配置
        var configXml = @"
            <log4net>
		        <appender name=""RollingLogFileAppender"" type=""log4net.Appender.RollingFileAppender"">
			        <file type=""log4net.Util.PatternString"" value=""..\\..\\logs\\smart\""/>
			        <appendToFile value=""true""/>
			        <encoding value=""UTF-8"" />
			        <rollingStyle value=""Date""/>
			        <datePattern value=""yyyyMMdd'.log'""/>
			        <staticLogFileName value=""false"" />
			        <maxSizeRollBackups value=""7""/>
			        <layout type=""log4net.Layout.PatternLayout"">
				        <conversionPattern value=""%date [%thread] %-5level %logger [%property{NDC}] - %message%newline""/>
			        </layout>
		        </appender>
		        <root>
			        <level value=""All""/>
			        <appender-ref ref=""RollingLogFileAppender""/>
		        </root>
	        </log4net>";

        var doc = new XmlDocument();
        doc.LoadXml(configXml);
        var logConfigElement = doc.DocumentElement;
        XmlConfigurator.Configure(logConfigElement);
    }
}