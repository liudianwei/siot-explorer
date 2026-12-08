using System;
using Chart.Model.Identity;

namespace Chart.Pie.Data;

[Serializable]
public class PieVariable : VariableInfoBase<Guid>
{
	public PieVariable()
	{
		VariableName = "配置变量";
	}
}
