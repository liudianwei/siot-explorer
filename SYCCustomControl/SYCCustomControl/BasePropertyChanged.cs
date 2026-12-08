using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SYCCustomControl;

public class BasePropertyChanged : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string argPropertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(argPropertyName));
		}
	}

	public void Set<T>(ref T prop, T value, [CallerMemberName] string argPropertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(prop, value))
		{
			prop = value;
			OnPropertyChanged(argPropertyName);
		}
	}
}
