namespace Chart.Model.Datas.Filters;

public class MoreOrEqualThenDataRowFilter : INumericalComparer
{
	public bool NeedThorw(ref StringValue target, ref StringValue value1, ref StringValue value2)
	{
		return !(target.DecimalValue >= value1.DecimalValue);
	}
}
