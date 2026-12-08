namespace Chart.Model.Datas.Filters;

public class NotEmptyDataRowFilter : INumericalComparer
{
	public bool NeedThorw(ref StringValue target, ref StringValue value1, ref StringValue value2)
	{
		return string.IsNullOrEmpty(target.Origin);
	}
}
