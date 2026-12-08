using System;
using System.Collections;
using System.Collections.Generic;

namespace Chart.Pip;

public class LifeManager : List<ILifeEntity>, IList<ILifeEntity>, ICollection<ILifeEntity>, IEnumerable<ILifeEntity>, IEnumerable, IDisposable
{
	bool ICollection<ILifeEntity>.Remove(ILifeEntity item)
	{
		throw new NotSupportedException();
	}

	void IList<ILifeEntity>.RemoveAt(int index)
	{
		throw new NotSupportedException();
	}

	public void Init()
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Init?.Invoke();
		}
	}

	public void Add(Action init, Action disponse)
	{
		Add(new LifeEntity
		{
			Init = init,
			Disposable = disponse
		});
	}

	public void Add(Action init)
	{
		Add(new LifeEntity
		{
			Init = init,
			Disposable = null
		});
	}

	public void Dispose()
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Disposable?.Invoke();
		}
	}
}
