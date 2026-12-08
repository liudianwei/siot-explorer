using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class xModelTreeItem
{
	public Guid Id { get; set; }

	public string TDID { get; set; }

	public string BI { get; set; }

	public string Name { get; set; }

	public int No { get; set; }

	public TypeAndNo ItemType { get; set; }

	public string SignType { get; set; }

	public xModelTreeItem Parent { get; set; }

	public List<xModelTreeItem> Childern { get; set; } = new List<xModelTreeItem>();

	public string Remarks { get; set; }
}
