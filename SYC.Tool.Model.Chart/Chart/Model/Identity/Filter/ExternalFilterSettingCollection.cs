using System;
using System.Runtime.Serialization;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class ExternalFilterSettingCollection : SortMonitorCollection<ExternalFilterSetting, int>
{
	public ExternalFilterSettingCollection()
	{
	}

	protected ExternalFilterSettingCollection(SerializationInfo info, StreamingContext context)
	{
	}

	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}
}
