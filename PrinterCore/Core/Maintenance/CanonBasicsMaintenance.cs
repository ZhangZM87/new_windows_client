using PrinterCore.lib;
using System;
using System.Windows.Forms;
using Api = PrinterCore.lib.Api;

namespace PrinterCore.Core.Maintenance;

/// <summary>
///     佳能基础维护
/// </summary>
public class CanonBasicsMaintenance
{
    private Api m_api;
    private bool m_bStartflag = true;
    private string m_strSDKModulePath;

    public void Clear(string printerName)
    {
        var strPrinterName = printerName;
        var hd = new HCIJPMDefine();

        hd.HCIJPM = IntPtr.Zero;
        try
        {
            //
            // 1. Initialize CIJPM_SDK
            //		
            hd.HCIJPM = SDKInitialize(strPrinterName);
            if (hd.HCIJPM == IntPtr.Zero) return;

            ////
            //// 2. Check CIJPM_SDK API
            ////
            //if (SDKCheckAPI() && CheckCleaningFunction(hd.HCIJPM))
            //{
            //}
            //else
            //{

            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            //
            // 3. UnInitialize CIJPM_SDK
            //
            if (hd.HCIJPM != IntPtr.Zero) SDKUnInitialize(hd.HCIJPM);
        }
    }

    /// <summary>
    /// 关机
    /// </summary>
    /// <param name="printerName"></param>
    public void PowerOffPrinter(string printerName)
    {
        var strPrinterName = printerName;
        var hd = new HCIJPMDefine();

        hd.HCIJPM = IntPtr.Zero;
        try
        {
            //
            // 1. Initialize CIJPM_SDK
            //		
            hd.HCIJPM = SDKInitialize(strPrinterName);
            if (hd.HCIJPM == IntPtr.Zero) return;
            var result = m_api.CIJPM_ExecuteMaintenance(hd.HCIJPM, ItemIdentifiers.CIJPM_ITEM_POWEROFF, 0);
            if (result >= 0)
            {
                Console.WriteLine($"打印机{printerName}执行关机成功");
            }
            else
            {
                Console.WriteLine("Failed to open CIJPM_SDK.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to open CIJPM_SDK. ex{ex}");
            
        }
        finally
        {
            //
            // 3. UnInitialize CIJPM_SDK
            //
            if (hd.HCIJPM != IntPtr.Zero) SDKUnInitialize(hd.HCIJPM);
        }
    }

    /*
     *  SDKInitialize
     *
     *  ARGUMENTS
     *   strPrinterName : PrinterName
     *
     *  RETURN
     *   If the function succeeds, the return value is CIJPM_SDK handle.
     *   If the function fails, the return value is null.
     */
    private IntPtr SDKInitialize(string strPrinterName)
    {
        int ret;
        var hd = new HCIJPMDefine();
        string strMsg;

        hd.HCIJPM = IntPtr.Zero;

        try
        {
            if (string.IsNullOrEmpty(strPrinterName)) throw new ApplicationException();

            // Retrieve CIJPM_SDK module file path.
            var m_strSDKModulePath = Escape.CIJPM_GetModulePath(strPrinterName);
            if (string.IsNullOrEmpty(m_strSDKModulePath))
            {
                // CIJPM_SDK is NOT supported.
                strMsg = string.Format("CIJPM_GetModulePath(" + strPrinterName + ") failed.");
                MessageBox.Show(strMsg, "Error", MessageBoxButtons.OK);
                throw new ApplicationException();
            }

            m_api = new Api(m_strSDKModulePath);
            if (m_api == null)
            {
                MessageBox.Show("Faild to create CIJXX_API.API object.", "Error", MessageBoxButtons.OK);
                throw new ApplicationException();
            }

            // CIJPM_SDK must support both CIJPM_Open() and CIJPM_Close()
            if (m_api.IsOpenSupport() == false || m_api.IsCloseSupport() == false)
            {
                // CIJPM_SDK is NOT supported.
                MessageBox.Show("CIJPM_Open() or CIJPM_Close() is not available.", "Error", MessageBoxButtons.OK);
                throw new ApplicationException();
            }

            ret = m_api.CIJPM_Open(strPrinterName, out hd.HCIJPM);
            if (Macro.CIJPM_Failed(ret) || hd.HCIJPM == IntPtr.Zero)
            {
                // CIJPM_SDK is NOT supported.
                strMsg = string.Format("CIJPM_Open() failed. ret<0x{0:X8}>", ret);
                MessageBox.Show(strMsg, "Error", MessageBoxButtons.OK);
                throw new ApplicationException();
            }
        }
        catch (ApplicationException)
        {
            hd.HCIJPM = IntPtr.Zero;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (hd.HCIJPM == IntPtr.Zero) SDKUnInitialize(IntPtr.Zero);
        }

        return hd.HCIJPM;
    }

    /*
     *  SDKUnInitialize
     *
     *  ARGUMENTS
     *   hCIJPM : CIJPM_SDK handle
     */
    private void SDKUnInitialize(IntPtr hCIJPM)
    {
        try
        {
            if (m_api != null && hCIJPM != IntPtr.Zero && m_api.IsCloseSupport()) m_api.CIJPM_Close(hCIJPM);

            m_api = null;
            m_strSDKModulePath = null;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}