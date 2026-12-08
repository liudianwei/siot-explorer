namespace Chart.Model.Datas.Filters;

public interface INumericalComparer
{
	bool NeedThorw(ref StringValue target, ref StringValue value1, ref StringValue value2);
}
