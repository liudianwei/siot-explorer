using System.Collections.Generic;
using System.Windows;

namespace Chart.Model.Identity.Filter;

public static class FilterControlPickerCollectionExtensions
{
	public static void FlushVisibility(this IEnumerable<FilterControlPicker> picker, FilterControlPickerTypes types)
	{
		foreach (FilterControlPicker item in picker)
		{
			item.Visibility = (((item.PickerType & types) == FilterControlPickerTypes.None) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	public static void SetVisibility(this IEnumerable<FilterControlPicker> picker, Visibility visibility)
	{
		foreach (FilterControlPicker item in picker)
		{
			item.Visibility = visibility;
		}
	}
}
