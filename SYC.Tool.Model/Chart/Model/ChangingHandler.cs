using System;
using System.ComponentModel;
using System.Threading.Tasks;

namespace Chart.Model;

public class ChangingHandler<TElement, TValue> : IChangingHandler<TElement, TValue>, IChangingHandler where TElement : INotifyPropertyChanged
{
	public TElement Value { get; }

	public Func<Task<TValue>> Handler { get; }

	public SafeChangedPool Pool { get; }

	Func<Task> IChangingHandler.Handler => Handler;

	public ChangingHandler(TElement value, Func<Task<TValue>> handler)
	{
		Value = value;
		Handler = handler;
		Pool = new SafeChangedPool(value);
		Pool.Monitor.Build();
		Pool.Subscribe();
	}

	public MonitoryFinder<TValue> BeginFind()
	{
		return new MonitoryFinder<TValue>(Pool.Monitor);
	}

	public void Close()
	{
		Pool.Unsubscribe();
	}
}
