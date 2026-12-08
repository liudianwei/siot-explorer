using System;

namespace SCMSExplorerData;

[Serializable]
public class ScatterPlotEchartAttributeItem
{
	public string PageHeight { get; set; } = "400px";

	public string PageWidth { get; set; } = "600px";

	public double PageLeft { get; set; }

	public double PageTop { get; set; }

	public string Title { get; set; }

	public string Decs { get; set; }

	public string Unit { get; set; }

	public string SplitNumber { get; set; }

	public string TitlePosition { get; set; }

	public string TitleFontColor { get; set; }

	public string TitleFontSize { get; set; }

	public string ToolTipm { get; set; }

	public string ValueDecs { get; set; }

	public string AreaColor { get; set; }

	public string BackGroundColor { get; set; }

	public string valueColor { get; set; }

	public bool ToolTipShow { get; set; }

	public string AxisSplitNumber { get; set; }
}
