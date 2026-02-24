using System;
using System.Configuration;
using System.IO;
using log4net;
using Printer.Properties;
using PrinterUtility.Config;

namespace Printer.Config;

internal class CheckUserConfig : IInitialize
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(CheckUserConfig));

    public int Order()
    {
        return 0;
    }

    public void Initialize()
    {
        try
        {
            ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal);
        }
        catch (ConfigurationErrorsException ex)
        {
            Log.Error("CheckUserConfig", ex);
            var filename = ex.Filename;
            if (File.Exists(filename))
            {
                File.Delete(filename);
                Settings.Default.Upgrade();
                //Properties.Settings.Default.Reload();
            }
            else
            {
                Log.Error($"Config file {Log} does not exist");
            }
        }
        catch (Exception ex)
        {
            Log.Error("CheckUserConfig", ex);
        }
    }
}