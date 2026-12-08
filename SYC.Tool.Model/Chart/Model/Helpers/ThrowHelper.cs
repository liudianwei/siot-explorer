using System;
using System.Linq;

namespace Chart.Model.Helpers;

public static class ThrowHelper
{
	public static void ThrowSerivceNotFound(Type service)
	{
		throw new InvalidOperationException("无法找到服务" + service.FullName);
	}

	public static void ThrowSerivcesNotFound(params Type[] services)
	{
		throw new InvalidOperationException("需要提供列表中的一个或多个服务才能完成此操作:[" + string.Join(",", services.Select((Type s) => s.FullName)) + "]");
	}

	public static void ThrowSerivceNotFound<T>()
	{
		ThrowSerivceNotFound(typeof(T));
	}

	public static void ThrowInvalidCase(object origin, Type targetType)
	{
		throw new InvalidCastException($"不能从:{origin}转换到类型:{targetType.FullName}");
	}
}
