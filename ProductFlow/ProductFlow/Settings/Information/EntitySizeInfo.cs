using System;
using Chart.Model;

namespace ProductFlow.Settings.Information;

[Serializable]
public class EntitySizeInfo : NotifyableObject
{
	public static readonly int DefaultWidth = 40;

	public static readonly int DefaultHeight = 40;

	private SizeInfo simulationWidth;

	private SizeInfo simulationHeight;

	public SizeInfo SimulationHeight
	{
		get
		{
			return simulationHeight;
		}
		protected internal set
		{
			RaisePropertyChanged(ref simulationHeight, value, "SimulationHeight");
		}
	}

	public SizeInfo SimulationWidth
	{
		get
		{
			return simulationWidth;
		}
		protected internal set
		{
			RaisePropertyChanged(ref simulationWidth, value, "SimulationWidth");
		}
	}

	public EntitySizeInfo()
	{
		SimulationWidth = SizeInfo.MakeWidth();
		SimulationHeight = SizeInfo.MakeHeight();
		SimulationHeight.Default.Value = DefaultHeight;
		SimulationWidth.Default.Value = DefaultWidth;
	}
}
