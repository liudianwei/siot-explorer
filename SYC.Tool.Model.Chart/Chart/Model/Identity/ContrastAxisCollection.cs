using System;
using System.Linq;

namespace Chart.Model.Identity;

[Serializable]
public class ContrastAxisCollection : MonitorCollection<ContrastAxis>
{
	public void YIncrementalAdd(params ContrastAxis[] axis)
	{
		ContrastAxis[] array = this.Where((ContrastAxis x) => !axis.Any((ContrastAxis a) => a.AxisType == x.AxisType && a.Value == x.Value)).ToArray();
		foreach (ContrastAxis item in array)
		{
			Remove(item);
		}
		array = axis.Where((ContrastAxis x) => !this.Any((ContrastAxis a) => a.AxisType == x.AxisType && a.Value == x.Value)).ToArray();
		foreach (ContrastAxis item2 in array)
		{
			Add(item2);
		}
	}
}
