using System;
using System.Linq;
using System.Runtime.Serialization;
using System.Windows;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class FilterControlPickerCollection : SortMonitorCollection<FilterControlPicker, int>
{
	public FilterControlPickerCollection()
	{
	}

	protected FilterControlPickerCollection(SerializationInfo info, StreamingContext context)
	{
	}

	protected override int MakeIndex(int index)
	{
		int visibilityCount = this.Take(index).Count((FilterControlPicker x) => x.Visibility == Visibility.Visible);
		return StartIndex + visibilityCount;
	}

	public int[] GetEmptyControlIndexs()
	{
		return (from x in Enumerable.Range(0, Count)
			where base[x].FilterControl == null
			select (x)).ToArray();
	}
}
