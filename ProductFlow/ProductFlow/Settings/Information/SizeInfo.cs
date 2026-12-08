using System;
using System.ComponentModel;
using System.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ProductFlow.Settings.Information;

[Serializable]
[Description("SizeInfo")]
[DebuggerDisplay("Id:{Id} No:{No} InfoType:{InfoType} Default:{Default.Value}")]
public class SizeInfo : InfoBase
{
	public static readonly string WidthRemarks = "模拟宽度";

	public static readonly string HeightRemarks = "模拟高度";

	[JsonConverter(typeof(StringEnumConverter))]
	public SizeInfoTypes InfoType { get; }

	public RangeValue<int> Default { get; }

	public SizeInfo(SizeInfoTypes infoType)
	{
		Default = new RangeValue<int>();
		InfoType = infoType;
		Default.Maximum = int.MaxValue;
		Default.Minimum = 1;
	}

	public static SizeInfo MakeWidth()
	{
		return new SizeInfo(SizeInfoTypes.Width)
		{
			No = 1,
			Remarks = WidthRemarks,
			VariableCanEmpty = true
		};
	}

	public static SizeInfo MakeHeight()
	{
		return new SizeInfo(SizeInfoTypes.Height)
		{
			No = 2,
			Remarks = HeightRemarks,
			VariableCanEmpty = true
		};
	}

	public static SizeInfo[] MakeSizeBulk()
	{
		return new SizeInfo[2]
		{
			MakeWidth(),
			MakeHeight()
		};
	}

	public SizeInfo Copy()
	{
		SizeInfo sizeInfo = new SizeInfo(InfoType);
		sizeInfo.Default.Maximum = Default.Maximum;
		sizeInfo.Default.Minimum = Default.Minimum;
		sizeInfo.Default.Value = Default.Value;
		sizeInfo.Remarks = Remarks;
		sizeInfo.VariableCanEmpty = VariableCanEmpty;
		sizeInfo.No = No;
		sizeInfo.Id = Id;
		return sizeInfo;
	}
}
