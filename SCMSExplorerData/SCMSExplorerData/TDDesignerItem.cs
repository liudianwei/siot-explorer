using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class TDDesignerItem
{
	public string TDDesignerID { get; set; }

	public string ElementName { get; set; }

	public List<TDLight> xStatusLightList { get; set; } = new List<TDLight>();

	public List<DataPanelItem> xDataPanelList { get; set; } = new List<DataPanelItem>();

	public List<xModelTreeItem> xModelTreeList { get; set; } = new List<xModelTreeItem>();

	public string xTDTreeJson { get; set; }

	public string PageHeight { get; set; } = "400px";

	public string PageWidth { get; set; } = "600px";
}
