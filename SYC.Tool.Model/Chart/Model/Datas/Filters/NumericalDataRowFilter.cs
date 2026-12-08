namespace Chart.Model.Datas.Filters;

public class NumericalDataRowFilter : DataRowFilterBase
{
	public string NumericalControlName { get; }

	public NumericalDataRowFilter(string numericalControlName)
	{
		NumericalControlName = numericalControlName;
	}

	protected override bool IndexDataIsWant(IDataRowFilterContext ctx, int index)
	{
		if (ctx.ControlProvider.ContainsKey(NumericalControlName))
		{
			StringValue value1 = ctx.GetNumericalControlValue1(NumericalControlName);
			StringValue value2 = ctx.GetNumericalControlValue2(NumericalControlName);
			StringValue comparerType = ctx.GetNumericalControlComparerType(NumericalControlName);
			if (string.IsNullOrEmpty(comparerType.Origin))
			{
				return true;
			}
			NumericalComparerTypes type = comparerType.AsEnum<NumericalComparerTypes>();
			INumericalComparer comparer = null;
			if (DataRowFilterHelper.KnowDataRowFilters.TryGetValue(type, out comparer))
			{
				StringValue data = ctx.Row[index].Value;
				return !comparer.NeedThorw(ref data, ref value1, ref value2);
			}
			return true;
		}
		return true;
	}
}
