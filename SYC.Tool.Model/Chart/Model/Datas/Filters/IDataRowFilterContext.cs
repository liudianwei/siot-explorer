namespace Chart.Model.Datas.Filters;

public interface IDataRowFilterContext
{
	IControlPropertyNameProvider PropertyNameProvider { get; }

	IControlProvider ControlProvider { get; }

	IDataRow Row { get; }
}
