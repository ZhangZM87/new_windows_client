using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using PrinterSmart.Dialog;
using PrinterSmart.Services;
using PrinterSmart.ViewModel;

namespace PrinterSmart.Config;

internal class AutofacConfig
{
    public static IContainer Register()
    {
        var builder = new ContainerBuilder();
        builder.Register<IMessenger>((s, t) => WeakReferenceMessenger.Default).SingleInstance();
        builder.RegisterType<MessagePopupViewModel>().SingleInstance();
        builder.RegisterType<MessagePopup>().SingleInstance();
        builder.RegisterType<IndexWindow>();
        builder.RegisterType<JobsWindow>().SingleInstance();
        builder.RegisterType<PayMoney>();
        builder.RegisterType<PausePrintJobService>().SingleInstance();
        builder.RegisterType<SecondWindow>().SingleInstance();
        return builder.Build();
    }
}