using System;

namespace SCMSExplorerData;

[Serializable]
public class TDTextDataPanelVariable
{
	public string ID { get; set; }

	public string VTDID { get; set; }

	public string DataText { get; set; }

	public string VariableName { get; set; }

	public string Unit { get; set; }
}
