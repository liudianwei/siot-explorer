namespace ProtocalManagement;

public class ViewTreeItem
{
	public string ID { get; set; }

	public string Name { get; set; }

	public string Tag { get; set; }

	public string ParentID { get; set; }

	public bool IsShow { get; set; } = true;

	public ProtocalNodeType ItemType { get; set; }
}
