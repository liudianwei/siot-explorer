namespace Chart.Model.Datas.Filters;

public class DataRowFilterContext : IDataRowFilterContext
{
	public IDataRow Row { get; set; }

	public IControlPropertyNameProvider PropertyNameProvider { get; set; }

	public IControlProvider ControlProvider { get; set; }
}
