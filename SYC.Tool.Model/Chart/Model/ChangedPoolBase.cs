using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Chart.Model;

public abstract class ChangedPoolBase : IControlableChangePool, IChangePool, IMonitorable
{
	protected bool isSubscribed;

	public IReadOnlyCollection<IChangedToken> ChangedTokens => GetChangedTokens();

	public bool DeepSubscribe { get; set; }

	public bool IsSubscribed => isSubscribed;

	public INotifyPropertyChanged Target { get; }

	public event Action<IChangedToken> ChangedAdded;

	public event Action<IChangedToken> ChangedHandled;

	public ChangedPoolBase(INotifyPropertyChanged target)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		Target = target;
	}

	public abstract bool Subscribe();

	public abstract bool Unsubscribe();

	protected abstract IReadOnlyCollection<IChangedToken> GetChangedTokens();

	public abstract IChangedToken GetOne();

	protected internal void RaiseChangedAdded(IChangedToken token)
	{
		ChangedAdded?.Invoke(token);
	}

	protected void RaiseChangedHandled(IChangedToken token)
	{
		ChangedHandled?.Invoke(token);
	}

	public abstract void PutChanged(IEnumerable<IChangedToken> token);

	public abstract IChangedToken PeekOne();
}
