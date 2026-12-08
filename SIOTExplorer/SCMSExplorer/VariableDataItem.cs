using System;

namespace SCMSExplorer;

public class VariableDataItem
{
	public Guid VariableID { get; set; }

	public Guid ArrayID { get; set; }

	public string VariableName { get; set; }

	public string VariableDataType { get; set; }

	public string VariableAddress { get; set; }

	public string VariableDesc { get; set; }

	public string DeviceName { get; set; }

	public bool IsChecked { get; set; }

	public int NO { get; set; }

	public string Zoom { get; set; }
}
