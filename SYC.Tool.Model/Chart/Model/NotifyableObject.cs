using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Chart.Model.Attributes;
using Newtonsoft.Json;

namespace Chart.Model;

[Serializable]
public abstract class NotifyableObject : INotifyPropertyChanged, INotifyPropertyChanging
{
	[NotMonitor]
	[ThrowupInnerChanged]
	[JsonIgnore]
	[field: NonSerialized]
	public bool RequiredNotEqualNotify { get; set; }

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;

	[field: NonSerialized]
	public event PropertyChangingEventHandler PropertyChanging;

	protected virtual void RaisePropertyChanging([CallerMemberName] string name = null)
	{
		PropertyChanging?.Invoke(this, new PropertyChangingEventArgs(name));
	}

	protected virtual void RaisePropertyChanged([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	protected virtual void RaisePropertyChanged<T>(ref T prop, T value, [CallerMemberName] string name = null)
	{
		if (!RequiredNotEqualNotify || EqualityComparer<T>.Default.Equals(prop, value))
		{
			RaisePropertyChanging(name);
			prop = value;
			RaisePropertyChanged(name);
		}
	}

	public object Clone()
	{
		return MemberwiseClone();
	}
}
