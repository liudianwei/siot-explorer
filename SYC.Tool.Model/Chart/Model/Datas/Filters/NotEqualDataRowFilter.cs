namespace Chart.Model.Datas.Filters;

public class NotEqualDataRowFilter : INumericalComparer
{
	public bool NeedThorw(ref StringValue target, ref StringValue value1, ref StringValue value2)
	{
		return target.GetHashCode() == value1.GetHashCode();
	}
}
