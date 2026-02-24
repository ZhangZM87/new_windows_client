using System;

namespace PrinterCommon.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class DatabaseAttribute : Attribute
{
    public DatabaseAttribute(string name)
    {
        Name = name;
    }

    public string Name { get; set; }
}