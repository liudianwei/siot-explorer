using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductFlow.Flushing.Condition;

public static class TypeConvertHelper
{
	public static IReadOnlyDictionary<string, TypeCode> KnowCMSTypeMap;

	public static IReadOnlyDictionary<TypeCode, Type> TypeMap;

	internal static readonly HashSet<TypeCode> primitiveTypeCodes;

	internal static readonly HashSet<Type> primitiveTypes;

	internal static readonly HashSet<TypeCode> convableTypeCodes;

	internal static readonly HashSet<Type> convableTypes;

	public static IEnumerable<TypeCode> PrimitiveTypeCodes => primitiveTypeCodes;

	public static IEnumerable<Type> PrimitiveTypes => primitiveTypes;

	public static IEnumerable<TypeCode> ConvableTypeCodes => convableTypeCodes;

	public static IEnumerable<Type> ConvableTypes => convableTypes;

	static TypeConvertHelper()
	{
		KnowCMSTypeMap = new Dictionary<string, TypeCode>
		{
			["二进制变量"] = TypeCode.Boolean,
			["有符号8位整型"] = TypeCode.Boolean,
			["无符号8位整型"] = TypeCode.Boolean,
			["有符号16位整型"] = TypeCode.Boolean,
			["无符号16位整型"] = TypeCode.Boolean,
			["有符号32位整型"] = TypeCode.Boolean,
			["无符号32位整型"] = TypeCode.Boolean,
			["有符号64位整型"] = TypeCode.Boolean,
			["无符号64位整型"] = TypeCode.Boolean,
			["F32位浮点数IEEE754"] = TypeCode.Single,
			["F64位浮点数IEEE754"] = TypeCode.Double,
			["日期"] = TypeCode.DateTime,
			["时间"] = TypeCode.DateTime,
			["日期时间"] = TypeCode.DateTime,
			["字符串"] = TypeCode.String
		};
		TypeMap = new Dictionary<TypeCode, Type>
		{
			[TypeCode.Boolean] = typeof(bool),
			[TypeCode.Byte] = typeof(byte),
			[TypeCode.SByte] = typeof(sbyte),
			[TypeCode.Char] = typeof(char),
			[TypeCode.Object] = typeof(object),
			[TypeCode.Int16] = typeof(short),
			[TypeCode.Int32] = typeof(int),
			[TypeCode.Int64] = typeof(long),
			[TypeCode.UInt16] = typeof(ushort),
			[TypeCode.UInt32] = typeof(uint),
			[TypeCode.UInt64] = typeof(ulong),
			[TypeCode.Single] = typeof(float),
			[TypeCode.Double] = typeof(double),
			[TypeCode.Decimal] = typeof(decimal),
			[TypeCode.DBNull] = typeof(DBNull),
			[TypeCode.DateTime] = typeof(DateTime),
			[TypeCode.Empty] = typeof(void),
			[TypeCode.String] = typeof(string)
		};
		primitiveTypeCodes = new HashSet<TypeCode>(from x in TypeMap
			where x.Value.IsPrimitive
			select x.Key);
		primitiveTypes = new HashSet<Type>(from x in TypeMap
			where x.Value.IsPrimitive
			select x.Value);
		convableTypeCodes = new HashSet<TypeCode>(from x in TypeMap
			where x.Key != TypeCode.DBNull && x.Key != TypeCode.Empty
			select x.Key);
		convableTypes = new HashSet<Type>(from x in TypeMap
			where x.Key != TypeCode.DBNull && x.Key != TypeCode.Empty
			select x.Value);
	}

	public static object ChangeType(object value, Type targetType)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (targetType == null)
		{
			throw new ArgumentNullException("targetType");
		}
		if (targetType.IsEquivalentTo(typeof(DateTime)))
		{
			return DateTime.Parse(value.ToString());
		}
		if (convableTypes.Contains(targetType))
		{
			return Convert.ChangeType(value, targetType);
		}
		throw new InvalidCastException("无法将类型" + value.GetType().FullName + "转换到类型" + targetType.FullName + ",请确保目标类型在ConvableTypes属性中");
	}

	public static object ChangeType(object value, TypeCode code)
	{
		if (!convableTypeCodes.Contains(code))
		{
			throw new NotSupportedException($"不支持的类型代码{code}");
		}
		return ChangeType(value, TypeMap[code]);
	}

	public static T ChangeType<T>(object value)
	{
		return (T)ChangeType(value, typeof(T));
	}
}
