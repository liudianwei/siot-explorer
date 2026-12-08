using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chart.Model.Datas;
using SYC.DataService;

namespace Chart.Pip.Services;

public class RedisDataProvider : IDataProvider
{
	public string[] Variables { get; set; }

	public Task<IDataView> GetAsync()
	{
		if (Variables == null)
		{
			return null;
		}
		DataView dv = new DataView();
		List<string> keys = Variables.Distinct().ToList();
		Dictionary<string, string> datas = new DAService().BatchRead(keys);
		for (int i = 0; i < Variables.Length; i++)
		{
			string var = Variables[i];
			if (datas.TryGetValue(var, out var val))
			{
				DataRow row = new DataRow();
				row.Add(var, val.ToString());
				dv.Add(var, row);
			}
		}
		return Task.FromResult((IDataView)dv);
	}
}
