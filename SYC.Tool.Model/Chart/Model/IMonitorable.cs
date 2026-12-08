namespace Chart.Model;

public interface IMonitorable
{
	bool IsSubscribed { get; }

	bool Subscribe();

	bool Unsubscribe();
}
