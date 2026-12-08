using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class DataPanelItem
{
	public string ID { get; set; }

	public string TTDID { get; set; }

	public TDTextDataPanelParameter ParameterList { get; set; } = new TDTextDataPanelParameter();

	public List<TDTextDataPanelVariable> VariablelList { get; set; } = new List<TDTextDataPanelVariable>();
}
