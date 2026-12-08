using System;

namespace SCMSExplorerData;

[Serializable]
public class AssociateComboBoxItem
{
	public string ID { get; set; }

	public string ElementName { get; set; }

	public string DefaultShowText { get; set; } = "全部";

	public AssociateComboBoxSouceItem SoucesItem { get; set; }

	public string SoucesShowText { get; set; }
}
