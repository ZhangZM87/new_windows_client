using System;

namespace PrinterCommon.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class IgnoreClassLogAttribute : Attribute;