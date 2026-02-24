using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;

namespace PrinterUtility.Util
{
    public class AdobeAcrobatPrintJob
    {

        private static string acrbatPath;

        static AdobeAcrobatPrintJob()
        {
            try
            {
                acrbatPath = GetAcrobatPath();
            }
            catch (Exception ex)
            {

            }
        }


        public static bool HasAdobe => !string.IsNullOrEmpty(acrbatPath);


        public static bool PrintPdf(string pdfPath, string printerName)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = acrbatPath,
                    //FileName = "C:\\softwore\\Acrobat\\Acrobat.exe",
                    Arguments = $"/n /h /t \"{pdfPath}\" \"{printerName}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process process = Process.Start(psi);
                //process.WaitForExit();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
            return true;
        }


        static string GetAcrobatPath()
        {
            string[] registryPaths =
            {
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\Acrobat.exe",
            @"SOFTWARE\Adobe\Adobe Acrobat",
            @"SOFTWARE\WOW6432Node\Adobe\Adobe Acrobat",
            @"SOFTWARE\Adobe\Acrobat Reader",
            @"SOFTWARE\WOW6432Node\Adobe\Acrobat Reader"
        };

            foreach (string regPath in registryPaths)
            {
                using (RegistryKey regKey = Registry.LocalMachine.OpenSubKey(regPath))
                {
                    if (regKey == null) continue;

                    // 1. 直接检查 App Paths（完整路径）
                    object pathObj = regKey.GetValue("");
                    if (pathObj is string path && File.Exists(path))
                    {
                        return path;
                    }

                    // 2. 检查 Adobe Acrobat/Reader 版本下的 InstallPath
                    foreach (string version in regKey.GetSubKeyNames())
                    {
                        using (RegistryKey subKey = regKey.OpenSubKey(version))
                        {
                            if (subKey == null) continue;

                            object installPathObj = subKey.GetValue("InstallPath");
                            if (installPathObj is string installPath && Directory.Exists(installPath))
                            {
                                string exePath = Path.Combine(installPath, "Acrobat.exe");
                                if (File.Exists(exePath))
                                {
                                    return exePath;
                                }
                            }
                        }
                    }
                }
            }

            return null; // 未找到
        }
    }
}
