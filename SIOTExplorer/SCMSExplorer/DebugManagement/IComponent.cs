namespace SCMSExplorer.DebugManagement;

public interface IComponent
{
	int CurrentPageIndex { get; set; }

	void TreeNodeCheckedAll();

	void Dispose();

	void Clear();
}
