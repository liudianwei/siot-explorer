using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public class VariableCollection<TId> : VariableCollection<VariableInfoBase<TId>, TId>
{
	public VariableCollection()
	{
	}

	protected VariableCollection(SerializationInfo info, StreamingContext context)
	{
	}
}
[Serializable]
public class VariableCollection<TVariable, TId> : SortMonitorCollection<TVariable, int> where TVariable : VariableInfoBase<TId>
{
	public VariableCollection()
	{
	}

	protected VariableCollection(SerializationInfo info, StreamingContext context)
	{
	}

	protected override int MakeIndex(int index)
	{
		return index + StartIndex;
	}

	public void ClearVariableNames()
	{
		using IEnumerator<TVariable> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.VariableName = VariableInfoBase.DefaultVariableName;
		}
	}

	public override void Subject()
	{
		base.Subject();
		using IEnumerator<TVariable> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.UpdateBrush();
		}
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
