using System;
using Chart.Model;
using Chart.Model.Datas;
using Newtonsoft.Json;
using SYC.Common;

namespace Chart.Pip.Entity;

public class InfluxResultData
{
	[JsonProperty("results")]
	public InfluxResultEntity[] Result { get; set; }

	public IDataView AsDataView()
	{
		if (Result == null)
		{
			return null;
		}
		if (Result.Length > 1)
		{
			throw new InvalidOperationException("无法对多个结果转换");
		}
		DataView dv = new DataView();
		if (Result.Length == 1 && Result[0].Series != null)
		{
			Serie[] series = Result[0].Series;
			dv.Capacity = series.Length;
			if (series != null)
			{
				Serie[] array = series;
				foreach (Serie seri in array)
				{
					if (seri.Values == null)
					{
						continue;
					}
					int valueLength = seri.Values.Length;
					string[] columns = seri.Columns;
					string[][] rows = seri.Values;
					for (int j = 0; j < valueLength; j++)
					{
						string[] row = rows[j];
						string timeStr = row[0];
						int rowColumnCount = row.Length;
						DataRow dataRow = new DataRow(rowColumnCount);
						for (int k = 1; k < rowColumnCount; k++)
						{
							dataRow.Add(columns[k], row[k]);
						}
						if (long.TryParse(timeStr, out var millsec))
						{
							DateTime time = TimeStampHelper.TimeStampToDateTime(millsec);
							dv.Add(new StringValue(time, StringValue.DefaultFormatter), dataRow);
						}
						else
						{
							dv.Add(timeStr, dataRow);
						}
					}
				}
			}
		}
		return dv;
	}
}
