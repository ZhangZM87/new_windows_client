using System.Xml;
using log4net.Config;
using PrinterUtility.Config;

namespace PrinterScreen.Config
{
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
			        <file type=""log4net.Util.PatternString"" value=""..\\logs\\screen\""/>
			        <appendToFile value=""true""/>
			        <encoding value=""UTF-8"" />
			
			        <datePattern value=""yyyyMMdd'.log'""/>
                      <rollingStyle value=""Composite""/>
                      <!--记录日志写入文件时，不锁定文本文件，防止多线程时不能写Log,官方说线程非安全-->
                      <lockingModel type=""log4net.Appender.FileAppender+MinimalLock"" />
			        <staticLogFileName value=""false"" />
                    <param name=""maximumFileSize"" value=""1MB"" />
			        <maxSizeRollBackups value=""7""/>
			        <layout type=""log4net.Layout.PatternLayout"">
				        <conversionPattern value=""%date [%thread] %-5level %logger [%property{NDC}] - %message%newline""/>
			        </layout>
		<filter type=""PrinterUtility.Filters.ExclusionClassFilter"">
		</filter>
		        </appender>

		<appender name=""PipeClientAppender"" type=""log4net.Appender.RollingFileAppender"">
			<file type=""log4net.Util.PatternString"" value=""..\\logs\\screen\"" />
			<appendToFile value=""true"" />
			<encoding value=""UTF-8"" />
			<rollingStyle value=""Composite"" />
			<datePattern value=""yyyyMMdd'_PipeClient.log'"" />
			<staticLogFileName value=""false"" />
			<maximumFileSize value=""5MB"" />
			<maxSizeRollBackups value=""1"" />
			<layout type=""log4net.Layout.PatternLayout"">
				<conversionPattern value=""%date [%thread] %-5level %logger [%property{NDC}] - %message%newline"" />
			</layout>
			<filter type=""PrinterUtility.Filters.LogClassNameFilter"">
				<TargetClassName value=""PipeClient"" />
			</filter>
		</appender>
		        <root>
			        <level value=""All""/>
			        <appender-ref ref=""RollingLogFileAppender""/>
			        <appender-ref ref=""PipeClientAppender""/>
		        </root>
	        </log4net>";

            var doc = new XmlDocument();
            doc.LoadXml(configXml);
            var logConfigElement = doc.DocumentElement;
            XmlConfigurator.Configure(logConfigElement);
        }
    }
}