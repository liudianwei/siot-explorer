using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class ParameterReportItem
{
	public string ParameterReportID { get; set; }

	public string ElementName { get; set; }

	public List<string> bb { get; set; }

	public List<List<string>> cc { get; set; }

	public string dd { get; set; }

	public double Left { get; set; }

	public double Top { get; set; }
}
