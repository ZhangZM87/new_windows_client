using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace PrinterUtility.Config;

public sealed class Initializer
{
    public static void StartInit()
    {
        var assembly = Assembly.GetEntryAssembly();
        if (assembly == null) return;

        // 获取实现了 IInitialize 接口的类型，并行化处理
        var initializeTypes = assembly.GetTypes()
            .AsParallel()  // 使用并行处理，提升性能
            .Where(x => typeof(IInitialize).IsAssignableFrom(x) && !x.IsAbstract && !x.IsInterface)
            .ToList();

        //var initializeTypes = assembly.GetTypes()
        //    .Where(x => x.GetInterfaces().Any(i => i == typeof(IInitialize)))
        //    .ToList();

        // 实例化类型，并根据 Order() 进行分组，返回 Dictionary<int, List<IInitialize>>
        var initializeGroups = initializeTypes
            .Select(type => (IInitialize)Activator.CreateInstance(type))
            .Where(instance => instance != null) // 过滤掉 null 实例
            .GroupBy(instance => instance.Order()) // 根据 Order() 值分组
            .OrderByDescending(x => x.Key)
            .ToDictionary(group => group.Key, group => group.ToList()); // 转换为字典，Order() 为键，List<IInitialize> 为值

        foreach (var group in initializeGroups)
        {

            foreach (var instance in group.Value)
            {
                instance.Initialize();
            }
            // 一些配置文件无法在并行服务中访问
            //Parallel.ForEach(group.Value, (item) =>
            //{
            //    item.Initialize();
            //});
        }

        //var initializeList = initializeTypes.Select(type => Activator.CreateInstance(type) as IInitialize).ToList();

        //foreach (var initialize in initializeList.OrderByDescending(x => x.Order())) initialize.Initialize();
    }
}