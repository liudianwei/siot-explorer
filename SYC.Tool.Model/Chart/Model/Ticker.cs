using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Chart.Model;

public class Ticker : IEnumerable<IAsyncAction>, IEnumerable, IDisposable, ICollection<IAsyncAction>, ICollection
{
	public static readonly TimeSpan DefaultInterval = TimeSpan.FromSeconds(1.0);

	private CancellationTokenSource source;

	private Task invokeTask;

	private readonly List<IAsyncAction> actions;

	private bool isBegin;

	private TimeSpan interval;

	public TimeSpan Interval
	{
		get
		{
			return interval;
		}
		set
		{
			ThrowIfBegin();
			interval = value;
		}
	}

	public bool IsBegin => isBegin;

	public IReadOnlyCollection<IAsyncAction> Actions => actions;

	public int Count => Actions.Count;

	bool ICollection<IAsyncAction>.IsReadOnly => false;

	object ICollection.SyncRoot
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public event Action<Ticker, Exception> InvokeException;

	public Ticker()
		: this(DefaultInterval)
	{
	}

	public Ticker(TimeSpan interval, params IAsyncAction[] actions)
	{
		this.actions = actions.ToList();
		Interval = interval;
	}

	public void Add(IAsyncAction action)
	{
		ThrowIfBegin();
		actions.Add(action);
	}

	private void ThrowIfBegin()
	{
		if (IsBegin)
		{
			throw new InvalidOperationException("不能在启动定时器的时候加入处理动作，请确保在关闭定时器时操作");
		}
	}

	public void Begin()
	{
		Stop();
		source = new CancellationTokenSource();
		invokeTask = Task.Factory.StartNew(LoopInvoke, source.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
		isBegin = true;
	}

	public void Stop()
	{
		if (source != null && !source.IsCancellationRequested)
		{
			source?.Cancel();
			source?.Dispose();
		}
		isBegin = false;
	}

	private async void LoopInvoke()
	{
		Stopwatch sw = Stopwatch.StartNew();
		while (source != null && !source.IsCancellationRequested)
		{
			try
			{
				sw.Restart();
				await Task.WhenAll(actions.Select((IAsyncAction c) => c.InvokeAsync()));
				Stopwatch.GetTimestamp();
				double waitTime = Interval.TotalMilliseconds - (double)sw.ElapsedMilliseconds;
				if (waitTime > 0.0)
				{
					await Task.Delay((int)waitTime);
				}
			}
			catch (Exception arg)
			{
				InvokeException?.Invoke(this, arg);
			}
		}
		source = null;
	}

	public void Dispose()
	{
		Stop();
	}

	public IEnumerator<IAsyncAction> GetEnumerator()
	{
		return Actions.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Clear()
	{
		actions.Clear();
	}

	public bool Contains(IAsyncAction item)
	{
		return actions.Contains(item);
	}

	public void CopyTo(IAsyncAction[] array, int arrayIndex)
	{
		actions.CopyTo(array, arrayIndex);
	}

	public bool Remove(IAsyncAction item)
	{
		return actions.Remove(item);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		throw new NotSupportedException();
	}
}
