namespace Chart.Model;

public interface IPropertyChangedContext
{
	string PropertyName { get; }

	IChangeMonitor ChangeMonitor { get; }

	IChangeMonitor SourceMonitor { get; }
}
