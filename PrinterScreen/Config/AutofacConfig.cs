using Autofac;

namespace PrinterScreen.Config
{
    internal class AutofacConfig
    {
        public static IContainer Register()
        {
            var builder = new ContainerBuilder();
            builder.RegisterType<MainWindow>().SingleInstance();
            return builder.Build();
        }
    }
}
