namespace Chart.Model;

public static class PropertyChangedContextExtensions
{
	public static IChangeMonitor GetRootMonitor(this IChangeMonitor monitor)
	{
		IChangeMonitor m = monitor;
		while (m.ParentMonitor != null)
		{
			m = m.ParentMonitor;
		}
		return m;
	}
}
