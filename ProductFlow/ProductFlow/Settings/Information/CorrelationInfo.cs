using System;
using System.Diagnostics;
using Chart.Model;
using Chart.Model.Identity;

namespace ProductFlow.Settings.Information;

[Serializable]
[DebuggerDisplay("No:{No}, ProductId:{ProductId}")]
public class CorrelationInfo : NotifyableObject, ICountable<int>
{
	private int no;

	private int productId;

	public int ProductId
	{
		get
		{
			return productId;
		}
		set
		{
			RaisePropertyChanged(ref productId, value, "ProductId");
		}
	}

	public int No
	{
		get
		{
			return no;
		}
		set
		{
			RaisePropertyChanged(ref no, value, "No");
		}
	}

	public InfoBase Info { get; }

	public CorrelationInfo(InfoBase info)
	{
		Info = info;
	}
}
