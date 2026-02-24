using System;

namespace PrinterCommon.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class ComponentsAttribute(ServiceLifetime lifetime = ServiceLifetime.Transient) : Attribute
{
    public ServiceLifetime Lifetime { get; set; } = lifetime;
}

// 枚举 Autofac 注册的类型
public enum ServiceLifetime
{
    /// <summary>
    /// 单列
    /// </summary>
    Singleton,
    /// <summary>
    /// 瞬时
    /// </summary>
    Transient,
    /// <summary>
    /// 作用域
    /// </summary>
    Scoped,
    /// <summary>
    /// 自定义范围
    /// </summary>
    InstancePerMatchingLifetimeScope
}