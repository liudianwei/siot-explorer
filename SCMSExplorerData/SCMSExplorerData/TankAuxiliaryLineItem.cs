using System;

namespace SCMSExplorerData;

[Serializable]
public class TankAuxiliaryLineItem
{
	public string ID { get; set; }

	public int NO { get; set; }

	public string TagName { get; set; }

	public string TagDataType { get; set; }

	public string Color { get; set; }
}
