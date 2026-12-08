using System;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class IncludeButNotDeepAttribute : Attribute
{
}
