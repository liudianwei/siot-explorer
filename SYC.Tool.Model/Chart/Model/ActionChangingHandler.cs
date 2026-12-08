using System;
using System.Threading.Tasks;

namespace Chart.Model;

public class ActionChangingHandler : IChangingHandler
{
	public Func<Task> Handler { get; set; }
}
