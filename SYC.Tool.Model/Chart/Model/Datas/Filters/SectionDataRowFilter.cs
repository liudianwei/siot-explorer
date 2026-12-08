namespace Chart.Model.Datas.Filters;

public class SectionDataRowFilter : INumericalComparer
{
	public bool NeedThorw(ref StringValue target, ref StringValue value1, ref StringValue value2)
	{
		if (target.DecimalValue >= value1.DecimalValue)
		{
			return !(target.DecimalValue <= value2.DecimalValue);
		}
		return true;
	}
}
