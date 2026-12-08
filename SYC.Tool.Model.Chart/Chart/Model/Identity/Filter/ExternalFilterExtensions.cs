namespace Chart.Model.Identity.Filter;

public static class ExternalFilterExtensions
{
	public static bool CheckDataSource(this ExternalData data)
	{
		return data.DataSourceSet != null;
	}
}
