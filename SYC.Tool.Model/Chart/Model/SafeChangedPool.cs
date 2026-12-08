using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Ao.Core;

namespace Chart.Model;

public class SafeChangedPool : ChangedPoolBase
{
	private readonly CASLocker locker = new CASLocker();

	private readonly ConcurrentStack<IChangedToken> changedTokens;

	private readonly IChangeMonitor changeMonitor;

	public IChangeMonitor Monitor => changeMonitor;

	public SafeChangedPool(INotifyPropertyChanged target)
		: base(target)
	{
		changeMonitor = ChangeMonitor.CreatRoot(target);
		changedTokens = new ConcurrentStack<IChangedToken>();
	}

	public override bool Subscribe()
	{
		if (IsSubscribed)
		{
			return false;
		}
		changeMonitor.Build();
		bool flag = changeMonitor.Subscribe();
		if (flag)
		{
			changeMonitor.SomethingChanged += OnSomethingChanged;
			isSubscribed = true;
		}
		return flag;
	}

	private void OnSomethingChanged(IChangedToken context)
	{
		changedTokens.Push(context);
		RaiseChangedAdded(context);
	}

	public override IChangedToken GetOne()
	{
		if (changedTokens.TryPop(out var tk))
		{
			RaiseChangedHandled(tk);
		}
		return tk;
	}

	public override IChangedToken PeekOne()
	{
		changedTokens.TryPeek(out var tk);
		return tk;
	}

	public override bool Unsubscribe()
	{
		if (!IsSubscribed)
		{
			return false;
		}
		bool flag = changeMonitor.Unsubscribe();
		if (flag)
		{
			changeMonitor.SomethingChanged -= OnSomethingChanged;
			isSubscribed = false;
		}
		return flag;
	}

	protected override IReadOnlyCollection<IChangedToken> GetChangedTokens()
	{
		return changedTokens.ToArray();
	}

	public int? MergeChanged()
	{
		if (changedTokens.Count == 0)
		{
			return 0;
		}
		ICASToken token = locker.GetToken();
		if (token == null)
		{
			return null;
		}
		try
		{
			int count = changedTokens.Count;
			HashSet<IChangedToken> set = new HashSet<IChangedToken>(changedTokens);
			changedTokens.Clear();
			changedTokens.PushRange(set.ToArray());
			return count - set.Count;
		}
		finally
		{
			token.Release();
		}
	}

	public override void PutChanged(IEnumerable<IChangedToken> token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		IChangedToken[] tk = token.ToArray();
		if (tk.Length != 0)
		{
			changedTokens.PushRange(tk);
			RaiseChangedAdded(token.Last());
		}
	}

	public void PutChanged(params IChangedToken[] token)
	{
		PutChanged((IEnumerable<IChangedToken>)token);
	}
}
