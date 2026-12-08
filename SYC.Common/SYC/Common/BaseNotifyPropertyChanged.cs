using System;
using System.ComponentModel;
using System.Linq.Expressions;

namespace SYC.Common;

public class BaseNotifyPropertyChanged : INotifyPropertyChanged
{
	public virtual event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	protected virtual void OnPropertyChanged<T>(Expression<Func<T>> propertyExpression)
	{
		string propertyName = (propertyExpression.Body as MemberExpression).Member.Name;
		OnPropertyChanged(propertyName);
	}
}
