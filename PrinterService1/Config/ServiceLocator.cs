using Microsoft.Extensions.DependencyInjection;
using System;
using System.Reflection;

namespace PrinterService.Config
{
    internal class ServiceLocator
    {
        /// <summary>
        /// IOC中的IServiceProvider对象接口
        /// </summary>
        public static IServiceProvider SerivcePovider { get; private set; }

        static ServiceLocator()
        {
            IServiceCollection services = new ServiceCollection();
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            });
            SerivcePovider = services.BuildServiceProvider();
        }

        /// <summary>
        /// 赋值IServiceProvider到静态变量中
        /// </summary>
        /// <param name="provider">IServiceProvider对象接口</param>
        public static void ConfigService(IServiceProvider provider)
        {
            SerivcePovider = provider;
        }

        /// <summary>
        /// 获取指定服务接口实例
        /// </summary>
        /// <returns></returns>
        public static T GetService<T>()
        {
            return SerivcePovider.GetService<T>();
        }
    }
}
