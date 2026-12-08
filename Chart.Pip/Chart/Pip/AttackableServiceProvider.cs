using System;
using System.Collections.Generic;

namespace Chart.Pip;

public class AttackableServiceProvider : IServiceProvider
{
	private readonly Dictionary<Type, object> attackServices = new Dictionary<Type, object>();

	public IServiceProvider OriginServiceProvider { get; }

	public AttackableServiceProvider(IServiceProvider origin)
	{
		OriginServiceProvider = origin;
	}

	public void AddService(Type serviceType, object service)
	{
		attackServices[serviceType] = service;
	}

	public object GetService(Type serviceType)
	{
		if (attackServices.ContainsKey(serviceType))
		{
			return attackServices[serviceType];
		}
		return OriginServiceProvider.GetService(serviceType);
	}
}
