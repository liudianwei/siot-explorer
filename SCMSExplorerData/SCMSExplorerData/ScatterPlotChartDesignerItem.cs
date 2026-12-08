using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class ScatterPlotChartDesignerItem
{
	public string ScatterPlotChartID { get; set; }

	public string ElementName { get; set; }

	public List<ScatterPlotVariable> xScatterPlotChartItemList { get; set; }

	public ScatterPlotEchartAttributeItem ScatterPlotEchartAttribute { get; set; }

	public string xChartTitle { get; set; }

	public string xCurrentDataSource { get; set; }

	public string xNormalProportion { get; set; }

	public string xWarningProportion { get; set; }

	public string xChartSplitNumber { get; set; }

	public string xChartAxisSplitNumber { get; set; }

	public bool xTitleHorizontalLeftAlignment { get; set; }

	public bool xTitleHorizontalVerticalCenter { get; set; }

	public bool xTitleHorizontalRightAlignment { get; set; }

	public string xTitleForeground { get; set; }

	public string xChartTitleFontSize { get; set; }

	public bool xPromptBoxContentDimension { get; set; }

	public bool xPromptBoxContentValue { get; set; }

	public int xBackgroundColorNo { get; set; }

	public string xBackgroundColor { get; set; }
}
