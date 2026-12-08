using System;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public class AuxiliaryLineCollection : SortMonitorCollection<AuxiliaryLine, int>
{
	public AuxiliaryLineCollection()
	{
	}

	protected AuxiliaryLineCollection(SerializationInfo info, StreamingContext context)
	{
	}

	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}
}
