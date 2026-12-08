using System;
using System.ComponentModel;
using System.Reflection;

namespace SYC.SelfAdaption;

public static class ExtensionMethods
{
	public static string GetDescription(this Enum value)
	{
		Type enumType = value.GetType();
		string name = Enum.GetName(enumType, value);
		if (name != null)
		{
			FieldInfo fieldInfo = enumType.GetField(name);
			if (fieldInfo != null && Attribute.GetCustomAttribute(fieldInfo, typeof(DescriptionAttribute), inherit: false) is DescriptionAttribute attr)
			{
				return attr.Description;
			}
		}
		return "";
	}
}
