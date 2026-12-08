using System.Collections.Generic;
using Chart.Model.Identity;

namespace Chart.Model.Datas;

public class ProcessingContext : IDataContainer
{
	public string ElementName { get; set; }

	public IControlProvider ControlProvider { get; set; }

	public IDataView DataView { get; set; }

	public Dictionary<string, string> VarToDismMap { get; set; }

	public IEnumerable<VariableInfoBase> Variables { get; set; }

	public bool IsTime { get; set; }

	public bool IsStatisticVariableOrigin { get; set; }

	public int? Limit { get; set; }

	public bool IntervalFetch { get; set; }
}
