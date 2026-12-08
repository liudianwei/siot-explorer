using System;

namespace Chart.Model.Identity;

[Serializable]
public class Toolbox : NotifyableObject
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
