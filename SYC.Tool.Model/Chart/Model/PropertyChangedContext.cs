namespace Chart.Model;

public class PropertyChangedContext : IPropertyChangedContext
{
	public string PropertyName { get; set; }

	public IChangeMonitor ChangeMonitor { get; set; }

	public IChangeMonitor SourceMonitor { get; set; }
}
