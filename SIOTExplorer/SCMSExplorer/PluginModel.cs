using System.ComponentModel;
using SYC.PluginsManager;

namespace SCMSExplorer;

public class PluginModel : PluginDetail, INotifyPropertyChanged
{
	private bool isChecked;

	private int no;

	public int No
	{
		get
		{
			return no;
		}
		set
		{
			if (no != value)
			{
				no = value;
				_003C_003EOnPropertyChanged(_003C_003EPropertyChangedEventArgs.No);
				RaiseChanged("No");
			}
		}
	}

	public bool IsChecked
	{
		get
		{
			return isChecked;
		}
		set
		{
			if (isChecked != value)
			{
				isChecked = value;
				_003C_003EOnPropertyChanged(_003C_003EPropertyChangedEventArgs.IsChecked);
				RaiseChanged("IsChecked");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaiseChanged(string property)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}

	public PluginModel()
	{
	}

	public PluginModel(PluginDetail detail)
	{
		Name = detail.Name;
		Type = detail.Type;
		LocalVersion = detail.LocalVersion;
		Version = detail.Version;
		Description = detail.Description;
		Suppiler = detail.Suppiler;
		Model = detail.Model;
		PluginPath = detail.PluginPath;
		Provider = detail.Provider;
		DeviceType = detail.DeviceType;
	}

	protected void _003C_003EOnPropertyChanged(PropertyChangedEventArgs eventArgs)
	{
		/*tail.*/PropertyChanged?.Invoke(this, eventArgs);
	}
}
