namespace Chart.Model;

public interface IMonitorFinder<TValue>
{
	IChangeMonitor Monitor { get; }
}
