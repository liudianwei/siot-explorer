using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class TankAnimationItem
{
	public string ElementName { get; set; }

	public string FillTagName { get; set; }

	public string FillTagDataType { get; set; }

	public string DecimalCount { get; set; }

	public string Desc { get; set; }

	public string Unit { get; set; }

	public string FontColor { get; set; }

	public double FontSize { get; set; }

	public int TextStyle { get; set; }

	public string TagNameMin { get; set; }

	public string TagDataTypeMin { get; set; }

	public string TagNameMax { get; set; }

	public string TagDataTypeMax { get; set; }

	public List<TankFillAnimationItem> TankFillAnimationList { get; set; } = new List<TankFillAnimationItem>();

	public List<TankAuxiliaryLineItem> TankAuxiliaryLineList { get; set; } = new List<TankAuxiliaryLineItem>();
}
