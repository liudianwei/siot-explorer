using System.Collections.Generic;
using System.Collections.ObjectModel;
using ProductFlow.Settings;

namespace ProductFlow;

public interface IProductMonitor
{
	IReadOnlyDictionary<string, ReadOnlyCollection<MovableProductFlowElement>> EntryVariables { get; }

	event ProductAddHandler ProductAdd;
}
