using System;
using System.Threading.Tasks;

namespace Chart.Model;

public interface IChangingHandler
{
	Func<Task> Handler { get; }
}
public interface IChangingHandler<TElement, TValue> : IChangingHandler
{
	TElement Value { get; }

	new Func<Task<TValue>> Handler { get; }
}
