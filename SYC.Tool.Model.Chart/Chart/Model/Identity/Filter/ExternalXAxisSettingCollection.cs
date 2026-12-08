using System;
using System.Runtime.Serialization;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class ExternalXAxisSettingCollection : SortMonitorCollection<ExternalXAxisSetting, int>
{
	public ExternalXAxisSettingCollection()
	{
	}

	protected ExternalXAxisSettingCollection(SerializationInfo info, StreamingContext context)
	{
	}

	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}
}
