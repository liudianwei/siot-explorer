using System;
using System.Collections.Generic;
using System.Linq;

namespace Chart.Model.Helpers;

public static class TypeHelper
{
	private static readonly HashSet<Type> UnSignTypes;

	private static readonly HashSet<Type> SignTypes;

	private static readonly HashSet<Type> IntegerTypes;

	private static readonly HashSet<Type> SingleTypes;

	private static readonly HashSet<Type> NumberTypes;

	static TypeHelper()
	{
		UnSignTypes = new HashSet<Type>
		{
			typeof(ulong),
			typeof(ushort),
			typeof(uint)
		};
		SignTypes = new HashSet<Type>
		{
			typeof(byte),
			typeof(sbyte),
			typeof(short),
			typeof(int),
			typeof(long)
		};
		SingleTypes = new HashSet<Type>
		{
			typeof(float),
			typeof(double),
			typeof(decimal)
		};
		IntegerTypes = new HashSet<Type>(UnSignTypes.Concat(SignTypes));
		NumberTypes = new HashSet<Type>(IntegerTypes.Concat(SingleTypes));
	}

	public static bool IsNumberType(Type type)
	{
		return NumberTypes.Contains(type);
	}

	public static bool IsSingleType(Type type)
	{
		return SingleTypes.Contains(type);
	}

	public static bool IsIntegerType(Type type)
	{
		return IntegerTypes.Contains(type);
	}

	public static bool IsUnSignType(Type type)
	{
		return UnSignTypes.Contains(type);
	}

	public static bool IsSignType(Type type)
	{
		return SignTypes.Contains(type);
	}
}
