using System;
using System.Threading.Tasks;

namespace Chart.Model;

public class AsyncAction : IAsyncAction
{
	public Func<Task> Action { get; set; }

	public Task InvokeAsync()
	{
		return Action();
	}
}
