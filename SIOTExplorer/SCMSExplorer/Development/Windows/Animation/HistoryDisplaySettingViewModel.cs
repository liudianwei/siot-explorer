using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using Chart.Model.Identity.Filter;
using Prism.Mvvm;

namespace SCMSExplorer.Development.Windows.Animation;

public class HistoryDisplaySettingViewModel : BindableBase
{
	private Visibility valueMethodVisibility;

	private Visibility xAxisVisibility;

	public Visibility XAxisVisibility
	{
		get
		{
			return xAxisVisibility;
		}
		set
		{
			if (xAxisVisibility != value)
			{
				xAxisVisibility = value;
				RaisePropertyChanged("XAxisVisibility");
			}
		}
	}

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

	public bool IgnoreVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.IgnoreVisibility);
			}
		}
	}

	public HistoryData Data { get; }

	public HistoryDisplaySettingViewModel(HistoryData data)
	{
		Data = data;
		XAxisVisibility = Visibility.Visible;
		data.PropertyChanged += Data_PropertyChanged;
	}

	private void Data_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!IgnoreVisibility && e.PropertyName == "XAxisSetting")
		{
			FlushVisibility();
		}
	}

	public void FlushVisibility()
	{
		ValueMethodVisibility = ((Data.XAxisSetting == XAxisSettings.Time) ? Visibility.Collapsed : Visibility.Visible);
	}

	public void Close()
	{
		Data.PropertyChanged -= Data_PropertyChanged;
	}
}
