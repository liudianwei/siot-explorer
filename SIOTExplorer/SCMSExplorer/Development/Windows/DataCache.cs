using System.Collections.Generic;

namespace SCMSExplorer.Development.Windows;

public class DataCache
{
	public string QueryWord { get; set; }

	public string ReplaceWord { get; set; }

	public Dictionary<string, string> Tags { get; set; }
}
