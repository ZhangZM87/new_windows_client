using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Test.PrinterTest;

public class Class1
{
    [Flags]
    public enum PortType
    {
        write = 0x1,
        read = 0x2,
        redirected = 0x4,
        net_attached = 0x8
    }

    //Win32 API
    [DllImport("winspool.drv", EntryPoint = "EnumPortsA", CharSet = CharSet.Ansi, SetLastError = true,
        ExactSpelling = true)]
    public static extern int EnumPorts(string pName, int Level, IntPtr lpbPorts, int cbBuf, ref int pcbNeeded,
        ref int pcReturned);


    /// <summary>
    ///     method for retrieving all available printer ports
    /// </summary>
    /// <returns>generic list populated with post names (i.e; COM1, LTP1, etc)</returns>
    public static List<string> GetPortNames()
    {
        //variables needed for Win32 API calls
        int result;
        var needed = 0;
        var cnt = 0;
        var buffer = IntPtr.Zero;
        var port = IntPtr.Zero;

        //list to hold the returned port names
        var ports = new List<string>();

        //new PORT_INFO_2 for holding the ports
        PORT_INFO_2[] portInfo = null;

        //enumerate through to get the size of the memory we need
        result = EnumPorts("", 2, buffer, 0, ref needed, ref cnt);
        try
        {
            //allocate memory
            buffer = Marshal.AllocHGlobal(Convert.ToInt32(needed + 1));

            //get list of port names
            result = EnumPorts("", 2, buffer, needed, ref needed, ref cnt);

            //check results, if 0 (zero) then we got an error
            if (result != 0)
            {
                //set port value
                port = buffer;

                //instantiate struct
                portInfo = new PORT_INFO_2[cnt];

                //now loop through the returned count populating our array of PORT_INFO_2 objects
                for (var i = 0; i < cnt; i++)
                {
                    portInfo[i] = (PORT_INFO_2)Marshal.PtrToStructure(port, typeof(PORT_INFO_2));
                    port = (IntPtr)(port.ToInt64() + Marshal.SizeOf(typeof(PORT_INFO_2)));
                }

                port = IntPtr.Zero;
            }
            else
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }

            //now get what we want. Loop through al the
            //items in the PORT_INFO_2 Array and populate our generic list
            for (var i = 0; i < cnt; i++) ports.Add(portInfo[i].pPortName);

            //sort the list
            ports.Sort();

            return ports;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error getting available ports: {0}", ex.Message);
            Console.ReadLine();
            return null;
        }
        finally
        {
            if (buffer != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(buffer);
                buffer = IntPtr.Zero;
                port = IntPtr.Zero;
            }
        }
    }

    //PortType enum
    //struct for PORT_INFO_2
    [StructLayout(LayoutKind.Sequential)]
    public struct PORT_INFO_2
    {
        public string pPortName;
        public string pMonitorName;
        public string pDescription;
        public PortType fPortType;
        internal int Reserved;
    }
}