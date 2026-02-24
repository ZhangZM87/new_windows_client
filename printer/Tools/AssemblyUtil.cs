using System;
using System.Reflection;

namespace Printer.Tools;

internal class AssemblyUtil
{
    /// <summary>
    ///     获取当前程序的版本号
    /// </summary>
    /// <returns></returns>
    public static Version GetCurrentVersion()
    {
        // 检查事件
        // 获取当前执行的程序集
        var executingAssembly = Assembly.GetExecutingAssembly();

        // 获取程序集的名称对象
        var assemblyName = executingAssembly.GetName();
        // 获取程序集的版本号
        return assemblyName.Version;
    }
}