using System;
using System.Threading.Tasks;
using Chart.Model.Datas;
using Chart.Pip.Entity;
using Newtonsoft.Json;
using SYC.InfluxService;

namespace Chart.Pip.Services;

public class InfluxDataProvider : IDataProvider
{
	private readonly InfluxDB influx;

	public string QL { get; set; }

	public InfluxDataProvider(InfluxDB influx)
	{
		this.influx = influx;
	}

	public async Task<IDataView> GetAsync()
	{
		string res = await influx.QueryPointsAsync(QL);
		try
		{
			return JsonConvert.DeserializeObject<InfluxResultData>(res).AsDataView() ?? new DataView();
		}
		catch (Exception)
		{
			return new DataView();
		}
	}
}
