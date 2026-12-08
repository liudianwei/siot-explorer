using System.Windows.Media;
using Chart.Model;
using ProductFlow.Settings.Information;

namespace SCMSExplorer.Development.Windows.Animation;

public class ModifyableCorrelationInfo : NotifyableObject
{
	public static readonly Brush DefaultBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 70, 196, byte.MaxValue));

	public static readonly Brush AutoChangedBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 161, 248, 90));

	private Brush foregroundBrush;

	public Brush ForegroundBrush
	{
		get
		{
			return foregroundBrush;
		}
		set
		{
			if (!object.Equals(foregroundBrush, value))
			{
				RaisePropertyChanged(ref foregroundBrush, value, "ForegroundBrush");
			}
		}
	}

	public CorrelationInfo Correlation { get; }

	public ModifyableCorrelationInfo(CorrelationInfo correlation)
	{
		Correlation = correlation;
		ForegroundBrush = DefaultBrush;
	}
}
