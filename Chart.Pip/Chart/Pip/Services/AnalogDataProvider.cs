using System;
using System.Threading.Tasks;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Helpers;
using Chart.Model.Identity.Filter;

namespace Chart.Pip.Services;

public class AnalogDataProvider : IDataProvider
{
	public double Min { get; set; } = 20.0;

	public double Max { get; set; } = 500.0;

	public int MinRow { get; set; }

	public int MaxRow { get; set; }

	public string[] XAxisSettings { get; set; }

	public XAxisSettings AxisSetting { get; set; }

	public AnalogYAxisSetting[] YAxisSettings { get; set; }

	public Task<IDataView> GetAsync()
	{
		Random random = new Random();
		DataView dv = new DataView();
		int rowCount = random.Next(MinRow, MaxRow);
		if (AxisSetting == Chart.Model.Identity.Filter.XAxisSettings.Time)
		{
			for (int j = 0; j < YAxisSettings.Length; j++)
			{
				DataRow row = new DataRow();
				AnalogYAxisSetting yAxis = YAxisSettings[j];
				for (int i = 0; i < rowCount; i++)
				{
					double value = random.NextDouble() * Max + Min;
					row.Add(yAxis.Name, value.DigitCut((int)yAxis.DecimalDigit));
				}
				dv.Add(XAxisSettings[j], row);
			}
		}
		else
		{
			for (int k = 0; k < YAxisSettings.Length; k++)
			{
				DataRow row2 = new DataRow();
				for (int l = 0; l < k; l++)
				{
					AnalogYAxisSetting ysetting = YAxisSettings[l];
					row2.Add(ysetting.Name, StringValue.Empty);
				}
				double value2 = random.NextDouble() * Max + Min;
				row2.Add(YAxisSettings[k].Name, value2.DigitCut((int)YAxisSettings[k].DecimalDigit));
				dv.Add(XAxisSettings[k % XAxisSettings.Length], row2);
			}
		}
		return Task.FromResult((IDataView)dv);
	}
}
