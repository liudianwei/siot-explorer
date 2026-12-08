using System;
using Chart.Model;

namespace Chart.Line.Data;

[Serializable]
public class LineToolbox : NotifyableObject
{
	private bool featureShow;

	private string featureDataZoomYAxisIndex = "none";

	public bool FeatureShow
	{
		get
		{
			return featureShow;
		}
		set
		{
			RaisePropertyChanged(ref featureShow, value, "FeatureShow");
		}
	}

	public string FeatureDataZoomYAxisIndex
	{
		get
		{
			return featureDataZoomYAxisIndex;
		}
		set
		{
			RaisePropertyChanged(ref featureDataZoomYAxisIndex, value, "FeatureDataZoomYAxisIndex");
		}
	}
}
