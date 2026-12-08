using System;

namespace SCMSExplorerData;

[Serializable]
public class ScatterPlotVariable
{
	public Guid ID { get; set; }

	public int NO { get; set; }

	public string DimensionName { get; set; }

	public string VariableName { get; set; }

	public string Description { get; set; }

	public string Unit { get; set; }
}
