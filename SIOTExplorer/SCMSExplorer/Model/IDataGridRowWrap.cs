namespace SCMSExplorer.Model;

public interface IDataGridRowWrap
{
	int No { get; set; }

	bool IsBegingItem { get; set; }

	bool IsEndItem { get; set; }

	bool IsSelected { get; set; }
}
