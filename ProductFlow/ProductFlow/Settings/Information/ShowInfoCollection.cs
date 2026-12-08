using System;
using Chart.Model.Identity;

namespace ProductFlow.Settings.Information;

[Serializable]
public class ShowInfoCollection : SortMonitorCollection<ShowInfo, int>
{
	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}

	public override void Subject()
	{
	}

	public override void Dispose()
	{
	}
}
