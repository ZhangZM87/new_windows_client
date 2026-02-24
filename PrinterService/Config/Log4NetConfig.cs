using System.Xml;
using log4net.Config;
using PrinterUtility.Config;

namespace PrinterService.Config;

internal class Log4NetConfig : IInitialize
{
    public int Order()
    {
        return 1000;
    }

    void IInitialize.Initialize()
    {
        // 构造动态生成的 log4net 配置
        var configXml =
            @"
                <log4net>
                    <appender name=""RollingLogFileAppender"" type=""log4net.Appender.RollingFileAppender"">
                        <file type=""log4net.Util.PatternString"" value=""..\\logs\\service\""/>
                        <appendToFile value=""true""/>
                        <encoding value=""UTF-8""/>
                        <rollingStyle value=""Composite""/>
                        <datePattern value=""yyyyMMdd'_Error.log'""/>
                        <staticLogFileName value=""false""/>
                        <maxSizeRollBackups value=""5""/>
                        <maximumFileSize value=""20MB""/>
                        <triggeringPolicy type=""log4net.Appender.SizeBasedTriggeringPolicy"">
                            <parameter name=""Size"" value=""20MB""/>
                        </triggeringPolicy>
                        <layout type=""log4net.Layout.PatternLayout"">
                            <conversionPattern value=""%date [%thread] %-5level %logger [%property{NDC}] - %message%newline""/>
                        </layout>
                        <filter type=""log4net.Filter.LevelRangeFilter"">
                                    <levelMin value=""WARN"" />
                                    <levelMax value=""ERROR""/>
                        </filter>
                    </appender>
                    <appender name=""PrintListAppender"" type=""log4net.Appender.RollingFileAppender"">
                      <file type=""log4net.Util.PatternString"" value=""..\\logs\\service\"" />
                      <appendToFile value=""true"" />
                       <rollingStyle value=""Composite""/>
                         <encoding value=""UTF-8""/>
                        <datePattern value=""yyyyMMdd'_print.log'""/>
                      <staticLogFileName value=""false"" />
                        <maxSizeRollBackups value=""5""/>
                        <maximumFileSize value=""20MB""/>
                      <layout type=""log4net.Layout.PatternLayout"">
                        <conversionPattern value=""%date [%thread] %-5level %logger [%property{NDC}] - %message%newline""/>
                      </layout>
                        <filter type=""PrinterService.Config.ILogInterfaceFilter"">
                      </filter>
                        <filter type=""log4net.Filter.LevelRangeFilter"">
                                    <levelMin value=""INFO"" />
                                    <levelMax value=""FATAL""/>
                        </filter>
                    </appender>


                    <appender name=""MqttSendAppender"" type=""log4net.Appender.RollingFileAppender"">
                      <file type=""log4net.Util.PatternString"" value=""..\\logs\\service\"" />
                      <appendToFile value=""true"" />
                       <rollingStyle value=""Composite""/>
                         <encoding value=""UTF-8""/>
                        <datePattern value=""yyyyMMdd'_mqttSend.log'""/>
                      <staticLogFileName value=""false"" />
                        <maxSizeRollBackups value=""5""/>
                        <maximumFileSize value=""20MB""/>
                      <layout type=""log4net.Layout.PatternLayout"">
                        <conversionPattern value=""%date [%thread] %-5level %logger [%property{NDC}] - %message%newline""/>
                      </layout>
  
                        <filter type=""PrinterService.Config.LogClassNameFilter"">
                            <TargetClassName value=""MqttHelper"" />
                        </filter>

                        <filter type=""log4net.Filter.LevelRangeFilter"">
                            <levelMin value=""INFO"" />
                            <levelMax value=""INFO"" />
                        </filter>
                    </appender>


                    <appender name=""MqttReceiveAppender"" type=""log4net.Appender.RollingFileAppender"">
                      <file type=""log4net.Util.PatternString"" value=""..\\logs\\service\"" />
                      <appendToFile value=""true"" />
                       <rollingStyle value=""Composite""/>
                         <encoding value=""UTF-8""/>
                        <datePattern value=""yyyyMMdd'_mqttReceive.log'""/>
                      <staticLogFileName value=""false"" />
                        <maxSizeRollBackups value=""5""/>
                        <maximumFileSize value=""20MB""/>
                      <layout type=""log4net.Layout.PatternLayout"">
                        <conversionPattern value=""%date [%thread] %-5level %logger [%property{NDC}] - %message%newline""/>
                      </layout>
  
                              <filter type=""PrinterUtility.Filters.LogClassNameFilter"">
                          <TargetClassName value=""MqttHelper"" />
                           <StringToMatch value=""MqttReceive""/>
                      </filter>
                        <filter type=""log4net.Filter.LevelRangeFilter"">
                            <levelMin value=""INFO"" />
                            <levelMax value=""INFO"" />
                        </filter>

                    </appender>
		        <appender name=""PipeServiceAppender"" type=""log4net.Appender.RollingFileAppender"">
			        <file type=""log4net.Util.PatternString"" value=""..\\logs\\service\"" />
			        <appendToFile value=""true"" />
			        <encoding value=""UTF-8"" />
			        <rollingStyle value=""Composite"" />
			        <datePattern value=""yyyyMMdd'_PipeService.log'"" />
			        <staticLogFileName value=""false"" />
			        <maximumFileSize value=""5MB"" />
			        <maxSizeRollBackups value=""1"" />
			        <layout type=""log4net.Layout.PatternLayout"">
				        <conversionPattern value=""%date [%thread] %-5level %logger [%property{NDC}] - %message%newline"" />
			        </layout>
			        <filter type=""PrinterUtility.Filters.LogClassNameFilter"">
				        <TargetClassName value=""PipeServer"" />
			        </filter>
		        </appender>


                    <root>
                        <level value=""All""/>
                        <appender-ref ref=""RollingLogFileAppender""/>
                        <appender-ref ref=""PrintListAppender""/>
                        <appender-ref ref=""MqttSendAppender""/>
                        <appender-ref ref=""MqttReceiveAppender""/>
                        <appender-ref ref=""PipeServiceAppender""/>
                    </root>
                </log4net>
                ";
        var doc = new XmlDocument();
        doc.LoadXml(configXml);
        var logConfigElement = doc.DocumentElement;
        XmlConfigurator.Configure(logConfigElement);
    }
}
