using System;
using System.Linq;
using Chart.Model.Identity;

namespace ProductFlow.Settings.Information;

[Serializable]
public class CorrelationInfoCollection : SortMonitorCollection<CorrelationInfo, int>
{
	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}

	public CorrelationInfo[] GetRequiredAndEmptyVariable()
	{
		return this.Where((CorrelationInfo x) => !x.Info.VariableCanEmpty && x.Info.IsVariableEmpty()).ToArray();
	}
}
