using System.ComponentModel;
using System.Windows;
using Chart.Model.Identity.Filter;
using Prism.Mvvm;

namespace SCMSExplorer.Development.Windows.Animation;

public class RealyDisplaySettingViewModel : BindableBase
{
	private Visibility timeTypeVisibility;

	private Visibility recentVisibility;

	private Visibility rangeVisibility;

	private Visibility valueMethodVisibility;

	public Visibility ValueMethodVisibility
	{
		get
		{
			return valueMethodVisibility;
		}
		set
		{
			if (valueMethodVisibility != value)
			{
				SetProperty(ref valueMethodVisibility, value, "ValueMethodVisibility");
			}
		}
	}

	public Visibility RangeVisibility
	{
		get
		{
			return rangeVisibility;
		}
		set
		{
			if (rangeVisibility != value)
			{
				SetProperty(ref rangeVisibility, value, "RangeVisibility");
			}
		}
	}

	public Visibility RecentVisibility
	{
		get
		{
			return recentVisibility;
		}
		set
		{
			if (recentVisibility != value)
			{
				SetProperty(ref recentVisibility, value, "RecentVisibility");
			}
		}
	}

	public Visibility TimeTypeVisibility
	{
		get
		{
			return timeTypeVisibility;
		}
		set
		{
			if (timeTypeVisibility != value)
			{
				SetProperty(ref timeTypeVisibility, value, "TimeTypeVisibility");
			}
		}
	}

	public RealtimeData Data { get; }

	public RealyDisplaySettingViewModel(RealtimeData data)
	{
		Data = data;
		FlushVisibility();
		Data.PropertyChanged += Data_PropertyChanged;
	}

	private void Data_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "XAxisSetting" || e.PropertyName == "TimeType")
		{
			FlushVisibility();
		}
	}

	private void FlushVisibility()
	{
		TimeTypeVisibility = ((Data.XAxisSetting != XAxisSettings.Variable) ? Visibility.Collapsed : Visibility.Visible);
		RecentVisibility = ((Data.XAxisSetting != XAxisSettings.Time) ? Visibility.Collapsed : Visibility.Visible);
		RangeVisibility = (((Data.XAxisSetting != XAxisSettings.Variable || Data.TimeType != TimeTypes.Recent) && Data.XAxisSetting != XAxisSettings.Time) ? Visibility.Collapsed : Visibility.Visible);
		ValueMethodVisibility = ((Data.XAxisSetting != XAxisSettings.Variable || Data.TimeType != TimeTypes.Recent) ? Visibility.Collapsed : Visibility.Visible);
	}

	public void Close()
	{
		Data.PropertyChanged -= Data_PropertyChanged;
	}
}
