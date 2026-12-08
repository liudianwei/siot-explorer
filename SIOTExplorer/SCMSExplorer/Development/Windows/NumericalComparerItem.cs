using System.Diagnostics;
using Chart.Model;
using Chart.Model.Datas.Filters;

namespace SCMSExplorer.Development.Windows;

[DebuggerDisplay("Value = {Value.Value} IsChecked = {IsChecked}")]
public class NumericalComparerItem : NotifyableObject
{
	private bool isChecked;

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
				RaisePropertyChanged(ref isChecked, value, "IsChecked");
			}
		}
	}

	public DescribableValue<NumericalComparerTypes> Value { get; }

	public NumericalComparerItem(DescribableValue<NumericalComparerTypes> value)
	{
		Value = value;
	}
}
