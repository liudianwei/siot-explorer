using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace SYC.Common;

public class NotifyPropertyChangedBase : INotifyPropertyChanged
{
	protected virtual bool AutoDetectStatus => false;

	[NotMapped]
	[JsonIgnore]
	public bool IsNew { get; set; }

	[NotMapped]
	[JsonIgnore]
	public bool IsDirty { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string propertyName = "", bool monitor = true)
	{
		PropertyChangedEventHandler handler = PropertyChanged;
		if (handler != null)
		{
			handler(this, new PropertyChangedEventArgs(propertyName));
			if (AutoDetectStatus & monitor)
			{
				IsDirty = true;
			}
		}
	}
}
